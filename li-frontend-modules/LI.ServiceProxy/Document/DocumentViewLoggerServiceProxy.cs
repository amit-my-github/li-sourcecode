
using LI.Model.BusinessModel.Documents;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Document view logger service proxy class
    /// </summary>
    public class DocumentViewLoggerServiceProxy : ServiceProxyBase, IDocumentViewLoggerServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentInformationServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public DocumentViewLoggerServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Document/DocumentViewLogger";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Documents the view log usage.
        /// </summary>
        /// <param name="request">The request.</param>
        public void DocumentViewLogUsage(DocumentViewLoggerRequest request)
        {
            MakeRequest<object, DocumentViewLoggerRequest>("DocumentViewLogUsage", ServiceRequestType.Post, request);
        }

        #endregion
    }
}
