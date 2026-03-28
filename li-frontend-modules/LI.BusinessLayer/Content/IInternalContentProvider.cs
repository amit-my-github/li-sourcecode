using LI.Model.BusinessModel.Content;
using System.Collections.Generic;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Internal content provider interface
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IInternalContentProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the content of the internal.
        /// </summary>
        /// <param name="internalContentRequest">The internal content request.</param>
        /// <returns>
        /// Return internal content details
        /// </returns>
        InternalContentDetail GetInternalContent(InternalContentRequest internalContentRequest);

        /// <summary>
        /// Gets the internal content document count.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return internal content document count
        /// </returns>
        int GetInternalContentDocumentCount(ICollection<string> documentIds, int companyId);

        #endregion
    }
}