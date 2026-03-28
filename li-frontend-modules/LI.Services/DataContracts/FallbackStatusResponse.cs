using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
    /// <summary>
    /// Fallback status response class
    /// </summary>
    [DataContract]
    public class FallbackStatusResponse
    {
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
        /// Gets or sets the document data.
        /// </summary>
        /// <value>
        /// The document data.
        /// </value>
        [DataMember]
        public DocumentData DocumentData { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        [DataMember]
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is book.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is book; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool IsBook { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow local presentation.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow local presentation; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool AllowLocalPresentation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether fallback is on.
        /// </summary>
        /// <value>
        ///   <c>true</c> if fallback is on; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool IsFallbackOn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show law browser.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show law browser; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool ShowLawBrowser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show jurisprudence viewer.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show jurisprudence viewer; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool ShowJurisprudenceViewer { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether wetten document open preference.
        /// </summary>
        /// <value>
        ///   <c>true</c> if wetten document open preference; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [DataMember]
        public string WettenDocumentOpenPreference { get; set; }

        #endregion
    }
}
