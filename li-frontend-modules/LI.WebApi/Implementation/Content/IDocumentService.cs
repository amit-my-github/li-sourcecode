using LI.Model.BusinessModel.Content;

namespace LI.WebApi.Implementation.Content
{
    /// <summary>
    /// Interface for document service.
    /// </summary>
    public interface IDocumentService : IImplementationBase
    {
        #region Methods

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>Returns document content.</returns>
        DocumentContent GetContent(string documentId);

        /// <summary>
        /// Determines whether is allow to use document API.
        /// </summary>
        /// <returns>
        /// True if is allow to use document API; otherwise, False.
        /// </returns>
        bool IsAllowToUseDocumentApi();

        #endregion
    }
}