using LI.Model.BusinessModel.Content;
using System.Collections.Generic;

namespace LI.ServiceProxy.Content
{
    /// <summary>
    /// Internal content service proxy interface
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    public interface IInternalContentServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return save internal content response</returns>
        string Save(SaveInternalContentRequest request);

        /// <summary>
        /// Gets the content of the internal.
        /// </summary>
        /// <param name="internalContentRequest">The request.</param>
        /// <returns>
        /// Return internal content
        /// </returns>
        InternalContentDetail GetInternalContent(InternalContentRequest internalContentRequest);

        /// <summary>
        /// Gets the content of the internal.
        /// </summary>
        /// <param name="deleteInternalContentRequest">The delete internal content request.</param>
        /// <returns>
        /// Return internal content document identifier collection
        /// </returns>
        int GetInternalContentDocumentCount(DeleteInternalContentRequest deleteInternalContentRequest);
        
        /// <summary>
        /// Deletes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return status of delete operation</returns>
        ICollection<string> Delete(DeleteInternalContentRequest request);

        /// <summary>
        /// Removes the internal content attachment.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return status of removal operation</returns>
        bool RemoveInternalContentAttachment(DeleteInternalContentRequest request);

        #endregion
    }
}