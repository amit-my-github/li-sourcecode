using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Model.BusinessModel.Source;
using System.Collections.Generic;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Source service proxy class
    /// </summary>
    public class SourceServiceProxy : ServiceProxyBase, ISourceServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public SourceServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Search/Source/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the sources by access rights.
        /// </summary>
        /// <param name="sourceAccessRequest">The source access request.</param>
        /// <returns>Returns the sources according to access rights.</returns>
        public ICollection<string> GetSourcesByAccessRights(SourceAccessRequest sourceAccessRequest)
        {
            return MakeRequest<ICollection<string>, SourceAccessRequest>("GetSourcesByAccessRights", ServiceRequestType.Post, sourceAccessRequest);
        }

        /// <summary>
        /// Performs the search.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Sources
        /// </returns>
        public SourceListResponse PerformSearch(SourceListRequest requestData)
        {
            return MakeRequest<SourceListResponse, SourceListRequest>("PerformSearch", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the preview.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Source preview 
        /// </returns>
        public SourcePreviewResponse GetPreview(SourcePreviewRequest requestData)
        {
            return MakeRequest<SourcePreviewResponse, SourcePreviewRequest>("GetPreview", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the url.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Source url 
        /// </returns>
        public SourceUrlResponse GetUrl(SourceUrlRequest requestData)
        {
            return MakeRequest<SourceUrlResponse, SourceUrlRequest>("GetUrl", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Sources
        /// </returns>
        public SourceResponse GetSources(SourceRequest requestData)
        {
            return MakeRequest<SourceResponse, SourceRequest>("GetSources", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the reference books.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns reference books
        /// </returns>
        public SourceResponse GetReferenceBooks(SourceRequest requestData)
        {
            return MakeRequest<SourceResponse, SourceRequest>("GetReferenceBooks", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the visited source by user identifier.
        /// </summary>
        /// <param name="visitedSourceRequest">The visited source request.</param>
        /// <returns>
        /// Returns the list of source visited
        /// </returns>
        public ICollection<VisitedSourceResponse> GetVisitedSourceByUser(VisitedSourceRequest visitedSourceRequest)
        {
            return MakeRequest<ICollection<VisitedSourceResponse>, VisitedSourceRequest>("GetVisitedSourceByUser", ServiceRequestType.Post, visitedSourceRequest);
        }

        /// <summary>
        /// Gets the source option.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return list of Source option</returns>
        public SourceOptionResponse GetSourceOption(SourceOptionRequest request)
        {
            return MakeRequest<SourceOptionResponse, SourceOptionRequest>("GetSourceOption", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the library sources.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns library source response.
        /// </returns>
        public LibrarySourceResponse GetLibrarySources(LibrarySourceRequest request)
        {
            return MakeRequest<LibrarySourceResponse, LibrarySourceRequest>("GetLibrarySources", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Sources the and catalog alert replay.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns source and catalog replay response</returns>
        public SourceAndCatalogAlertReplayResponse SourceAndCatalogAlertReplay(SourceAndCatalogAlertReplayRequest request)
        {
            return MakeRequest<SourceAndCatalogAlertReplayResponse, SourceAndCatalogAlertReplayRequest>("SourceAndCatalogAlertReplay", ServiceRequestType.Post, request);
        }

        #endregion
    }
}
