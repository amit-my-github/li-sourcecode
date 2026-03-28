using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.TextSearch;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search.Navigation;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Search.Navigation
{
    /// <summary>
    /// Navigation parser class
    /// </summary>
    public class NavigationParser : BusinessBase, INavigationParser
    {
        #region Member variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The company name
        /// </summary>
        private string _companyName = string.Empty;

        /// <summary>
        /// The multi valued fields
        /// </summary>
        private readonly ICollection<string> _multiValuedFields = new List<string> { SearchIndex.Topic, SearchIndex.TopicDutchBelgium, SearchIndex.TopicFrenchBelgium, SearchIndex.LawArea, SearchIndex.LawAreaDutchBelgium, SearchIndex.LawAreaFrenchBelgium, SearchIndex.Authors };

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public NavigationParser(string subSiteCode, IAppUserRepository appUserRepository)
        {
            _appUserRepository = appUserRepository;
            GroupSortingPriority = new Dictionary<string, int>();
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the group sorting priority.
        /// </summary>
        /// <value>
        /// The group sorting priority.
        /// </value>
        public Dictionary<string, int> GroupSortingPriority { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns navigation parse result
        /// </returns>
        public NavigationParseResult Parse(SolrResult result, int? userId)
        {
            var parseResult = new NavigationParseResult();
            var navigationGroups = new List<NavigationGroup>();
            if (result == null) return parseResult;
            ParseFacets(navigationGroups, result, userId);
            navigationGroups = FinalizeNavigationProcessing(navigationGroups, result.NumberFound, userId) as List<NavigationGroup>;
            parseResult.NavigationGroups.AddRange(navigationGroups);
            return parseResult;
        }

        /// <summary>
        /// Parses the facets.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <param name="result">The result.</param>
        /// <param name="userId">The user identifier.</param>
        private void ParseFacets(ICollection<NavigationGroup> navigationGroups, SolrResult result, int? userId)
        {
            ParseFacetQuery(navigationGroups, result);
            ParseFacetFields(navigationGroups, result, userId);
            ParseJsonFacets(navigationGroups, result, userId);
            ParseFacetRange(navigationGroups, result);

            SetMappedDisplayText(navigationGroups, UiCultureCode);
            foreach (var navigationGroup in navigationGroups)
            {
                navigationGroup.NavigationItems = string.Equals(navigationGroup.Field, SearchIndex.Authors, StringComparison.Ordinal) ? navigationGroup.NavigationItems.OrderByDescending(n => n.Count).ThenBy(n => n.DisplayText).Select(n => n).ToList() : navigationGroup.NavigationItems.OrderBy(n => n.SortingPriority).ThenBy(n => n.DisplayText).Select(n => n).ToList();
            }
        }

        /// <summary>
        /// Parses the facet fields.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <param name="result">The result.</param>
        /// <param name="userId">The user identifier.</param>
        private void ParseFacetFields(ICollection<NavigationGroup> navigationGroups, SolrResult result, int? userId)
        {
            if (result.FacetFields == null || result.FacetFields.Count == 0) return;
            foreach (var facet in result.FacetFields)
            {
                var navigationGroup = new NavigationGroup
                {
                    Field = facet.Key,
                    SortingPriority = GetGroupSortingPriority(facet.Key),
                    NavigationItems = new List<NavigationItem>()
                };
                var isSeriesNavigationGroup = string.Equals(facet.Key, SearchIndex.Series, StringComparison.OrdinalIgnoreCase);
                foreach (var facetItem in facet.Value)
                {
                    var displayText = facetItem.Key;
                    var priority = 0;
                    if (NavigationUtility.IsHierarchicalFacet(facet.Key))
                    {
                        var parsedData = NavigationUtility.ParseFilterValue(facetItem.Key);
                        if (parsedData != null)
                        {
                            displayText = parsedData.Value;
                            priority = parsedData.SortingPriority;
                        }
                    }
                    else if (isSeriesNavigationGroup)
                    {
                        var parsedData = NavigationUtility.ParseSeriesFilterValue(facetItem.Key);
                        if (parsedData != null)
                        {
                            displayText = parsedData.Value;
                            priority = parsedData.SortingPriority;
                        }
                    }
                    navigationGroup.NavigationItems.Add(new NavigationItem
                    {
                        DisplayText = GetDisplayName(displayText, userId),
                        Value = NavigationUtility.EscapeFieldValueSeparator(facetItem.Key),
                        Count = facetItem.Value,
                        SortingPriority = priority
                    });
                }
                if (navigationGroup.NavigationItems.Count > 0)
                {
                    navigationGroups.Add(navigationGroup);
                }
            }
        }

        /// <summary>
        /// Parses the json facets.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <param name="result">The result.</param>
        /// <param name="userId">The user identifier.</param>
        private void ParseJsonFacets(ICollection<NavigationGroup> navigationGroups, SolrResult result, int? userId)
        {
            if (result.JsonFacet?.Facets == null || result.JsonFacet.Facets.Count == 0) return;
            foreach (var facet in result.JsonFacet.Facets)
            {
                var field = Regex.Replace(facet.Key, "@\\d+", string.Empty, RegexOptions.None, TimeSpan.FromSeconds(60));
                field = PublicationYearGroupProvider.IsPublicationYearGroup(field) ? CustomNavigations.PublicationYearGroup : field;
                if (IsJurisdictionTopLevel(field, facet.Value))
                {
                    ParseTopLevel(navigationGroups, field, facet.Value);
                }
                else if (IsInternalContent(field, facet.Value))
                {
                    ParseTopLevel(navigationGroups, LanguageField.GetSourceHfField(UiCultureCode), facet.Value);
                }
                else
                {
                    var navigationItems = GetJsonFacetNavigationItems(userId, facet, field);
                    if (navigationItems.Count > 0)
                    {
                        var navigationGroup = navigationGroups.Where(g => string.Equals(g.Field, field, StringComparison.Ordinal) && string.IsNullOrWhiteSpace(g.DisplayText)).Select(g => g).FirstOrDefault();
                        if (navigationGroup == null)
                        {
                            navigationGroups.Add(new NavigationGroup
                            {
                                Field = field,
                                SortingPriority = GetGroupSortingPriority(field),
                                NavigationItems = navigationItems
                            });
                        }
                        else
                        {
                            ((List<NavigationItem>)navigationGroup.NavigationItems).AddRange(navigationItems);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the json facet navigation items.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="facet">The facet.</param>
        /// <param name="field">The field.</param>
        /// <returns>
        /// Returns navigation items
        /// </returns>
        private ICollection<NavigationItem> GetJsonFacetNavigationItems(int? userId, KeyValuePair<string, JsonFacet> facet, string field)
        {
            var navigationItems = new List<NavigationItem>();
            if (PublicationYearGroupProvider.IsPublicationYearGroup(facet.Key))
            {
                var publicationYearGroup = PublicationYearGroupProvider.GetByName(facet.Key);
                if (publicationYearGroup != null && facet.Value?.Count != null && facet.Value.Count.Value > 0)
                {
                    navigationItems.Add(new NavigationItem
                    {
                        DisplayText = publicationYearGroup.Name,
                        Value = NavigationUtility.EscapeFieldValueSeparator(publicationYearGroup.Name),
                        Count = facet.Value.Count.Value,
                        SortingPriority = publicationYearGroup.SortingPriority
                    });
                }
            }
            else
            {
                foreach (var facetItem in facet.Value.Buckets)
                {
                    var displayText = facetItem.Value;
                    var priority = 0;
                    if (NavigationUtility.IsHierarchicalFacet(field))
                    {
                        var parsedData = NavigationUtility.ParseFilterValue(facetItem.Value);
                        if (parsedData != null)
                        {
                            displayText = parsedData.Value;
                            priority = parsedData.SortingPriority;
                        }
                    }
                    navigationItems.Add(new NavigationItem
                    {
                        DisplayText = GetDisplayName(displayText, userId),
                        Value = NavigationUtility.EscapeFieldValueSeparator(facetItem.Value),
                        Count = facetItem.Count,
                        SortingPriority = CalculateSortingPriority(priority, displayText, field)
                    });
                }
            }
            return navigationItems;
        }

        /// <summary>
        /// Sets the mapped display text.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void SetMappedDisplayText(ICollection<NavigationGroup> navigationGroups, string uiCultureCode)
        {
            var group = navigationGroups.Where(x => string.Equals(x.Field, SearchIndex.Annotated, StringComparison.Ordinal)).Select(x => x).FirstOrDefault();
            if (group != null && group.NavigationItems.Count > 0)
            {
                foreach (var item in group.NavigationItems)
                {
                    var mappedText = AnnotatedFieldDisplayMapping.GetMapping(item.DisplayText, uiCultureCode);
                    if (string.Equals(item.DisplayText, mappedText, StringComparison.Ordinal)) continue;
                    item.DisplayText = mappedText;
                    item.Value = Query.SolrQueryComment.PrependComment(item.Value, mappedText);
                }
            }
        }

        /// <summary>
        /// Calculates the sorting priority.
        /// </summary>
        /// <param name="priority">The priority.</param>
        /// <param name="value">The value.</param>
        /// <param name="field">The field.</param>
        /// <returns>
        /// Returns sorting priority
        /// </returns>
        private static double CalculateSortingPriority(double priority, string value, string field)
        {
            if (string.Equals(field, CustomNavigations.PublicationDateYear, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(value) && value.IsNumeric())
            {
                priority = Convert.ToDouble(value, CultureInfo.InvariantCulture) * -1;
            }
            return priority;
        }

        /// <summary>
        /// Parses the top level.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <param name="field">The field.</param>
        /// <param name="facet">The facet.</param>
        private void ParseTopLevel(ICollection<NavigationGroup> navigationGroups, string field, JsonFacet facet)
        {
            foreach (var facetItem in facet.Buckets)
            {
                var parsedData = NavigationUtility.ParseFilterValue(facetItem.Value);
                var navigationItem = new NavigationItem
                {
                    DisplayText = parsedData.Value,
                    Value = NavigationUtility.EscapeFieldValueSeparator(facetItem.Value),
                    Count = facetItem.Count,
                    SortingPriority = parsedData.SortingPriority
                };
                var navigationGroup = navigationGroups.Where(g => string.Equals(g.Field, field, StringComparison.Ordinal) && string.Equals(g.DisplayText, parsedData.ParentValue, StringComparison.Ordinal)).Select(g => g).FirstOrDefault();
                if (navigationGroup != null)
                {
                    navigationGroup.NavigationItems.Add(navigationItem);
                }
                else
                {
                    navigationGroups.Add(new NavigationGroup
                    {
                        Field = field,
                        DisplayText = parsedData.ParentValue,
                        SortingPriority = GetGroupSortingPriority(field) + ((double)parsedData.ParentSortingPriority / 100000),
                        NavigationItems = new List<NavigationItem> { navigationItem }
                    });
                }
            }
        }


        /// <summary>
        /// Finalizes the navigation processing.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <param name="totalResult">The total result.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns navigation groups
        /// </returns>
        private ICollection<NavigationGroup> FinalizeNavigationProcessing(ICollection<NavigationGroup> navigationGroups, int totalResult, int? userId)
        {
            FinalizePublicationYearGroupDisplay(navigationGroups);
            SetInternalContentGroup(navigationGroups, userId);
            SwapSortingPriority(navigationGroups, totalResult);
            Cleanup(navigationGroups, totalResult);
            navigationGroups = navigationGroups.Where(g => !(!NavigationUtility.IsHierarchicalFacet(g.Field) && g.NavigationItems.Count == 1 && g.NavigationItems.First().Count == totalResult) && !string.Equals(g.Field, LanguageField.GetDocumentTypesField(UiCultureCode), StringComparison.Ordinal)).OrderBy(g => g.SortingPriority).Select(g => g).ToList();
            return navigationGroups;
        }

        /// <summary>
        /// Sets the internal content group.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <param name="userId">The user identifier.</param>
        private void SetInternalContentGroup(ICollection<NavigationGroup> navigationGroups, int? userId)
        {
            var group = navigationGroups.Where(g => string.Equals(g.Field, LanguageField.GetSourceHfField(UiCultureCode), StringComparison.Ordinal) && string.Equals(g.DisplayText, ConfigurationParameter.InternalContentTopLevelNavigationGroupName, StringComparison.OrdinalIgnoreCase)).Select(g => g).FirstOrDefault();
            if (group != null)
            {
                var sourceHfGroup = navigationGroups.Where(g => string.Equals(g.Field, LanguageField.GetSourceHfField(UiCultureCode), StringComparison.Ordinal) && !string.Equals(g.DisplayText, ConfigurationParameter.InternalContentTopLevelNavigationGroupName, StringComparison.OrdinalIgnoreCase)).Select(g => g).FirstOrDefault();
                if (sourceHfGroup?.NavigationItems != null && sourceHfGroup.NavigationItems.Count > 0)
                {
                    var item = sourceHfGroup.NavigationItems.Where(x => string.Equals(x.Value, NavigationUtility.GetInternalContentValue(0), StringComparison.OrdinalIgnoreCase)).Select(x => x).FirstOrDefault();
                    if (item != null)
                    {
                        sourceHfGroup.NavigationItems.Remove(item);
                    }
                }
                if (userId.HasValue)
                {
                    SetCompanyName(userId.Value);
                    group.DisplayText = _companyName;
                }
                group.SortingPriority = -10;
            }
        }

        /// <summary>
        /// Swaps the sorting priority.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <param name="totalResult">The total result.</param>
        private void SwapSortingPriority(ICollection<NavigationGroup> navigationGroups, int totalResult)
        {
            //LI-6559 - Shows IssuingInstitution group before Jurisdiction when Nederland/Rechtspraak, Nederland/Alternatieve Geschiloplossing, Europa/Rechtspraak and Caribisch Nederland/Rechtspraak are selected.
            //When the count for DocumentTypes=Rechtspraak is equal to the number of documents shows (so all docs shown are case law), apply the rule and swap the filters.
            var jurisdictionGroup = navigationGroups.Where(g => string.Equals(g.Field, LanguageField.GetJurisdictionHfField(UiCultureCode), StringComparison.Ordinal)).Select(g => g).FirstOrDefault();
            var issuingInstitutionGroup = navigationGroups.Where(g => string.Equals(g.Field, LanguageField.GetIssuingInstitutionHfField(UiCultureCode), StringComparison.Ordinal)).Select(g => g).FirstOrDefault();
            var rechtspraakDocumentType = navigationGroups.Where(g => string.Equals(g.Field, LanguageField.GetDocumentTypesField(UiCultureCode), StringComparison.Ordinal) && g.NavigationItems?.Count > 0).SelectMany(g => g.NavigationItems.Where(i => string.Equals(i.Value, DocumentTypes.Rechtspraak, StringComparison.OrdinalIgnoreCase)).Select(i => i)).FirstOrDefault();
            if (jurisdictionGroup != null && issuingInstitutionGroup != null && rechtspraakDocumentType != null && rechtspraakDocumentType.Count == totalResult)
            {
                var sortingPriorityJurisdiction = jurisdictionGroup.SortingPriority;
                var sortingPriorityIssuingInstitution = issuingInstitutionGroup.SortingPriority;
                jurisdictionGroup.SortingPriority = sortingPriorityIssuingInstitution;
                issuingInstitutionGroup.SortingPriority = sortingPriorityJurisdiction;
            }
        }

        /// <summary>
        /// Cleanups the specified navigation groups.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <param name="totalResult">The total result.</param>
        private void Cleanup(ICollection<NavigationGroup> navigationGroups, int totalResult)
        {
            var groupsToRemove = navigationGroups.Where(g => (_multiValuedFields.Contains(g.Field) && g.NavigationItems.Count > 1 && HasSameCountAsTotal(g.NavigationItems, totalResult)) || g.NavigationItems.Count == 0).Select(g => g).ToList();
            if (groupsToRemove.Count > 0)
            {
                foreach (var groupToRemove in groupsToRemove)
                {
                    navigationGroups.Remove(groupToRemove);
                }
            }
        }

        /// <summary>
        /// Determines whether the specified navigation items has same count as total.
        /// </summary>
        /// <param name="navigationItems">The navigation items.</param>
        /// <param name="totalResult">The total result.</param>
        /// <returns>
        ///   <c>true</c> if the specified navigation items has same count as total; otherwise, <c>false</c>.
        /// </returns>
        private static bool HasSameCountAsTotal(ICollection<NavigationItem> navigationItems, int totalResult)
        {
            return navigationItems.All(x => x.Count == totalResult);
        }

        /// <summary>
        /// Finalizes the publication year group display.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        private void FinalizePublicationYearGroupDisplay(ICollection<NavigationGroup> navigationGroups)
        {
            var publicationYearGroup = navigationGroups.Where(g => string.Equals(g.Field, CustomNavigations.PublicationYearGroup, StringComparison.Ordinal)).Select(g => g).FirstOrDefault();
            var publicationDateYear = navigationGroups.Where(g => string.Equals(g.Field, CustomNavigations.PublicationDateYear, StringComparison.Ordinal)).Select(g => g).FirstOrDefault();
            if (IsYearInSourceHf(navigationGroups))
            {
                if (publicationDateYear != null)
                {
                    navigationGroups.Remove(publicationDateYear);
                }
                if (publicationYearGroup != null)
                {
                    navigationGroups.Remove(publicationYearGroup);
                }
            }
            else if (publicationYearGroup != null && publicationDateYear != null)
            {
                if (publicationYearGroup.NavigationItems.Count > 1 && publicationDateYear.NavigationItems.Count > ConfigurationParameter.GroupNavigationItemsThreshold)
                {
                    navigationGroups.Remove(publicationDateYear);
                }
                else
                {
                    navigationGroups.Remove(publicationYearGroup);
                }
            }
        }

        /// <summary>
        /// Determines whether the specified source hf navigation groups has year.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <returns>
        ///   <c>true</c> if specified source hf navigation groups has year; otherwise, <c>false</c>.
        /// </returns>
        private bool IsYearInSourceHf(ICollection<NavigationGroup> navigationGroups)
        {
            var group = navigationGroups.Where(g => string.Equals(g.Field, LanguageField.GetSourceHfField(UiCultureCode), StringComparison.Ordinal)).Select(g => g).FirstOrDefault();
            return @group?.NavigationItems != null && @group.NavigationItems.Count > 0 && Regex.IsMatch(@group.NavigationItems.First().DisplayText, "^[0-9\\-/]+$", RegexOptions.None, TimeSpan.FromSeconds(60));
        }

        /// <summary>
        /// Gets the display name.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns display name
        /// </returns>
        private string GetDisplayName(string value, int? userId)
        {
            if (string.Equals(value, ConfigurationParameter.InternalContentTopLevelNavigationGroupName, StringComparison.OrdinalIgnoreCase) && userId.HasValue)
            {
                SetCompanyName(userId.Value);
                value = _companyName;
            }
            return value;
        }

        /// <summary>
        /// Sets the name of the company.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        private void SetCompanyName(int userId)
        {
            if (string.IsNullOrWhiteSpace(_companyName))
            {
                _companyName = _appUserRepository.GetCompanyNameByUser(userId);
            }
        }

        /// <summary>
        /// Gets the group sorting priority.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns sorting priority
        /// </returns>
        private double GetGroupSortingPriority(string value)
        {
            var priority = 9999999;
            if (!string.IsNullOrWhiteSpace(value) && GroupSortingPriority != null && GroupSortingPriority.ContainsKey(value))
            {
                priority = GroupSortingPriority[value];
            }
            return priority;
        }

        /// <summary>
        /// Determines whether the specified facet is jurisdiction top level.
        /// </summary>
        /// <param name="field">The field.</param>
        /// <param name="facet">The facet.</param>
        /// <returns>Returns true if top level; otherwise false.</returns>
        private bool IsJurisdictionTopLevel(string field, JsonFacet facet)
        {
            if (string.Equals(field, LanguageField.GetJurisdictionHfField(UiCultureCode), StringComparison.Ordinal) && facet.Buckets != null && facet.Buckets.Count > 0)
            {
                var parsedData = NavigationUtility.ParseFilterValue(facet.Buckets[0].Value);
                if (parsedData.Level == 1)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Parses the facet query.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <param name="result">The result.</param>
        private void ParseFacetQuery(ICollection<NavigationGroup> navigationGroups, SolrResult result)
        {
            if (result != null && result.FacetQueries.HasItem())
            {
                var collectionFacetData = result.FacetQueries.Where(item => item.Key.StartsWith(CustomNavigations.SourceCollection, StringComparison.OrdinalIgnoreCase) && item.Value > 0).Select(item => item).ToList();
                if (collectionFacetData.HasItem())
                {
                    var navigationGroup = new NavigationGroup
                    {
                        Field = CustomNavigations.SourceCollection,
                        SortingPriority = GetGroupSortingPriority(CustomNavigations.SourceCollection),
                        NavigationItems = new List<NavigationItem>()
                    };
                    foreach (var item in collectionFacetData)
                    {
                        var collectionData = item.Key.ToList("|");
                        if (collectionData.Count == 3)
                        {
                            navigationGroup.NavigationItems.Add(new NavigationItem
                            {
                                DisplayText = collectionData[2],
                                Value = collectionData[1],
                                Count = item.Value,
                            });
                        }
                    }
                    if (navigationGroup.NavigationItems.Count > 0)
                    {
                        navigationGroups.Add(navigationGroup);
                    }
                }
            }
        }

        /// <summary>
        /// Parses the facet range.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <param name="result">The result.</param>
        private void ParseFacetRange(ICollection<NavigationGroup> navigationGroups, SolrResult result)
        {
            if (result != null && result.FacetRanges != null && result.FacetRanges.Count > 0)
            {
                var publicationDateYearData = result.FacetRanges.Where(item => string.Equals(item.Key, SearchIndex.DatePublication, StringComparison.OrdinalIgnoreCase)).Select(item => item.Value).FirstOrDefault();
                if (publicationDateYearData != null && publicationDateYearData.Count > 0)
                {
                    var navigationGroup = new NavigationGroup
                    {
                        Field = CustomNavigations.PublicationDateYear,
                        SortingPriority = GetGroupSortingPriority(CustomNavigations.PublicationDateYear),
                        NavigationItems = new List<NavigationItem>()
                    };
                    foreach (var item in publicationDateYearData)
                    {
                        if (DateTime.TryParseExact(item.Key, DateFormat.UtcWithoutMillisecond, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime output))
                        {
                            var year = output.ToUniversalTime().Year.ToString(CultureInfo.InvariantCulture);
                            navigationGroup.NavigationItems.Add(new NavigationItem
                            {
                                DisplayText = year,
                                Value = year,
                                Count = item.Value,
                                SortingPriority = CalculateSortingPriority(0, year, CustomNavigations.PublicationDateYear)
                            });
                        }
                    }
                    if (navigationGroup.NavigationItems.Count > 0)
                    {
                        navigationGroups.Add(navigationGroup);
                    }
                }
            }
        }

        /// <summary>
        /// Determines whether the specified field is internal content.
        /// </summary>
        /// <param name="field">The field.</param>
        /// <param name="facet">The facet.</param>
        /// <returns>
        ///   <c>true</c> if the specified field is internal content; otherwise, <c>false</c>.
        /// </returns>
        private bool IsInternalContent(string field, JsonFacet facet)
        {
            return string.Equals(field, string.Format(CultureInfo.InvariantCulture, "{0}@{1}", LanguageField.GetSourceHfField(UiCultureCode), NavigationRequestProcessor.InternalContentPrefix), StringComparison.Ordinal) && facet.Buckets != null && facet.Buckets.Count > 0;
        }

        #endregion
    }
}
