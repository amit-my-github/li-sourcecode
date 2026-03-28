using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Navigation;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.AcademicBookshop.Navigation;
using LI.Resources.Localization;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.AcademicBookshop.Navigation
{
    /// <summary>
    /// Navigation parser class
    /// </summary>
    public class NavigationParser : BusinessBase, INavigationParser
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public NavigationParser(string subSiteCode)
        {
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
        /// <returns>
        /// Returns navigation parse result
        /// </returns>
        public NavigationResult Parse(SolrResult result)
        {
            var parseResult = new NavigationResult();
            var navigationGroups = new List<FilterGroup>();
            if (result == null) return parseResult;
            ParseFacets(navigationGroups, result);
            navigationGroups = FinalizeNavigationProcessing(navigationGroups) as List<FilterGroup>;
            parseResult.NavigationGroups.AddRange(navigationGroups);
            return parseResult;
        }

        /// <summary>
        /// Gets the group sorting priority.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns sorting priority
        /// </returns>
        private int GetGroupSortingPriority(string value)
        {
            var priority = 10;
            if (!string.IsNullOrWhiteSpace(value) && GroupSortingPriority != null && GroupSortingPriority.ContainsKey(value))
            {
                priority = GroupSortingPriority[value];
            }
            return priority;
        }

        /// <summary>
        /// Parses the facets.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <param name="result">The result.</param>
        private void ParseFacets(ICollection<FilterGroup> navigationGroups, SolrResult result)
        {
            ParseFacetFields(navigationGroups, result);
            ParseJsonPublicationYearGroupFacets(navigationGroups, result);
            ParseFacetRange(navigationGroups, result);
            foreach (var navigationGroup in navigationGroups)
            {
                if (!string.Equals(navigationGroup.Field, CustomNavigations.PublicationYearGroup, StringComparison.Ordinal)) continue;
                var sortItems = navigationGroup.NavigationItems.OrderBy(n => n.SortingPriority).Select(n => n).ToList();
                navigationGroup.NavigationItems.Clear();
                navigationGroup.NavigationItems.AddRange(sortItems);
            }
        }

        

        /// <summary>
        /// Parses the facet fields.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <param name="result">The result.</param>
        private void ParseFacetFields(ICollection<FilterGroup> navigationGroups, SolrResult result)
        {
            if (result.FacetFields == null || result.FacetFields.Count == 0) return;
            foreach (var facet in result.FacetFields)
            {
                var navItem = new List<Model.BusinessModel.AcademicBookshop.Navigation.FilterItem>();
                var navigationGroup = new FilterGroup
                {
                    Field = facet.Key,
                    DisplayText = SetNavigationGroupText(facet.Key),
                    SortingPriority = GetGroupSortingPriority(facet.Key)
                };
                foreach (var facetItem in facet.Value)
                {
                    if (result.NumberFound != facetItem.Value)
                    {
                        navItem.Add(new Model.BusinessModel.AcademicBookshop.Navigation.FilterItem
                        {
                            DisplayText = facetItem.Key,
                            Value = facetItem.Key,
                            Count = facetItem.Value,
                            NavigationType = SetNavigationType(facet.Key)
                        });
                    }
                }
                if (navItem.Count > 0)
                {
                    navigationGroup.NavigationItems.AddRange(navItem.OrderBy(x => x.DisplayText).ToList());
                    navigationGroups.Add(navigationGroup);
                }
            }
        }

        /// <summary>
        /// Parses the json publication year group facets.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <param name="result">The result.</param>
        private void ParseJsonPublicationYearGroupFacets(ICollection<FilterGroup> navigationGroups, SolrResult result)
        {
            if (result.JsonFacet?.Facets == null || result.JsonFacet.Facets.Count == 0) return;
            foreach (var facet in result.JsonFacet.Facets)
            {
                var field = Regex.Replace(facet.Key, "@\\d+", string.Empty, RegexOptions.None, TimeSpan.FromSeconds(60));
                field = PublicationYearGroupProvider.IsPublicationYearGroup(field) ? CustomNavigations.PublicationYearGroup : field;
                var navigationItems = GetJsonFacetNavigationItems(facet, result.NumberFound);
                if (navigationItems.Count > 0)
                {
                    var navigationGroup = navigationGroups.Where(g => string.Equals(g.Field, field, StringComparison.Ordinal)).Select(g => g).FirstOrDefault();
                    if (navigationGroup == null)
                    {
                        navigationGroup = new FilterGroup { Field = field, SortingPriority = GetGroupSortingPriority(field), DisplayText = SetNavigationGroupText(field) };
                        navigationGroup.NavigationItems.AddRange(navigationItems);
                        navigationGroups.Add(navigationGroup);
                    }
                    else
                    {
                        ((List<Model.BusinessModel.AcademicBookshop.Navigation.FilterItem>)navigationGroup.NavigationItems).AddRange(navigationItems);
                    }
                }
            }
        }

        /// <summary>
        /// Gets the json facet navigation items.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <param name="numberFound">The number found.</param>
        /// <returns>
        /// Returns navigation items
        /// </returns>
        private static ICollection<Model.BusinessModel.AcademicBookshop.Navigation.FilterItem> GetJsonFacetNavigationItems(KeyValuePair<string, JsonFacet> facet, int numberFound)
        {
            var navigationItems = new List<Model.BusinessModel.AcademicBookshop.Navigation.FilterItem>();
            if (PublicationYearGroupProvider.IsPublicationYearGroup(facet.Key))
            {
                var publicationYearGroup = PublicationYearGroupProvider.GetByName(facet.Key);
                if (publicationYearGroup != null && facet.Value?.Count != null && facet.Value.Count.Value > 0 && facet.Value.Count.Value != numberFound)
                {
                    navigationItems.Add(new Model.BusinessModel.AcademicBookshop.Navigation.FilterItem
                    {
                        DisplayText = publicationYearGroup.Name,
                        Value = Search.Navigation.NavigationUtility.EscapeFieldValueSeparator(publicationYearGroup.Name),
                        Count = facet.Value.Count.Value,
                        SortingPriority = publicationYearGroup.SortingPriority
                    });
                }
            }
            return navigationItems;
        }

        /// <summary>
        /// Finalizes the navigation processing.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <returns>
        /// Returns navigation groups
        /// </returns>
        private static ICollection<FilterGroup> FinalizeNavigationProcessing(ICollection<FilterGroup> navigationGroups)
        {
            FinalizePublicationYearGroupDisplay(navigationGroups);
            return navigationGroups;
        }

        /// <summary>
        /// Finalizes the publication year group display.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        private static void FinalizePublicationYearGroupDisplay(ICollection<FilterGroup> navigationGroups)
        {
            var publicationYearGroup = navigationGroups.Where(g => string.Equals(g.Field, CustomNavigations.PublicationYearGroup, StringComparison.Ordinal)).Select(g => g).FirstOrDefault();
            var publicationDateYear = navigationGroups.Where(g => string.Equals(g.Field, CustomNavigations.PublicationDateYear, StringComparison.Ordinal)).Select(g => g).FirstOrDefault();
            if (publicationYearGroup != null && publicationDateYear != null)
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
        /// Parses the facet range.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <param name="result">The result.</param>
        private void ParseFacetRange(ICollection<FilterGroup> navigationGroups, SolrResult result)
        {
            if (result?.FacetRanges != null && result.FacetRanges.Count > 0)
            {
                var publicationDateYearData = result.FacetRanges.Where(item => string.Equals(item.Key, SearchIndex.DatePublication, StringComparison.OrdinalIgnoreCase)).Select(item => item.Value).FirstOrDefault();
                if (publicationDateYearData != null && publicationDateYearData.Count > 0)
                {
                    var navigationGroup = new FilterGroup
                    {
                        Field = CustomNavigations.PublicationDateYear,
                        DisplayText = TextResourceManager.GetResource(TextResourceKeys.SearchNavigationGroupPublicationYear, UiCultureCode),
                        SortingPriority = GetGroupSortingPriority(CustomNavigations.PublicationDateYear)
                    };
                    foreach (var item in publicationDateYearData)
                    {
                        if (DateTime.TryParseExact(item.Key, DateFormat.UtcWithoutMillisecond, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime output) && item.Value != result.NumberFound)
                        {
                            var year = output.ToUniversalTime().Year.ToString(CultureInfo.InvariantCulture);
                            navigationGroup.NavigationItems.Add(new Model.BusinessModel.AcademicBookshop.Navigation.FilterItem
                            {
                                DisplayText = year,
                                Value = year,
                                Count = item.Value,
                            });
                        }
                    }
                    if (navigationGroup.NavigationItems.Count > 0)
                    {
                        var sortItems = navigationGroup.NavigationItems.OrderByDescending(n => n.DisplayText).Select(n => n).ToList();
                        navigationGroup.NavigationItems.Clear();
                        navigationGroup.NavigationItems.AddRange(sortItems);
                        navigationGroups.Add(navigationGroup);
                    }
                }
            }
        }

        /// <summary>
        /// Sets the library shop filter text.
        /// </summary>
        /// <param name="facetKey">The value.</param>
        /// <returns>
        /// Returns display text 
        /// </returns>
        private string SetNavigationGroupText(string facetKey)
        {
            var text = facetKey;
            if (string.Equals(facetKey, SearchIndex.Publisher, StringComparison.OrdinalIgnoreCase))
            {
                text = TextResourceManager.GetResource(TextResourceKeys.Publisher, UiCultureCode);
            }
            else if (string.Equals(facetKey, SearchIndex.LawArea, StringComparison.OrdinalIgnoreCase))
            {
                text = TextResourceManager.GetResource(TextResourceKeys.LawArea, UiCultureCode);
            }
            else if (string.Equals(facetKey, CustomNavigations.PublicationYearGroup, StringComparison.OrdinalIgnoreCase))
            {
                text = TextResourceManager.GetResource(TextResourceKeys.SearchNavigationGroupPublicationYear, UiCultureCode);
            }
            return text;
        }

        /// <summary>
        /// Sets the type of the navigation.
        /// </summary>
        /// <param name="facetKey">The facet key.</param>
        /// <returns>
        /// Returns navigation type
        /// </returns>
        private static string SetNavigationType(string facetKey)
        {
            var text = facetKey;
            if (string.Equals(facetKey, SearchIndex.Publisher, StringComparison.OrdinalIgnoreCase))
            {
                text = FilterType.Publisher;
            }
            else if (string.Equals(facetKey, SearchIndex.LawArea, StringComparison.OrdinalIgnoreCase))
            {
                text = FilterType.LawArea;
            }
            return text;
        }


        #endregion

    }
}