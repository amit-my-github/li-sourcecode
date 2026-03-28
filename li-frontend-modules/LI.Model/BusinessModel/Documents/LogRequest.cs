namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Log request class.
    /// </summary>
    public class LogRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user identifier .
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the open from.
        /// </summary>
        /// <value>
        /// The open from.
        /// </value>
        public string OpenFrom { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the request URL.
        /// </summary>
        /// <value>
        /// The request URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string RequestUrl { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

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
        /// Gets or sets the is from awareness.
        /// </summary>
        /// <value>
        /// The is from awareness.
        /// </value>
        public bool? IsFromAwareness { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int? AlertId { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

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
        /// <c>true</c> if this instance is requested from PDF tron; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Tron")]
        public bool IsRequestedFromPdfTron { get; set; }

        /// <summary>
        /// Gets or sets the type of the presentation.
        /// </summary>
        /// <value>
        /// The type of the presentation.
        /// </value>
        public string PresentationType { get; set; }

        #endregion
    }
}