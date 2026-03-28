using LI.Model.BusinessModel.Documents;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Document preview service proxy class
    /// </summary> 
    public class DocumentPreviewServiceProxy : ServiceProxyBase, IDocumentPreviewServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentPreviewServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public DocumentPreviewServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Document/DocumentPreview";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the preview.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Preview response
        /// </returns>
        public PreviewResponse GetPreview(PreviewRequest request)
        {
            return MakeRequest<PreviewResponse, PreviewRequest>("GetPreview", ServiceRequestType.Post, request);
        }

        #endregion
    }
}
