using LI.BusinessLayer.Document.Data;
using LI.BusinessLayer.Highlighting.Data;

namespace LI.BusinessLayer.Highlighting
{
    /// <summary>
    /// Interface for the document highlighter.
    /// </summary>
    public interface IDocumentHighlighter : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Highlights the specified request.
        /// </summary>
        /// <param name="highlightRequest">The highlight request.</param>
        /// <param name="documentContentResponse">The document content response.</param>
        /// <returns>
        /// Return response
        /// </returns>
        DocumentHighlightResponse Highlight(DocumentHighlightRequest highlightRequest, DocumentContentResponse documentContentResponse);

        #endregion
    }
}
