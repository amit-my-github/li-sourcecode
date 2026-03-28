using LI.Model.BusinessModel.Content;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for local content provider.
    /// </summary>
    public interface ILocalContentProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="contentRequest">The content request.</param>
        /// <returns>Returns document content</returns>
        DocumentContent GetContent(ContentRequest contentRequest);

        /// <summary>
        /// Gets the thumbnail image.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns Document content
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        DocumentContent GetThumbnailImage(string documentId, string isbn);

        /// <summary>
        /// Gets the document content by isbn.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>Returns Document content</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        DocumentContent GetDocumentContentByIsbn(string isbn);
        
        /// <summary>
        /// Gets the document content by document identifier.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns></returns>
        DocumentContent GetDocumentContentByDocumentId(string documentId);

        #endregion
    }
}
