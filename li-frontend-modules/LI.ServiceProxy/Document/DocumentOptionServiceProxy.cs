using LI.Model.BusinessModel.Documents;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Document option proxy class
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    /// <seealso cref="IDocumentOptionServiceProxy" />
    public class DocumentOptionServiceProxy : ServiceProxyBase, IDocumentOptionServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOptionServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public DocumentOptionServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Document/DocumentOption";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the document link option.
        /// </summary>
        /// <param name="documentOptionRequest">The document option request.</param>
        /// <returns>
        /// Returns the document links in response.
        /// </returns>
        public DocumentOptionResponse GetDocumentOption(DocumentOptionRequest documentOptionRequest)
        {
            return MakeRequest<DocumentOptionResponse, DocumentOptionRequest>("GetDocumentOption", ServiceRequestType.Post, documentOptionRequest);
        } 

        #endregion
    }
}
