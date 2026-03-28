namespace LI.BusinessLayer.Document.Data
{
    /// <summary>
    /// Library book cache request class
    /// </summary>
    public class LibraryBookCacheRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the document URL.
        /// </summary>
        /// <value>
        /// The document URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string DocumentUrl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="DocumentContentRequest"/> is fragment.
        /// </summary>
        /// <value>
        ///   <c>true</c> if fragment; otherwise, <c>false</c>.
        /// </value>
        public bool Fragment { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is requested from PDF tron.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is requested from PDF tron; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Tron")]
        public bool IsRequestedFromPdfTron { get; set; }

        /// <summary>
        /// Gets or sets the start byte range.
        /// </summary>
        /// <value>
        /// The start byte range.
        /// </value>
        public long StartByteRange { get; set; }

        /// <summary>
        /// Gets or sets the end byte range.
        /// </summary>
        /// <value>
        /// The end byte range.
        /// </value>
        public long EndByteRange { get; set; }

        #endregion  
    }
}
