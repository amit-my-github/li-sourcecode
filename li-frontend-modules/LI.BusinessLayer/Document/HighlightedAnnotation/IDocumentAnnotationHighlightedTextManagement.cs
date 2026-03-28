using LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText;

namespace LI.BusinessLayer.Document.HighlightedAnnotation
{
    /// <summary>
    /// Interface for the document annotation highlighted text management.
    /// </summary>
    public interface IDocumentAnnotationHighlightedTextManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true if saved; false otherwise.
        /// </returns>
        bool Save(DocumentAnnotationHighlightedTextRequest request);

        /// <summary>
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="annotationId">The annotation identifier.</param>
        void Delete(int userId, int sourceId, string annotationId);

        #endregion
    }
}
