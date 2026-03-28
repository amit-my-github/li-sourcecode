using LI.BusinessLayer.Document.Data;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the document content provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IDocumentContentProvider : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the document URL.
        /// </summary>
        /// <value>
        /// The document URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        string DocumentUrl { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document content response
        /// </returns>
        DocumentContentResponse GetDocument(DocumentContentRequest request);

        #endregion
    }
}
