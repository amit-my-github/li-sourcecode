using System.Collections.Generic;

namespace LI.BusinessLayer.Document.Data
{
    /// <summary>
    /// Document content response class
    /// </summary>
    public class DocumentContentResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentContentResponse"/> class.
        /// </summary>
        public DocumentContentResponse()
        {
            HighlightTerms = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the custom error message.
        /// </summary>
        /// <value>
        /// The custom error message.
        /// </value>
        public string CustomErrorMessage { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the redirect URL.
        /// </summary>
        /// <value>
        /// The redirect URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string RedirectUrl { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the type of the source.
        /// </summary>
        /// <value>
        /// The type of the source.
        /// </value>
        public string SourceType { get; set; }

        /// <summary>
        /// Gets or sets the title text.
        /// </summary>
        /// <value>
        /// The title text.
        /// </value>
        public string TitleText { get; set; }

        /// <summary>
        /// Gets or sets the document data.
        /// </summary>
        /// <value>
        /// The document data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
        public byte[] DocumentData { get; set; }

        /// <summary>
        /// Gets or sets the document encoding.
        /// </summary>
        /// <value>
        /// The document encoding.
        /// </value>
        public string DocumentEncoding { get; set; }

        /// <summary>
        /// Gets or sets the type of the document.
        /// </summary>
        /// <value>
        /// The type of the document.
        /// </value>
        public string DocumentType { get; set; }

        /// <summary>
        /// Gets the highlight terms.
        /// </summary>
        /// <value>
        /// The highlight terms.
        /// </value>
        public ICollection<string> HighlightTerms { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is fallback document.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is fallback document; otherwise, <c>false</c>.
        /// </value>
        public bool IsFallbackDocument { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is highlighted.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is highlighted; otherwise, <c>false</c>.
        /// </value>
        public bool IsHighlighted { get; set; }

        /// <summary>
        /// Gets or sets the length of the file.
        /// </summary>
        /// <value>
        /// The length of the file.
        /// </value>
        public long FileLength { get; set; }

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        public int PageNumber { get; set; }

        #endregion
    }
}
