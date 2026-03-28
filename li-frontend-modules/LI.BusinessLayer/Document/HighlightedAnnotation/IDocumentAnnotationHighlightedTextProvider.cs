using LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText;
using System.Collections.Generic;

namespace LI.BusinessLayer.Document.HighlightedAnnotation
{
    /// <summary>
    /// Interface for the document annotation highlighted text provider.
    /// </summary>
    public interface IDocumentAnnotationHighlightedTextProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the source ids by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of source ids.
        /// </returns>
        ICollection<int> GetSourceIdsByUserId(int userId);

        /// <summary>
        /// Gets the document annotation highlighted texts.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document annotation highlighted text response
        /// </returns>
        DocumentAnnotationHighlightedTextResponse GetDocumentAnnotationHighlightedTexts(DocumentAnnotationHighlightedTextRequest request);

        /// <summary>
        /// Gets the source identifier by source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns the source id.
        /// </returns>
        int? GetSourceIdBySource(string source);

        #endregion
    }
}
