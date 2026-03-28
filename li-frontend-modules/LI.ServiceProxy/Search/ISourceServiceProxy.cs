using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Model.BusinessModel.Source;
using System.Collections.Generic;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Interface for the source service proxy.
    /// </summary>
    public interface ISourceServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the sources by access rights.
        /// </summary>
        /// <param name="sourceAccessRequest">The source access request.</param>
        /// <returns>Returns the sources according to access rights.</returns>
        ICollection<string> GetSourcesByAccessRights(SourceAccessRequest sourceAccessRequest);

        /// <summary>
        /// Performs the search.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Source list 
        /// </returns>
        SourceListResponse PerformSearch(SourceListRequest requestData);

        /// <summary>
        /// Gets the preview.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Source preview 
        /// </returns>
        SourcePreviewResponse GetPreview(SourcePreviewRequest requestData);

        /// <summary>
        /// Gets the url.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Source url 
        /// </returns>
        SourceUrlResponse GetUrl(SourceUrlRequest requestData);

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Sources
        /// </returns>
        SourceResponse GetSources(SourceRequest requestData);

        /// <summary>
        /// Gets the reference books.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns reference books
        /// </returns>
        SourceResponse GetReferenceBooks(SourceRequest requestData);

        /// <summary>
        /// Gets the visited source by user identifier.
        /// </summary>
        /// <param name="visitedSourceRequest">The visited source request.</param>
        /// <returns>Returns the list of source visited</returns>
        ICollection<VisitedSourceResponse> GetVisitedSourceByUser(VisitedSourceRequest visitedSourceRequest);

        /// <summary>
        /// Gets the source option.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return list of Source option</returns>
        SourceOptionResponse GetSourceOption(SourceOptionRequest request);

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
