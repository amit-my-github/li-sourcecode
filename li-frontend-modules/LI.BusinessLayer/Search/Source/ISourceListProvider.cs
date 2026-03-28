using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SourceSearch;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Interface for the source list provider.
    /// </summary>
    public interface ISourceListProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Searches the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns source list</returns>
        SourceListResponse Search(SourceListRequest request);

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns sources 
        /// </returns>
        SourceResponse GetSources(SourceRequest request);

        /// <summary>
        /// Gets the reference books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns reference books
        /// </returns>
        SourceResponse GetReferenceBooks(SourceRequest request);

        /// <summary>
        /// Gets the library sources.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns library source response.
        /// </returns>
        LibrarySourceResponse GetLibrarySources(LibrarySourceRequest request);

        /// <summary>
        /// Sources the and catalog alert replay.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns source and catalog replay response</returns>
        SourceAndCatalogAlertReplayResponse SourceAndCatalogAlertReplay(SourceAndCatalogAlertReplayRequest request);

        #endregion
    }
}