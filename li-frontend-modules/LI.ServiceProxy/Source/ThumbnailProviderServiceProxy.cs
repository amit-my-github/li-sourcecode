using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Source;

namespace LI.ServiceProxy.Source
{
    /// <summary>
    /// Thumbnail Provider Service Proxy Class
    /// </summary>
    public class ThumbnailProviderServiceProxy : ServiceProxyBase, IThumbnailProviderServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public ThumbnailProviderServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Source/ThumbnailProvider";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the source thumbnail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns sources thumbnails</returns>
        public DocumentContent GetSourceThumbnail(SourceThumbnailRequest request)
        {
           return MakeRequest<DocumentContent, SourceThumbnailRequest>("GetSourceThumbnail", ServiceRequestType.Post, request);
        }

        #endregion
    }
}
