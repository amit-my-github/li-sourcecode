using LI.Model.BusinessModel.Content;
using System.Collections.Generic;

namespace LI.ServiceProxy.Content
{
    /// <summary>
    /// Internal content service proxy class
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    public class InternalContentServiceProxy : ServiceProxyBase, IInternalContentServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="InternalContentServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public InternalContentServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Content/InternalContent/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return save internal content response</returns>
        public string Save(SaveInternalContentRequest request)
        {
            return MakeRequest<string, SaveInternalContentRequest>("Save", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the content of the internal.
        /// </summary>
        /// <param name="internalContentRequest">The internal content request.</param>
        /// <returns>
        /// Return internal content
        /// </returns>
        public InternalContentDetail GetInternalContent(InternalContentRequest internalContentRequest)
        {
            return MakeRequest<InternalContentDetail, InternalContentRequest>("GetInternalContent", ServiceRequestType.Post, internalContentRequest);
        }

        /// <summary>
        /// Gets the content of the internal.
        /// </summary>
        /// <param name="deleteInternalContentRequest">The delete internal content request.</param>
        /// <returns>
        /// Return internal content document identifier collection
        /// </returns>
        public int GetInternalContentDocumentCount(DeleteInternalContentRequest deleteInternalContentRequest)
        {
            return MakeRequest<int, DeleteInternalContentRequest>("GetInternalContentDocumentCount", ServiceRequestType.Post, deleteInternalContentRequest);
        }

        /// <summary>
        /// Deletes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return status of delete operation</returns>
        public ICollection<string> Delete(DeleteInternalContentRequest request)
        {
            return MakeRequest<ICollection<string>, DeleteInternalContentRequest>("Delete", ServiceRequestType.Post, request);
        }
        
        /// <summary>
        /// Removes the internal content attachment.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return status of removal operation</returns>
        public bool RemoveInternalContentAttachment(DeleteInternalContentRequest request)
        {
            return MakeRequest<bool, DeleteInternalContentRequest>("RemoveInternalContentAttachment", ServiceRequestType.Post, request);
        }

        #endregion

    }
}
