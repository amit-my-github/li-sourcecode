using LI.Core.Common.Constants;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.SolrClient.Search;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LI.BusinessLayer.Search.TextSearch
{
    /// <summary>
    /// Sort order mapper class
    /// </summary>
    public static class SortOrderMapper
    {
        #region Methods

        /// <summary>
        /// Gets the mapping.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns solr sorting order
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        public static ICollection<SortOrder> GetMapping(string value, string uiCultureCode)
        {
            Collection<SortOrder> sorting;
            switch (value)
            {
                case TextSearchSortOrder.PublicationDateDesc:
                    sorting = new Collection<SortOrder> { new SortOrder(SearchIndex.DatePublication, SortingDirection.Desc), new SortOrder(SearchIndex.Id, SortingDirection.Asc) };
                    break;
                case TextSearchSortOrder.EnactmentDateDesc:
                    sorting = new Collection<SortOrder> { new SortOrder(SearchIndex.DateEnactment, SortingDirection.Desc), new SortOrder(SearchIndex.Id, SortingDirection.Asc) };
                    break;
                case TextSearchSortOrder.PublicationDateAsc:
                    sorting = new Collection<SortOrder> { new SortOrder(SearchIndex.DatePublication, SortingDirection.Asc), new SortOrder(SearchIndex.Id, SortingDirection.Asc) };
                    break;
                case SourceSearchSortOrder.PublicationDateDesc:
                    sorting = new Collection<SortOrder> { new SortOrder(SearchIndex.SortNumber, SortingDirection.Asc), new SortOrder(SearchIndex.DatePublication, SortingDirection.Desc), new SortOrder(SearchIndex.Id, SortingDirection.Asc) };
                    break;
                case SourceSearchSortOrder.EnactmentDateDesc:
                    sorting = new Collection<SortOrder> { new SortOrder(SearchIndex.DateEnactment, SortingDirection.Desc), new SortOrder(SearchIndex.SortNumber, SortingDirection.Desc), new SortOrder(SearchIndex.Id, SortingDirection.Asc) };
                    break;
                case SourceSearchSortOrder.PublicationDateAsc:
                    sorting = new Collection<SortOrder> { new SortOrder(SearchIndex.SortNumber, SortingDirection.Desc), new SortOrder(SearchIndex.DatePublication, SortingDirection.Asc), new SortOrder(SearchIndex.Id, SortingDirection.Asc) };
                    break;
                case SpecialFeatureSearchSortOrder.Default:
                    sorting = new Collection<SortOrder> {new SortOrder(SearchIndex.SortNumber, SortingDirection.Asc), new SortOrder(SearchIndex.DateEnactment, SortingDirection.Desc), new SortOrder(SearchIndex.DatePublication, SortingDirection.Desc), new SortOrder(SearchIndex.SearchNumber, SortingDirection.Desc)};
                    break;
                case SpecialFeatureSearchSortOrder.DefaultWithScore:
                    sorting = new Collection<SortOrder> { new SortOrder(SearchIndex.Score, SortingDirection.Desc), new SortOrder(SearchIndex.SortNumber, SortingDirection.Asc), new SortOrder(SearchIndex.DateEnactment, SortingDirection.Desc), new SortOrder(SearchIndex.DatePublication, SortingDirection.Desc), new SortOrder(SearchIndex.SearchNumber, SortingDirection.Desc) };
                    break;
                case SourceSortOrder.PublicationDate:
                    sorting = new Collection<SortOrder> { new SortOrder(SearchIndex.DatePublication, SortingDirection.Desc), new SortOrder(SearchIndex.Id, SortingDirection.Asc) };
                    break;
                case SourceSortOrder.CurrentContent:
                    sorting = new Collection<SortOrder> { new SortOrder(SearchIndex.Score, SortingDirection.Desc), new SortOrder(SearchIndex.DatePublication, SortingDirection.Desc) };
                    break;
                case SourceSortOrder.Name:
                    sorting = new Collection<SortOrder> { new SortOrder(SearchIndex.SortNumber, SortingDirection.Asc) };
                    break;
                case TextSearchSortOrder.Alphabetical:
                    sorting = new Collection<SortOrder> {new SortOrder(LanguageField.GetLowercaseTitleField(uiCultureCode), SortingDirection.Asc)};
                   break;
                default:
                    sorting = new Collection<SortOrder> { new SortOrder(SearchIndex.Score, SortingDirection.Desc) };
                    break;
            }
            return sorting;
        }

        #endregion
    }
}
