using LI.BusinessLayer.Search.Library.Data;
using LI.Model.BusinessModel.Library;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search.Facet;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Library
{
    /// <summary>
    /// Interface for library book title searcher
    /// </summary>
    public interface ILibraryBookTitleSearcher : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the library book title ids.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        ICollection<int?> GetLibraryBookTitleIds(LibraryBookTitleSearchRequest request);

        /// <summary>
        /// Gets the library book titles.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="publisher"></param>
        /// <returns>Returns library books details</returns>
        ICollection<LibraryBook> GetLibraryBookTitles(LibraryBookTitleSearchRequest request, string publisher);

        /// <summary>
        /// Gets the library books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="queryFilters">The query filters.</param>
        /// <param name="facets">The facets.</param>
        /// <param name="isExport">if set to <c>true</c> [is export].</param>
        /// <returns>
        /// Returns the library books.
        /// </returns>
        SolrResult GetLibraryBooks(LibraryBookTitleSearchRequest request, string publisher, ICollection<ISolrQuery> queryFilters, ICollection<ISolrFacet> facets, bool isExport);

        #endregion
    }
}