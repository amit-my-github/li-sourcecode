using LI.WebApi.Models.Version2.Content;

namespace LI.WebApi.Implementation.Content
{

    /// <summary>
    /// Interface for the i document search service.
    /// </summary>
    public interface IDocumentSearchService : IImplementationBase
    {
        #region Methods
        /// <summary>
        /// Gets the content of the modified.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Get modified content</returns>
        ModifiedContentResponse GetModifiedContent(ModifiedContentRequest request);

        /// <summary>
        /// Gets the content of the deleted.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Get deleted content
        /// </returns>
        DeletedContentResponse GetDeletedContent(DeletedContentRequest request);

        #endregion
    }
}