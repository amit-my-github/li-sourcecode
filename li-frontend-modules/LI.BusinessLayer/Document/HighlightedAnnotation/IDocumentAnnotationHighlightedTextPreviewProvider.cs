using LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText;

namespace LI.BusinessLayer.Document.HighlightedAnnotation
{
    /// <summary>
    /// Interface for the document annotation highlighted text preview provider.
    /// </summary>
    public interface IDocumentAnnotationHighlightedTextPreviewProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the preview.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Highlighted annotation preview response
        /// </returns>
        DocumentAnnotationHighlightedTextPreviewResponse GetPreview(DocumentAnnotationHighlightedTextPreviewRequest request);

        #endregion
    }
}
