using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
    /// <summary>
    /// Document open request class
    /// </summary>
    [DataContract]
    public class DocumentOpenRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the sub site code.
        /// </summary>
        /// <value>
        /// The sub site code.
        /// </value>
        [DataMember]
        public string SubSiteCode { get; set; }

        /// <summary>
        /// Gets or sets the UI culture code.
        /// </summary>
        /// <value>
        /// The UI culture code.
        /// </value>
        [DataMember]
        public string UiCultureCode { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        [DataMember]
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        [DataMember]
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        [DataMember]
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [DataMember]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        [DataMember]
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        [DataMember]
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is requested from tree.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is requested from tree; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool IsRequestedFromTree { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is anonymous user.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is anonymous user; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool IsAnonymousUser { get; set; }

        /// <summary>
        /// Gets or sets the open from.
        /// </summary>
        /// <value>
        /// The open from.
        /// </value>
        [DataMember]
        public string OpenFrom { get; set; }

        /// <summary>
        /// Gets or sets the document data.
        /// </summary>
        /// <value>
        /// The document data.
        /// </value>
        [DataMember]
        public DocumentData DocumentData { get; set; }

        /// <summary>
        /// Gets or sets the index of the document.
        /// </summary>
        /// <value>
        /// The index of the document.
        /// </value>
        [DataMember]
        public int? DocumentIndex { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        [DataMember]
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is from awareness.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is from awareness; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool IsFromAwareness { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        [DataMember]
        public int? AlertId { get; set; }

        /// <summary>
        /// Gets or sets the name of the application.
        /// </summary>
        /// <value>
        /// The name of the application.
        /// </value>
        [DataMember]
        public string ApplicationName { get; set; }

        /// <summary>
        /// Gets or sets the request identifier.
        /// </summary>
        /// <value>
        /// The request identifier.
        /// </value>
        [DataMember]
        public string RequestId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is requested from PDF tron.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is requested from PDF tron; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Tron")]
        [DataMember]
        public bool IsRequestedFromPdfTron { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether force without fallback.
        /// </summary>
        /// <value>
        ///   <c>true</c> if force without fallback; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool ForceWithoutFallback { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether use kluwer navigator.
        /// </summary>
        /// <value>
        ///   <c>true</c> if use kluwer navigator; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool UseKluwerNavigator { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether force fallback.
        /// </summary>
        /// <value>
        ///   <c>true</c> if force fallback; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool ForceFallback { get; set; }

        /// <summary>
        /// Gets or sets the ip address of user.
        /// </summary>
        /// <value>
        /// The ip address of user.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ip")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Ip")]
        [DataMember]
        public string IpAddressOfUser { get; set; }

        /// <summary>
        /// Gets or sets the wolters kluwer tracker.
        /// </summary>
        /// <value>
        /// The wolters kluwer tracker.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
        [DataMember]
        public string WoltersKluwerTracker { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether enable highlighting.
        /// </summary>
        /// <value>
        ///   <c>true</c> if enable highlighting; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool EnableHighlighting { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is fragment.
        /// </summary>
        /// <value>
        ///   <c>true</c> if fragment; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool Fragment { get; set; }

        /// <summary>
        /// Gets or sets the start byte range.
        /// </summary>
        /// <value>
        /// The start byte range.
        /// </value>
        [DataMember]
        public long StartByteRange { get; set; }

        /// <summary>
        /// Gets or sets the end byte range.
        /// </summary>
        /// <value>
        /// The end byte range.
        /// </value>
        [DataMember]
        public long EndByteRange { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is boolean wildcard search.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is boolean wildcard search; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool IsBooleanWildcardSearch { get; set; }

        /// <summary>
        /// Gets or sets the type of the presentation.
        /// </summary>
        /// <value>
        /// The type of the presentation.
        /// </value>
        [DataMember]
        public string PresentationType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether parallel precedent highlighting.
        /// </summary>
        /// <value>
        ///   <c>true</c> if parallel precedent highlighting; otherwise, <c>false</c>.
        /// </value>
        [DataMember]
        public bool ParallelPrecedentHighlighting { get; set; }

        #endregion
    }
}
