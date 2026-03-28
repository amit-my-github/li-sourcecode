using LI.Model.BusinessModel.Documents;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Document searcher service proxy class
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    /// <seealso cref="IDocumentSearcherServiceProxy" />
    public class DocumentSearcherServiceProxy : ServiceProxyBase, IDocumentSearcherServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentSearcherServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public DocumentSearcherServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Document/DocumentSearcher";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Gets the content of the modified.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return modified content response
        /// </returns>
        public ModifiedContentResponse GetModifiedContent(ModifiedContentRequest request)
        {
            return MakeRequest<ModifiedContentResponse, ModifiedContentRequest>("GetModifiedContent", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the content of the deleted.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return deleted content response
        /// </returns>
        public DeletedContentResponse GetDeletedContent(DeletedContentRequest request)
        {
            return MakeRequest<DeletedContentResponse, DeletedContentRequest>("GetDeletedContent", ServiceRequestType.Post, request);
        }

        #endregion

    }
}
