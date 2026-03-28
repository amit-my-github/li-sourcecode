using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Interface for the source list searcher.
    /// </summary>
    public interface ISourceListSearcher : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the navigation breadcrumb.
        /// </summary>
        /// <value>
        /// The navigation breadcrumb.
        /// </value>
        ICollection<SourceBreadcrumb> NavigationBreadcrumb { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Searches the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns solr result</returns>
        SolrResult Search(SourceListRequest request);

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns sources
        /// </returns>
        SolrResult GetSources(SourceRequest request);

        /// <summary>
        /// Gets the reference books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns reference books
        /// </returns>
        SolrResult GetReferenceBooks(SourceRequest request);

        /// <summary>
        /// Gets the library sources.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns library source.
        /// </returns>
        SolrResult GetLibrarySources(LibrarySourceRequest request);

        #endregion
    }
}
