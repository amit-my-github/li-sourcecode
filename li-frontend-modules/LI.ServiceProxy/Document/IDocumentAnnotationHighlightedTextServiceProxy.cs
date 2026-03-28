using LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Interface for the document annotation highlighted text service proxy.
    /// </summary>
    public interface IDocumentAnnotationHighlightedTextServiceProxy : IServiceProxyBase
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

        /// <summary>
        /// Gets the document annotation highlighted texts.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document annotation highlighted text response
        /// </returns>
        DocumentAnnotationHighlightedTextResponse GetDocumentAnnotationHighlightedTexts(DocumentAnnotationHighlightedTextRequest request);

        /// <summary>
        /// Gets the preview.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document annotation highlighted text preview response
        /// </returns>
        DocumentAnnotationHighlightedTextPreviewResponse GetPreview(DocumentAnnotationHighlightedTextPreviewRequest request);

        /// <summary>
        /// Gets the document identifier by source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns the document id.
        /// </returns>
        int? GetSourceIdBySource(string source);

        #endregion
    }
}
