namespace LI.Model.BusinessModel.Documents
{

    /// <summary>
    /// Document access check request class
    /// </summary>
    public class DocumentAccessCheckRequest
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
        /// Gets or sets a value indicating whether access of URL is there.
        /// </summary>
        /// <value>
        /// <c>true</c> if access of URL; otherwise, <c>false</c>.
        /// </value>
        public bool CheckAccessOfUrl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is anonymous user.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is anonymous user; otherwise, <c>false</c>.
        /// </value>
        public bool IsAnonymousUser { get; set; }

        #endregion

    }
}
