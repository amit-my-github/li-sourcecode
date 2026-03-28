using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
    /// <summary>
    /// Document open response class
    /// </summary>
    [DataContract]
    public class DocumentOpenResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOpenResponse"/> class.
        /// </summary>
        public DocumentOpenResponse()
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
        [DataMember]
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the custom error message.
        /// </summary>
        /// <value>
        /// The custom error message.
        /// </value>
        [DataMember]
        public string CustomErrorMessage { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        [DataMember]
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the redirect URL.
        /// </summary>
        /// <value>
        /// The redirect URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [DataMember]
        public string RedirectUrl { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        [DataMember]
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the type of the source.
        /// </summary>
        /// <value>
        /// The type of the source.
        /// </value>
        [DataMember]
        public string SourceType { get; set; }

        /// <summary>
        /// Gets or sets the title text.
        /// </summary>
        /// <value>
        /// The title text.
        /// </value>
        [DataMember]
        public string TitleText { get; set; }

        /// <summary>
        /// Gets or sets the document data.
        /// </summary>
        /// <value>
        /// The document data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
        [DataMember]
        public byte[] DocumentData { get; set; }

        /// <summary>
        /// Gets or sets the document encoding.
        /// </summary>
        /// <value>
        /// The document encoding.
        /// </value>
        [DataMember]
        public string DocumentEncoding { get; set; }

        /// <summary>
        /// Gets or sets the type of the document.
        /// </summary>
        /// <value>
        /// The type of the document.
        /// </value>
        [DataMember]
        public string DocumentType { get; set; }

        /// <summary>
        /// Gets the highlight terms.
        /// </summary>
        /// <value>
        /// The highlight terms.
        /// </value>
        [DataMember]
        public ICollection<string> HighlightTerms { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is fallback document.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is fallback document; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool IsFallbackDocument { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is highlighted.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is highlighted; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool IsHighlighted { get; set; }

        /// <summary>
        /// Gets or sets the length of the file.
        /// </summary>
        /// <value>
        /// The length of the file.
        /// </value>
        [DataMember]
        public long FileLength { get; set; }

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        [DataMember]
        public int PageNumber { get; set; }

        #endregion
    }
}
