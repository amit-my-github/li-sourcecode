using LI.Model.BusinessModel.Content;
using LI.WebApi.Models.Version2.Content;

namespace LI.WebApi.Implementation.Content
{
    /// <summary>
    /// Interface for the content service.
    /// </summary>
    /// <seealso cref="IImplementationBase" />
    public interface IContentService : IImplementationBase
    {
        #region Methods

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>Returns document content.</returns>
        DocumentContent GetContent(string documentId);

        /// <summary>
        /// Gets the metadata.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns Document metadata
        /// </returns>
        DocumentMetadata GetMetadata(string documentId);

        /// <summary>
        /// Determines whether is allow to use content API.
        /// </summary>
        /// <returns>
        /// True if is allow to use content API; otherwise, False.
        /// </returns>
        bool IsAllowToUseContentApi();

        /// <summary>
        /// Logs the document content request.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="hasAccess">if set to <c>true</c> if user has access.</param>
        void LogDocumentContentRequest(string documentId, bool hasAccess);

        #endregion
    }
}
