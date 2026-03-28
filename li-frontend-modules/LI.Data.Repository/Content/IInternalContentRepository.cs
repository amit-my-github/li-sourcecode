using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Internal content repository interface
    /// </summary>
    public interface IInternalContentRepository
    {
        #region Methods

        /// <summary>
        /// Gets the specified internal content identifier.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Return internal content
        /// </returns>
        InternalContent GetInternalContent(long? internalContentId, int companyId, string documentId);

        /// <summary>
        /// Determines whether the specified internal content identifier is exist.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified internal content identifier is exist; otherwise, <c>false</c>.
        /// </returns>
        bool IsExist(long internalContentId, int companyId);

        /// <summary>
        /// Gets the internal content document identifier.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns internal content document identifier
        /// </returns>
        string GetInternalContentDocumentId(long internalContentId, int companyId);

        /// <summary>
        /// Gets the internal contents.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return internal contents</returns>
        ICollection<InternalContent> GetInternalContents(ICollection<string> documentIds, int companyId);

        /// <summary>
        /// Gets the internal content document associated entity identifier.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns internal content document associated entity identifier
        /// </returns>
        IDictionary<string, long> GetInternalContentIds(ICollection<string> documentIds, int companyId);

        /// <summary>
        /// Gets the internal content document count.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return internal content document count
        /// </returns>
        int GetInternalContentDocumentCount(ICollection<string> documentIds, int companyId);

        /// <summary>
        /// Adds the specified internal content.
        /// </summary>
        /// <param name="internalContent">Content of the internal.</param>
        long Add(InternalContent internalContent);

        /// <summary>
        /// Updates the specified internal content.
        /// </summary>
        /// <param name="internalContent">Content of the internal.</param>
        /// <returns>Return status of update</returns>
        bool Update(InternalContent internalContent);

        /// <summary>
        /// Updates the internal content upload information.
        /// </summary>
        /// <param name="internalContent">Content of the internal.</param>
        void UpdateInternalContentUploadInformation(InternalContent internalContent);

        /// <summary>
        /// Updates the internal content document identifier.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        void UpdateInternalContentDocumentIdentifier(long internalContentId, int companyId, string documentId);

        /// <summary>
        /// Updates the document id.
        /// </summary>
        /// <param name="oldDocumentId">The old document identifier.</param>
        /// <param name="newDocumentId">The new document identifier.</param>
        void UpdateDocumentId(string oldDocumentId, string newDocumentId);

        /// <summary>
        /// Deletes the specified internal content identifier.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return status of delete operation</returns>
        bool Delete(long internalContentId, int companyId);

        /// <summary>
        /// Deletes the by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyIds(ICollection<int> companyIds);

        #endregion
    }
}