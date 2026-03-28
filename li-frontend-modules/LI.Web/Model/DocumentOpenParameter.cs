namespace LI.Web.Model
{
    /// <summary>
    /// Document open parameter class
    /// </summary>
    public class DocumentOpenParameter
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether document is highlight.
        /// </summary>
        /// <value>
        ///   <c>true</c> if highlight; otherwise, <c>false</c>.
        /// </value>
        public bool Highlight { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is tree call.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is tree call; otherwise, <c>false</c>.
        /// </value>
        public bool IsTreeCall { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is fragment.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is fragment; otherwise, <c>false</c>.
        /// </value>
        public bool IsFragment { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is boolean wildcard search.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is boolean wildcard search; otherwise, <c>false</c>.
        /// </value>
        public bool IsBooleanWildcardSearch { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is local presentation.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is local presentation; otherwise, <c>false</c>.
        /// </value>
        public bool IsLocalPresentation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is request from PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is request from PHP; otherwise, <c>false</c>.
        /// </value>
        public bool IsRequestFromPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [force back end call].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [force back end call]; otherwise, <c>false</c>.
        /// </value>
        public bool ForceBackEndCall { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [force document open without fallback].
        /// </summary>
        /// <value>
        /// <c>true</c> if [force document open without fallback]; otherwise, <c>false</c>.
        /// </value>
        public bool ForceDocumentOpenWithoutFallback { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether this instance is book.
        /// </summary>
        /// <value>
        /// true indicate source type fall in book category
        /// </value>
        public bool IsBook { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is fallback on.
        /// </summary>
        /// <value>
        /// true indicate fallback is on
        /// </value>
        public bool IsFallbackOn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show jurisprudence viewer.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show jurisprudence viewer; otherwise, <c>false</c>.
        /// </value>        
        public bool ShowJurisprudenceViewer { get; set; }

        /// <summary>
        /// Gets or sets the document title.
        /// </summary>
        /// <value>
        /// The document title.
        /// </value>
        public string DocumentTitle { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is pb local presentation.
        /// </summary>
        /// <value>
        /// True, if it is pb local presentation; otherwise, false.
        /// </value>
        public bool IsPBLocalPresentation { get; set; }

        #endregion
    }
}