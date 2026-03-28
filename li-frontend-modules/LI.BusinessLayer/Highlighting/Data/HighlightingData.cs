namespace LI.BusinessLayer.Highlighting.Data
{
    /// <summary>
    /// Highlighting data class
    /// </summary>
    public class HighlightingData
    {
        #region Propeties

        /// <summary>
        /// Gets or sets the source document URL.
        /// </summary>
        /// <value>
        /// The source document URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string SourceDocumentUrl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is wolters kluwer document.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is wolters kluwer document; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
        public bool IsWoltersKluwerDocument { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is publisher sso.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is publisher sso; otherwise, <c>false</c>.
        /// </value>
        public bool IsPublisherSso { get; set; }

        /// <summary>
        /// Gets or sets the type of the sso.
        /// </summary>
        /// <value>
        /// The type of the sso.
        /// </value>
        public string SsoType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Fallback is used for this document or not.
        /// </summary>
        /// <value>
        ///   <c>true</c> if Fallback is used; otherwise, <c>false</c>.
        /// </value>
        public bool UseFallback { get; set; }

        #endregion
    }
}
