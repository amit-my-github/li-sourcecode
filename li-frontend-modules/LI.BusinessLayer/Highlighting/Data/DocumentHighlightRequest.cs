using LI.BusinessLayer.Document.Data;
using LI.Model.BusinessModel.Documents;

namespace LI.BusinessLayer.Highlighting.Data
{
    /// <summary>
    /// Document highlight request class
    /// </summary>
    public class DocumentHighlightRequest
    {
        #region Propeties

        /// <summary>
        /// Gets or sets the request.
        /// </summary>
        /// <value>
        /// The request.
        /// </value>
        public DocumentContentRequest Request { get; set; }

        /// <summary>
        /// Gets or sets the document data.
        /// </summary>
        /// <value>
        /// The document data.
        /// </value>
        public DocumentData DocumentData { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether use fallback.
        /// </summary>
        /// <value>
        ///   <c>true</c> if use fallback; otherwise, <c>false</c>.
        /// </value>
        public bool UseFallback { get; set; }

        /// <summary>
        /// Gets or sets the type of the document.
        /// </summary>
        /// <value>
        /// The type of the document.
        /// </value>
        public string DocumentType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is publisher sso recognized.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is publisher sso recognized; otherwise, <c>false</c>.
        /// </value>
        public bool IsPublisherSsoRecognized { get; set; }

        /// <summary>
        /// Gets or sets the size of the document.
        /// </summary>
        /// <value>
        /// The size of the document.
        /// </value>
        public long? DocumentSize { get; set; }

        /// <summary>
        /// Gets or sets the fallback data.
        /// </summary>
        /// <value>
        /// The fallback data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
        public byte[] FallbackData { get; set; }

        /// <summary>
        /// Gets or sets the fallback document character set.
        /// </summary>
        /// <value>
        /// The fallback document character set.
        /// </value>
        public string FallbackDocumentCharSet { get; set; }

        /// <summary>
        /// Gets or sets the type of the fallback document content.
        /// </summary>
        /// <value>
        /// The type of the fallback document content.
        /// </value>
        public string FallbackDocumentContentType { get; set; }

        /// <summary>
        /// Gets or sets the sso protocol.
        /// </summary>
        /// <value>
        /// The sso protocol.
        /// </value>
        public string SsoProtocol { get; set; }

        /// <summary>
        /// Gets or sets the document URL.
        /// </summary>
        /// <value>
        /// The document URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string DocumentUrl { get; set; }

        #endregion
    }
}
