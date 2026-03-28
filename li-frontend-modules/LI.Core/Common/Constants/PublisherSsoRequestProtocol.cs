namespace LI.Core.Common.Constants
{
    /// <summary>
    /// Publisher sso request protocol class
    /// </summary>
    public static class PublisherSsoRequestProtocol
    {
        #region Constants

        /// <summary>
        /// The HTTP get
        /// </summary>
        public const string HttpGet = "http get";

        /// <summary>
        /// The HTTP post
        /// </summary>
        public const string HttpPost = "http post";

        /// <summary>
        /// The SOAP
        /// </summary>
        public const string Soap = "SOAP";

        /// <summary>
        /// The saml
        /// </summary>
        public const string Saml = "SAML 2.0";

        /// <summary>
        /// The o authentication password grant for SDU
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        public const string OAuthPasswordGrantSdu = "OAUTH_PASSWORD_GRANT_SDU";

        /// <summary>
        /// The JWT (for BJU) protocol
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        public const string JwtBju = "JWT BJU";

        /// <summary>
        /// The aes
        /// </summary>
        public const string Aes = "Aes256Cbc";

        /// <summary>
        /// The o authentication client credential
        /// </summary>
        public const string OAuthClientCredential = "OAUTH_CLIENT_CREDENTIAL";

        /// <summary>
        /// The o authentication password grant for BJU
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        public const string OAuthPasswordGrantBju = "OAUTH_PASSWORD_GRANT_BJU";

        #endregion
    }
}
