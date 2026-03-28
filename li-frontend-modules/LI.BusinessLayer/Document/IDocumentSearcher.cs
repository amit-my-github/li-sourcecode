using LI.Model.BusinessModel.Documents;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the i document searcher.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IDocumentSearcher : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the content of the modified.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return modified content</returns>
        ModifiedContentResponse GetModifiedContent(ModifiedContentRequest request);

        /// <summary>
        /// Gets the content of the deleted.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns deleted content</returns>
        DeletedContentResponse GetDeletedContent(DeletedContentRequest request);

        #endregion
    }
}
