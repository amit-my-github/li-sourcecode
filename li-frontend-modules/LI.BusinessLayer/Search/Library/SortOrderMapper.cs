using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Solr.Field;
using LI.SolrClient.Search;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LI.BusinessLayer.Search.Library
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
        /// <returns>
        /// Returns solr sorting order
        /// </returns>
        public static ICollection<SortOrder> GetMapping(string value)
        {
            Collection<SortOrder> sorting;
            switch (value)
            {
                case LibrarySortOrder.PublicationDateDesc:
                    sorting = new Collection<SortOrder> { new SortOrder(SearchIndex.DatePublication, SortingDirection.Desc), new SortOrder(SearchIndex.Id, SortingDirection.Asc) };
                    break;
                case LibrarySortOrder.PublicationDateAsc:
                    sorting = new Collection<SortOrder> { new SortOrder(SearchIndex.DatePublication, SortingDirection.Asc), new SortOrder(SearchIndex.Id, SortingDirection.Asc) };
                    break;
                case BookshopSortOrder.PublicationDateDesc:
                    sorting = new Collection<SortOrder> { new SortOrder(SearchIndex.DatePublication, SortingDirection.Desc) };
                    break;
                case BookshopSortOrder.PublicationDateAsc:
                    sorting = new Collection<SortOrder> { new SortOrder(SearchIndex.DatePublication, SortingDirection.Asc) };
                    break;
                default:
                    sorting = new Collection<SortOrder> { new SortOrder(SearchIndex.SortNumber, SortingDirection.Asc) };
                    break;
            }
            return sorting;
        }

        #endregion
    }
}
