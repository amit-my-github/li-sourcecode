namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// OAuth token request class
    /// </summary>
    public class OAuthTokenRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the name of the protocol.
        /// </summary>
        /// <value>
        /// The name of the protocol.
        /// </value>
        public string ProtocolName { get; set; }

        /// <summary>
        /// Gets or sets the request URL.
        /// </summary>
        /// <value>
        /// The request URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string RequestUrl { get; set; }

        /// <summary>
        /// Gets or sets the authentication information.
        /// </summary>
        /// <value>
        /// The authentication information.
        /// </value>
        public string AuthenticationInformation { get; set; }

        /// <summary>
        /// Gets or sets the oauth scope.
        /// </summary>
        /// <value>
        /// The oauth scope.
        /// </value>
        public string Scope { get; set; }

        /// <summary>
        /// Gets or sets the name of the company o authentication user.
        /// </summary>
        /// <value>
        /// The name of the company o authentication user.
        /// </value>
        public string CompanyOAuthUserName { get; set; }

        /// <summary>
        /// Gets or sets the company o authentication password.
        /// </summary>
        /// <value>
        /// The company o authentication password.
        /// </value>
        public string CompanyOAuthPassword { get; set; }

        #endregion
    }
}