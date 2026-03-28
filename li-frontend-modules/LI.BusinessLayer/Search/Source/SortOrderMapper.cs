using LI.Core.Common.Constants;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Sort order mapper class
    /// </summary>
    public static class SortOrderMapper
    {
        /// <summary>
        /// Gets the sorting mapping.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <param name="hasAlphabeticalFilter">if set to <c>true</c> then alphabetical filter selected.</param>
        /// <returns>
        /// Returns sorting order list
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed", Justification = "Deprecated rule in roslyn-analyzers")]
        public static ICollection<SortOrder> GetMapping(string value, string uiCultureCode, bool hasAlphabeticalFilter = false)
        {
            var sortingList = new List<SortOrder>();
            if (string.Equals(value, SourceSortOrder.PublicationDate, StringComparison.OrdinalIgnoreCase))
            {
                sortingList.Add(new SortOrder(SearchIndex.DatePublication, SortingDirection.Desc));
                sortingList.Add(new SortOrder(SearchIndex.Id, SortingDirection.Asc));
            }
            else if (string.Equals(value, SourceSortOrder.CurrentContent, StringComparison.OrdinalIgnoreCase))
            {
                sortingList.Add(new SortOrder(SearchIndex.Score, SortingDirection.Desc));
                sortingList.Add(new SortOrder(SearchIndex.DatePublication, SortingDirection.Desc));
            }
            else if (string.Equals(value, SourceSortOrder.RelevanceDesc, StringComparison.OrdinalIgnoreCase))
            {
                sortingList.Add(new SortOrder(SearchIndex.Score, SortingDirection.Desc));
                sortingList.Add(new SortOrder(hasAlphabeticalFilter ? LanguageField.GetLowercaseTitleField(uiCultureCode) : SearchIndex.SortNumber, SortingDirection.Asc));
            }
            else
            {
                sortingList.Add(new SortOrder(string.Equals(value, SourceSortOrder.Name, StringComparison.OrdinalIgnoreCase) && hasAlphabeticalFilter ? LanguageField.GetLowercaseTitleField(uiCultureCode) : SearchIndex.SortNumber, SortingDirection.Asc));
            }
            return sortingList;
        }
    }
}
