using LI.Model.BusinessModel.Documents;

namespace LI.BusinessLayer.Document.Data
{
    /// <summary>
    /// Document content request class
    /// </summary>
    public class DocumentContentRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is requested from tree.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is requested from tree; otherwise, <c>false</c>.
        /// </value>
        public bool IsRequestedFromTree { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is anonymous user.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is anonymous user; otherwise, <c>false</c>.
        /// </value>
        public bool IsAnonymousUser { get; set; }

        /// <summary>
        /// Gets or sets the open from.
        /// </summary>
        /// <value>
        /// The open from.
        /// </value>
        public string OpenFrom { get; set; }

        /// <summary>
        /// Gets or sets the document data.
        /// </summary>
        /// <value>
        /// The document data.
        /// </value>
        public DocumentData DocumentData { get; set; }

        /// <summary>
        /// Gets or sets the index of the document.
        /// </summary>
        /// <value>
        /// The index of the document.
        /// </value>
        public int? DocumentIndex { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is from awareness.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is from awareness; otherwise, <c>false</c>.
        /// </value>
        public bool IsFromAwareness { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int? AlertId { get; set; }

        /// <summary>
        /// Gets or sets the name of the application.
        /// </summary>
        /// <value>
        /// The name of the application.
        /// </value>
        public string ApplicationName { get; set; }

        /// <summary>
        /// Gets or sets the request identifier.
        /// </summary>
        /// <value>
        /// The request identifier.
        /// </value>
        public string RequestId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is requested from PDF tron.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is requested from PDF tron; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Tron")]
        public bool IsRequestedFromPdfTron { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether force without fallback.
        /// </summary>
        /// <value>
        ///   <c>true</c> if force without fallback; otherwise, <c>false</c>.
        /// </value>
        public bool ForceWithoutFallback { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether use kluwer navigator.
        /// </summary>
        /// <value>
        ///   <c>true</c> if use kluwer navigator; otherwise, <c>false</c>.
        /// </value>
        public bool UseKluwerNavigator { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether force fallback.
        /// </summary>
        /// <value>
        ///   <c>true</c> if force fallback; otherwise, <c>false</c>.
        /// </value>
        public bool ForceFallback { get; set; }

        /// <summary>
        /// Gets or sets the ip address of user.
        /// </summary>
        /// <value>
        /// The ip address of user.
        /// </value>
        public string IpAddressOfUser { get; set; }

        /// <summary>
        /// Gets or sets the wolters kluwer tracker.
        /// </summary>
        /// <value>
        /// The wolters kluwer tracker.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
        public string WoltersKluwerTracker { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether enable highlighting.
        /// </summary>
        /// <value>
        ///   <c>true</c> if enable highlighting; otherwise, <c>false</c>.
        /// </value>
        public bool EnableHighlighting { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="DocumentContentRequest"/> is fragment.
        /// </summary>
        /// <value>
        ///   <c>true</c> if fragment; otherwise, <c>false</c>.
        /// </value>
        public bool Fragment { get; set; }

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

        /// <summary>
        /// Gets or sets a value indicating whether this instance is boolean wildcard search.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is boolean wildcard search; otherwise, <c>false</c>.
        /// </value>
        public bool IsBooleanWildcardSearch { get; set; }

        /// <summary>
        /// Gets or sets the type of the presentation.
        /// </summary>
        /// <value>
        /// The type of the presentation.
        /// </value>
        public string PresentationType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether parallel precedent highlighting.
        /// </summary>
        /// <value>
        ///   <c>true</c> if parallel precedent highlighting; otherwise, <c>false</c>.
        /// </value>
        public bool ParallelPrecedentHighlighting { get; set; }

        #endregion
    }
}
