using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search.Navigation;
using LI.SolrClient.Core;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Search.Navigation
{
    /// <summary>
    /// Navigation utility class
    /// </summary>
    public static class NavigationUtility
    {
        #region Member variables

        private static readonly List<string> InvalidFields = new List<string> { CustomNavigations.CustomFilters, CustomNavigations.DocumentLink, CustomNavigations.DossierTags, CustomNavigations.CollectionFilter };

        /// <summary>
        /// The default sorting priority of series
        /// </summary>
        private const int DefaultSortingPriorityOfSeries = 100;

        #endregion

        #region Methods

        /// <summary>
        /// Escapes the field value separator.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns value with escape separator
        /// </returns>
        public static string EscapeFieldValueSeparator(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? value : Regex.Replace(value, NavigationSeparator.FieldValueSeparator, "\\" + NavigationSeparator.FieldValueSeparator, RegexOptions.None, TimeSpan.FromSeconds(60));
        }

        /// <summary>
        /// Clear escape form field value for separator.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns value without escaping
        /// </returns>
        public static string UnescapeFieldValueSeparator(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? value : Regex.Replace(value, "\\\\" + NavigationSeparator.FieldValueSeparator, NavigationSeparator.FieldValueSeparator, RegexOptions.None, TimeSpan.FromSeconds(60));
        }

        /// <summary>
        /// Parses the navigation.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <returns>Returns navigation</returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static IDictionary<int, ICollection<RawFilter>> ParseNavigation(ICollection<string> data)
        {
            var output = new Dictionary<int, ICollection<RawFilter>>();
            if (data == null) return output;
            foreach (var navigationSelection in data)
            {
                if (string.IsNullOrWhiteSpace(navigationSelection)) continue;
                var isNegative = IsNegativeFilter(navigationSelection);
                var filters = new List<RawFilter>();
                var navigationItems = RemoveNegativeOperator(navigationSelection).Split(new[] { NavigationSeparator.MultipleFilterSeparator }, StringSplitOptions.RemoveEmptyEntries).ToList();
                var parsedFilters = navigationItems.Select(ParseFilter).Where(value => !string.IsNullOrWhiteSpace(value?.Item1) && value.Item2 != null && value.Item2.Count > 0).Select(value => value).ToList();
                foreach (var parsedFilter in parsedFilters)
                {
                    if (string.IsNullOrWhiteSpace(parsedFilter.Item1) || Array.Exists(parsedFilter.Item1.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries), InvalidFields.Contains)) continue;
                    var filter = filters.Find(x => string.Equals(x.Field, parsedFilter.Item1, StringComparison.Ordinal));
                    if (filter == null)
                    {
                        filter = new RawFilter(parsedFilter.Item1) { IsNegative = isNegative };
                        filter.Values.AddRange(parsedFilter.Item2);
                        filters.Add(filter);
                    }
                    else
                    {
                        filter.Values.AddRange(parsedFilter.Item2);
                    }
                }
                if (filters.Count > 0)
                {
                    output.Add(output.Count + 1, filters);
                }
            }
            return output;
        }

        /// <summary>
        /// Parses the filter value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns Filter item
        /// </returns>
        public static FilterItem ParseFilterValue(string value)
        {
            FilterItem item = null;
            const string separator = "_";
            if (!string.IsNullOrWhiteSpace(value))
            {
                var filterData = value.Split('|').ToArray();
                if (filterData.Length > 1)
                {
                    var index = string.Equals(filterData[filterData.Length - 1], "*", StringComparison.Ordinal) ? (filterData.Length - 2) : (filterData.Length - 1);
                    var data = filterData[index].Split(new[] { separator }, StringSplitOptions.None).ToArray();
                    if (data.Length > 1)
                    {
                        item = new FilterItem
                        {
                            Level = Convert.ToInt32(filterData[0], CultureInfo.InvariantCulture),
                            Value = data[1],
                            SortingPriority = Convert.ToInt32(data[0], CultureInfo.InvariantCulture)
                        };
                        if (index > 1)
                        {
                            var parentData = filterData[index - 1].Split(new[] { separator }, StringSplitOptions.None).ToArray();
                            if (parentData.Length > 1)
                            {
                                item.ParentValue = parentData[1];
                                item.ParentSortingPriority = Convert.ToInt32(parentData[0], CultureInfo.InvariantCulture);
                            }
                        }
                    }
                }
            }
            return item;
        }

        /// <summary>
        /// Parses the series filter value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns Filter item
        /// </returns>
        public static FilterItem ParseSeriesFilterValue(string value)
        {
            FilterItem filterItem = null;
            if (!string.IsNullOrWhiteSpace(value))
            {
                filterItem = new FilterItem();
                var indexOfSeparator = value.IndexOf("_", StringComparison.Ordinal);
                if (indexOfSeparator >= 0)
                {
                    filterItem.Value = value.Substring(indexOfSeparator + 1);
                    filterItem.SortingPriority = indexOfSeparator > 0 ? Convert.ToInt32(value.Substring(0, indexOfSeparator), CultureInfo.InvariantCulture) : DefaultSortingPriorityOfSeries;
                }
                else
                {
                    filterItem.SortingPriority = DefaultSortingPriorityOfSeries;
                    filterItem.Value = value;
                }
            }
            return filterItem;
        }

        /// <summary>
        /// Determines whether the specified facet is hierarchical facet.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>Returns true if hierarchical facet; otherwise false.</returns>
        public static bool IsHierarchicalFacet(string facet)
        {
            return !string.IsNullOrWhiteSpace(facet) && facet.EndsWith("_HF", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Determines whether the specified facet is field collapsing facet.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>Returns true if field collapsing facet; otherwise false.</returns>
        public static bool IsFieldCollapsingFacet(string facet)
        {
            return !string.IsNullOrWhiteSpace(facet) && facet.EndsWith("_FC", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Gets the filter.
        /// </summary>
        /// <param name="rawFilters">The raw filters.</param>
        /// <returns>Returns solr query</returns>
        public static ISolrQuery GetFilter(ICollection<RawFilter> rawFilters)
        {
            var filters = new List<ISolrQuery>();
            if (rawFilters != null && rawFilters.Count > 0)
            {
                foreach (var item in rawFilters.Where(item => item.Values.Count > 0 && !string.Equals(item.Field, CustomNavigations.SourceCollection, StringComparison.OrdinalIgnoreCase)).ToList())
                {
                    if (string.Equals(item.Field, CustomNavigations.PublicationYearGroup, StringComparison.OrdinalIgnoreCase))
                    {
                        AddPublicationYearGroupFilter(item, filters);
                    }
                    else if (string.Equals(item.Field, CustomNavigations.PublicationDateYear, StringComparison.OrdinalIgnoreCase))
                    {
                        AddPublicationDateYearFilter(item, filters);
                    }
                    else
                    {
                        var values = item.Values.Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => v.EndsWith("|*", StringComparison.Ordinal) ? new FieldValue(v, false) { EscapeType = SpecialCharacterEscapeType.BooleanQueryWithSpace } : new FieldValue(v)).ToList();
                        //Negative query with AND/OR is not working. To fix, AND with *:* is needed. e.g (*:* AND NOT A:B) //https://cwiki.apache.org/confluence/display/solr/NegativeQueryProblems
                        filters.Add(item.IsNegative ? (ISolrQuery)new SolrMultipleCriteriaQuery(new List<ISolrQuery> { SolrQuery.All, new SolrMultipleValueFieldQuery(item.Field, values).Not() }, QueryOperator.And) : new SolrMultipleValueFieldQuery(item.Field, values));
                    }
                }
            }
            return filters.Count > 0 ? CreateQuery(filters) : null;
        }

        /// <summary>
        /// Creates the query.
        /// </summary>
        /// <param name="filters">The filters.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        private static ISolrQuery CreateQuery(List<ISolrQuery> filters)
        {
            return filters.Count > 1 ? new SolrMultipleCriteriaQuery(filters, QueryOperator.And) : filters[0];
        }

        /// <summary>
        /// Gets the breadcrumb.
        /// </summary>
        /// <param name="rawFilters">The raw filters.</param>
        /// <param name="internalNavigation">The internal navigation.</param>
        /// <param name="companyName">Name of the company.</param>
        /// <returns>
        /// Returns breadcrumb
        /// </returns>
        public static string GetBreadcrumb(ICollection<RawFilter> rawFilters, string internalNavigation, string companyName)
        {
            var filters = new StringBuilder();
            if (rawFilters != null && rawFilters.Count > 0)
            {
                foreach (var item in rawFilters.Where(item => item.Values.Count > 0 && !string.Equals(item.Field, CustomNavigations.SourceCollection, StringComparison.OrdinalIgnoreCase)).ToList())
                {
                    string text = GetBreadcrumbText(internalNavigation, companyName, item);
                    if (string.IsNullOrWhiteSpace(text)) continue;
                    if (filters.Length > 0)
                    {
                        filters.Append(", ");
                    }
                    filters.Append(text);
                }
            }
            return filters.ToString();
        }

        /// <summary>
        /// Gets the last hierarchical facet selection.
        /// </summary>
        /// <param name="rawFilters">The raw filters.</param>
        /// <returns>
        /// Returns last hierarchical facet selection list
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static ICollection<RawFilter> GetLastHierarchicalFacetSelection(IDictionary<int, ICollection<RawFilter>> rawFilters)
        {
            var hierarchicalFacets = new List<RawFilter>();
            if (rawFilters != null && rawFilters.Count > 0)
            {
                foreach (var item in rawFilters.Where(item => item.Value != null).Select(item => item.Value.Where(f => IsHierarchicalFacet(f.Field)).Select(f => f).ToList()).Where(facets => facets.Count > 0).SelectMany(facets => facets))
                {
                    var filter = hierarchicalFacets.Find(x => string.Equals(x.Field, item.Field, StringComparison.Ordinal));
                    if (filter != null)
                    {
                        filter.IsNegative = item.IsNegative;
                        filter.Values.Clear();
                        filter.Values.AddRange(item.Values);
                    }
                    else
                    {
                        filter = new RawFilter(item.Field) { IsNegative = item.IsNegative };
                        filter.Values.AddRange(item.Values);
                        hierarchicalFacets.Add(filter);
                    }
                }
            }
            return hierarchicalFacets;
        }

        /// <summary>
        /// Gets the facet prefixes.
        /// </summary>
        /// <param name="field">The field.</param>
        /// <param name="hierarchicalFacets">The hierarchical facets.</param>
        /// <returns>
        /// Returns facet prefixes
        /// </returns>
        public static ICollection<string> GetFacetPrefixes(string field, ICollection<RawFilter> hierarchicalFacets)
        {
            List<string> prefixes = null;
            var filter = hierarchicalFacets?.FirstOrDefault(x => string.Equals(x.Field, field, StringComparison.Ordinal));
            if (!string.IsNullOrWhiteSpace(field) && hierarchicalFacets != null && hierarchicalFacets.Count > 0 && filter != null)
            {
                prefixes = new List<string>();
                if (filter.Values.Count == 1 && !filter.IsNegative)
                {
                    var currentSelection = filter.Values.First();
                    var index = currentSelection.IndexOf("|", StringComparison.Ordinal);
                    if (index > -1)
                    {
                        var level = Convert.ToInt32(currentSelection.Substring(0, index), CultureInfo.InvariantCulture) + 1;
                        var value = currentSelection.Substring(index);
                        prefixes.Add(GetFacetPrefixValue(level, value));
                    }
                }
                else
                {
                    foreach (var currentSelection in filter.Values)
                    {
                        var index = currentSelection.IndexOf("|", StringComparison.Ordinal);
                        if (index > -1)
                        {
                            var level = Convert.ToInt32(currentSelection.Substring(0, index), CultureInfo.InvariantCulture);
                            if (level != 0 && !(level == 1 && (string.Equals(field, SearchIndex.JurisdictionHf, StringComparison.Ordinal) || string.Equals(field, SearchIndex.JurisdictionHfDutchBelgium, StringComparison.Ordinal) || string.Equals(field, SearchIndex.JurisdictionHfFrenchBelgium, StringComparison.Ordinal))) && !(level == 1 && (string.Equals(field, SearchIndex.SourceHf, StringComparison.Ordinal) || string.Equals(field, SearchIndex.SourceHfDutchBelgium, StringComparison.Ordinal) || string.Equals(field, SearchIndex.SourceHfFrenchBelgium, StringComparison.Ordinal)) && currentSelection.StartsWith(GetInternalContentValue(1) + "|", StringComparison.OrdinalIgnoreCase)))
                            {
                                var lastIndex = currentSelection.LastIndexOf("|", StringComparison.Ordinal);
                                var part = currentSelection.Substring(index, lastIndex - index);
                                var final = GetFacetPrefixValue(level, part);
                                if (!prefixes.Contains(final))
                                {
                                    prefixes.Add(final);
                                }
                            }
                        }
                    }
                }
            }
            return prefixes;
        }

        /// <summary>
        /// Gets the auto click filters.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <param name="totalResult">The total result.</param>
        /// <param name="autoClickFields">The automatic click fields.</param>
        /// <returns>
        /// Returns auto click filters
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#")]
        public static ICollection<string> GetAutoClickFilters(ICollection<NavigationGroup> navigationGroups, int totalResult, out ICollection<string> autoClickFields)
        {
            ICollection<string> filters = new List<string>();
            autoClickFields = new List<string>();
            if (ConfigurationParameter.AutoClickEnabled && navigationGroups != null && navigationGroups.Count > 0)
            {
                var navigationItems = navigationGroups.Where(g => g.NavigationItems.Count == 1 && g.NavigationItems.First().Count == totalResult).Select(g => g).ToList();
                foreach (var item in navigationItems)
                {
                    filters.Add($"{item.Field}{NavigationSeparator.FieldValueSeparator}{item.NavigationItems.First().Value}");
                    autoClickFields.Add(item.Field);
                }
            }
            return filters;
        }

        /// <summary>
        /// Determines whether the specified filter is valid.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns>Returns true if valid; otherwise false.</returns>
        public static bool IsValidFilter(string filter)
        {
            if (string.IsNullOrWhiteSpace(filter)) return false;
            var data = ParseFilter(filter);
            return data != null && !Array.Exists(data.Item1.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries), InvalidFields.Contains);
        }

        /// <summary>
        /// Parses the filter.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns>
        /// Returns filter list with field
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static Tuple<string, ICollection<string>> ParseFilter(string filter)
        {
            Tuple<string, ICollection<string>> data = null;
            if (!string.IsNullOrWhiteSpace(filter))
            {
                var separatorIndex = filter.IndexOf(NavigationSeparator.FieldValueSeparator, StringComparison.Ordinal);
                if (separatorIndex > -1)
                {
                    var key = filter.Substring(0, separatorIndex);
                    var value = filter.Substring(separatorIndex + 1);
                    data = new Tuple<string, ICollection<string>>(key, value.Split(new[] { NavigationSeparator.MultipleFilterValueSeparator }, StringSplitOptions.RemoveEmptyEntries).Select(UnescapeFieldValueSeparator).ToList());
                }
            }
            return data;
        }

        /// <summary>
        /// Gets the group sorting priority.
        /// </summary>
        /// <returns>
        /// Returns group sorting priority
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static IDictionary<string, int> GetGroupSortingPriority()
        {
            var groupSortingPriority = new Dictionary<string, int>
            {
                {SearchIndex.JurisdictionHf, GroupSortingPriority.GetSortingPriority(SearchIndex.JurisdictionHf)},
                {SearchIndex.JurisdictionHfDutchBelgium, GroupSortingPriority.GetSortingPriority(SearchIndex.JurisdictionHfDutchBelgium)},
                {SearchIndex.JurisdictionHfFrenchBelgium, GroupSortingPriority.GetSortingPriority(SearchIndex.JurisdictionHfFrenchBelgium)},
                {SearchIndex.IssuingInstitutionHf, GroupSortingPriority.GetSortingPriority(SearchIndex.IssuingInstitutionHf)},
                {SearchIndex.IssuingInstitutionHfDutchBelgium, GroupSortingPriority.GetSortingPriority(SearchIndex.IssuingInstitutionHfDutchBelgium)},
                {SearchIndex.IssuingInstitutionHfFrenchBelgium, GroupSortingPriority.GetSortingPriority(SearchIndex.IssuingInstitutionHfFrenchBelgium)},
                {SearchIndex.SourceHf, GroupSortingPriority.GetSortingPriority(SearchIndex.SourceHf)},
                {SearchIndex.SourceHfDutchBelgium, GroupSortingPriority.GetSortingPriority(SearchIndex.SourceHfDutchBelgium)},
                {SearchIndex.SourceHfFrenchBelgium, GroupSortingPriority.GetSortingPriority(SearchIndex.SourceHfFrenchBelgium)},
                {CustomNavigations.PublicationYearGroup, GroupSortingPriority.GetSortingPriority(CustomNavigations.PublicationYearGroup)},
                {CustomNavigations.PublicationDateYear, GroupSortingPriority.GetSortingPriority(CustomNavigations.PublicationDateYear)},
                {SearchIndex.Topic, GroupSortingPriority.GetSortingPriority(SearchIndex.Topic)},
                {SearchIndex.TopicDutchBelgium, GroupSortingPriority.GetSortingPriority(SearchIndex.TopicDutchBelgium)},
                {SearchIndex.TopicFrenchBelgium, GroupSortingPriority.GetSortingPriority(SearchIndex.TopicFrenchBelgium)},
                {SearchIndex.Status, GroupSortingPriority.GetSortingPriority(SearchIndex.Status)},
                {SearchIndex.StatusDutchBelgium, GroupSortingPriority.GetSortingPriority(SearchIndex.StatusDutchBelgium)},
                {SearchIndex.StatusFrenchBelgium, GroupSortingPriority.GetSortingPriority(SearchIndex.StatusFrenchBelgium)},
                {SearchIndex.CategoriesHf, GroupSortingPriority.GetSortingPriority(SearchIndex.CategoriesHf)},
                {SearchIndex.CategoriesHfDutchBelgium, GroupSortingPriority.GetSortingPriority(SearchIndex.CategoriesHfDutchBelgium)},
                {SearchIndex.CategoriesHfFrenchBelgium, GroupSortingPriority.GetSortingPriority(SearchIndex.CategoriesHfFrenchBelgium)},
                {SearchIndex.LawArea, GroupSortingPriority.GetSortingPriority(SearchIndex.LawArea)},
                {SearchIndex.LawAreaDutchBelgium, GroupSortingPriority.GetSortingPriority(SearchIndex.LawAreaDutchBelgium)},
                {SearchIndex.LawAreaFrenchBelgium, GroupSortingPriority.GetSortingPriority(SearchIndex.LawAreaFrenchBelgium)},
                {SearchIndex.Annotated, GroupSortingPriority.GetSortingPriority(SearchIndex.Annotated)},
                {SearchIndex.Authors, GroupSortingPriority.GetSortingPriority(SearchIndex.Authors)},
                {SearchIndex.Publisher, GroupSortingPriority.GetSortingPriority(SearchIndex.Publisher)},
                {SearchIndex.ParlDossierNumber, GroupSortingPriority.GetSortingPriority(SearchIndex.ParlDossierNumber)}
            };
            return groupSortingPriority;
        }

        /// <summary>
        /// Determines whether the specified filter is negative filter.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns>
        ///   <c>true</c> if the specified filter is negative filter; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsNegativeFilter(string filter)
        {
            return !string.IsNullOrWhiteSpace(filter) && filter.Trim().StartsWith("-", StringComparison.Ordinal);
        }

        /// <summary>
        /// Removes the negative operator.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns>Return filter without negative operator</returns>
        public static string RemoveNegativeOperator(string filter)
        {
            return filter?.Trim().TrimStart('-');
        }

        /// <summary>
        /// Gets the internal content value.
        /// </summary>
        /// <param name="level">The level.</param>
        /// <returns>Returns internal content value</returns>
        public static string GetInternalContentValue(int level)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0}|100_Intern", level);
        }

        /// <summary>
        /// Gets the book information from search fc.
        /// </summary>
        /// <param name="searchFc">The search fc.</param>
        /// <returns>Returns book information</returns>
        public static BookInformation GetBookInformationFromSearchFc(string searchFc)
        {
            BookInformation bookInformation = null;
            if (!string.IsNullOrWhiteSpace(searchFc))
            {
                const string separator = "_";
                var filterData = searchFc.Split('|').ToArray();
                if (filterData.Length > 1)
                {
                    var data = filterData[1].Split(new[] { separator }, StringSplitOptions.None).ToArray();
                    if (data.Length > 1)
                    {
                        if (filterData.Length > 2)
                        {
                            var lastItemData = filterData[filterData.Length - 1].Split(new[] { separator }, StringSplitOptions.None).ToArray();
                            if (lastItemData.Length > 1)
                            {
                                bookInformation = new BookInformation { Title = lastItemData[1], SourceType = data[1] };
                            }
                        }
                        else
                        {
                            bookInformation = new BookInformation { Title = data[1] };
                        }
                    }
                }
            }
            return bookInformation;
        }

        /// <summary>
        /// Gets the parliament dossier number text.
        /// </summary>
        /// <param name="fullNumber">The full number.</param>
        /// <param name="name">The name.</param>
        /// <returns>Returns parliament dossier number text</returns>
        public static string GetParliamentDossierNumberText(string fullNumber, string name)
        {
            return string.IsNullOrWhiteSpace(fullNumber) ? string.Empty : CreateParliamentDossierNumberText(fullNumber, name);
        }

        /// <summary>
        /// Adds the publication year group filter.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <param name="filters">The filters.</param>
        public static void AddPublicationYearGroupFilter(RawFilter item, ICollection<ISolrQuery> filters)
        {
            var innerQueries = (from value in item.Values select PublicationYearGroupProvider.GetByName(value) into @group where @group != null select item.IsNegative ? new SolrMultipleCriteriaQuery(new List<ISolrQuery> { SolrQuery.All, new SolrNotQuery(@group.Filter) }, QueryOperator.And) : @group.Filter).ToList();
            if (innerQueries.Count > 0)
            {
                filters.Add(new SolrMultipleCriteriaQuery(innerQueries));
            }
        }

        /// <summary>
        /// Adds the publication date year filter.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <param name="filters">The filters.</param>
        public static void AddPublicationDateYearFilter(RawFilter item, ICollection<ISolrQuery> filters)
        {
            var innerQueries = (from value in item.Values select GetPublicationDateYearFilter(value) into query where query != null select item.IsNegative ? new SolrMultipleCriteriaQuery(new List<ISolrQuery> { SolrQuery.All, new SolrNotQuery(query) }, QueryOperator.And) : query).ToList();
            if (innerQueries.Count > 0)
            {
                filters.Add(new SolrMultipleCriteriaQuery(innerQueries));
            }
        }

        /// <summary>
        /// Determines whether the specified filters has filter on field.
        /// </summary>
        /// <param name="filters">The filters.</param>
        /// <param name="field">The field.</param>
        /// <returns>
        ///   <c>true</c> if the specified filters has filter on field; otherwise, <c>false</c>.
        /// </returns>
        public static bool HasFilter(ICollection<string> filters, string field)
        {
            if (filters != null && filters.Count > 0)
            {
                var groupedData = ParseNavigation(filters);
                if (groupedData != null && groupedData.Count > 0)
                {
#pragma warning disable S3267 // Loops should be simplified with "LINQ" expressions
                    foreach (var item in groupedData.Where(item => item.Value != null).SelectMany(x => x.Value).ToList())
                    {
                        if (string.Equals(item.Field, field, StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }
                    }
#pragma warning restore S3267 // Loops should be simplified with "LINQ" expressions
                }
            }
            return false;
        }

        /// <summary>
        /// Creates the parliament dossier number text.
        /// </summary>
        /// <param name="fullNumber">The full number.</param>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns parliament dossier number text
        /// </returns>
        private static string CreateParliamentDossierNumberText(string fullNumber, string name)
        {
            return string.IsNullOrWhiteSpace(name) ? fullNumber.Trim() : string.Format(CultureInfo.InvariantCulture, "{0} - {1}", fullNumber.Trim(), name.Trim());
        }

        /// <summary>
        /// Gets the display name.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="internalNavigation">The internal navigation.</param>
        /// <param name="companyName">Name of the company.</param>
        /// <returns>
        /// Returns display name
        /// </returns>
        private static string GetDisplayName(string value, string internalNavigation, string companyName)
        {
            if (string.Equals(value, internalNavigation, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(companyName))
            {
                value = companyName;
            }
            return value;
        }

        /// <summary>
        /// Gets the publication date year filter.
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        private static ISolrQuery GetPublicationDateYearFilter(string year)
        {
            ISolrQuery query = null;
            if (!string.IsNullOrWhiteSpace(year) && year.IsNumeric() && int.TryParse(year, NumberStyles.None, CultureInfo.InvariantCulture, out int numericYear) && numericYear <= DateTime.MaxValue.Year && numericYear >= DateTime.MinValue.Year)
            {
                query = new SolrRangeQuery<SolrDate?>(SearchIndex.DatePublication, new SolrDate(new DateTime(numericYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), true), new SolrDate(new DateTime(numericYear, 12, 31, 0, 0, 0, DateTimeKind.Unspecified), true));
            }
            return query;
        }

        /// <summary>
        /// Gets the facet prefix value.
        /// </summary>
        /// <param name="level">The level.</param>
        /// <param name="value">The value.</param>
        /// <returns>Returns facet prefix</returns>
        private static string GetFacetPrefixValue(int level, string value)
        {
            return level.ToString(CultureInfo.InvariantCulture) + value.TrimEnd('*').TrimEnd('|') + "|";
        }

        /// <summary>
        /// Gets the breadcrumb text.
        /// </summary>
        /// <param name="internalNavigation">The internal navigation.</param>
        /// <param name="companyName">Name of the company.</param>
        /// <param name="item">The item.</param>
        /// <returns>
        /// Returns breadcrumb text
        /// </returns>
        private static string GetBreadcrumbText(string internalNavigation, string companyName, RawFilter item)
        {
            var text = ((List<string>)item.Values).ToSeparateString(", ");
            if (IsHierarchicalFacet(item.Field) || IsFieldCollapsingFacet(item.Field))
            {
                text = item.Values.Select(ParseFilterValue).Where(i => i != null).Select(i => GetDisplayName(i.Value, internalNavigation, companyName)).ToList().ToSeparateString(", ");
            }
            else if (string.Equals(SearchIndex.Series, item.Field, StringComparison.OrdinalIgnoreCase))
            {
                text = item.Values.Select(ParseSeriesFilterValue).Where(i => i != null).Select(x => x.Value).ToList().ToSeparateString(", ");
            }
            return text;
        }

        #endregion

    }
}
