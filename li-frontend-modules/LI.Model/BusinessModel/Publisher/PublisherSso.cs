using System.Collections.Generic;

namespace LI.Model.BusinessModel.Publisher
{
    /// <summary>
    /// Publisher sso class
    /// </summary>
    public class PublisherSso
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long? Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="PublisherSso"/> is enabled.
        /// </summary>
        /// <value>
        ///   <c>true</c> if enabled; otherwise, <c>false</c>.
        /// </value>
        public bool Enabled { get; set; }

        /// <summary>
        /// Gets or sets the session request URL.
        /// </summary>
        /// <value>
        /// The session request URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string SessionRequestUrl { get; set; }

        /// <summary>
        /// Gets or sets the protocol.
        /// </summary>
        /// <value>
        /// The protocol.
        /// </value>
        public string Protocol { get; set; }

        /// <summary>
        /// Gets or sets the session request identifier.
        /// </summary>
        /// <value>
        /// The session request identifier.
        /// </value>
        public string SessionRequestId { get; set; }

        /// <summary>
        /// Gets or sets the name of the SOAP function.
        /// </summary>
        /// <value>
        /// The name of the SOAP function.
        /// </value>
        public string SoapFunctionName { get; set; }

        /// <summary>
        /// Gets or sets the SOAP function parameters.
        /// </summary>
        /// <value>
        /// The SOAP function parameters.
        /// </value>
        public string SoapFunctionParameters { get; set; }

        /// <summary>
        /// Gets or sets the SOAP proxy class file path.
        /// </summary>
        /// <value>
        /// The SOAP proxy class file path.
        /// </value>
        public string SoapProxyClassFilePath { get; set; }

        /// <summary>
        /// Gets or sets the type of the SOAP proxy class.
        /// </summary>
        /// <value>
        /// The type of the SOAP proxy class.
        /// </value>
        public string SoapProxyClassType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use mtom].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use mtom]; otherwise, <c>false</c>.
        /// </value>
        public bool UseMtom { get; set; }

        /// <summary>
        /// Gets or sets the SOAP function value.
        /// </summary>
        /// <value>
        /// The SOAP function value.
        /// </value>
        public string SoapFunctionValue { get; set; }

        /// <summary>
        /// Gets or sets the URL parameters.
        /// </summary>
        /// <value>
        /// The URL parameters.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string UrlParameters { get; set; }

        /// <summary>
        /// Gets or sets the agent configuration file path.
        /// </summary>
        /// <value>
        /// The agent configuration file path.
        /// </value>
        public string AgentConfigFilePath { get; set; }

        /// <summary>
        /// Gets or sets the extra URL parameter.
        /// </summary>
        /// <value>
        /// The extra URL parameter.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string ExtraUrlParameter { get; set; }

        /// <summary>
        /// Gets or sets the sso saml detail.
        /// </summary>
        /// <value>
        /// The sso saml detail.
        /// </value>
        public List<SsoSamlData> SsoSamlDetail { get; set; }

        /// <summary>
        /// Gets or sets the URL prefixes.
        /// </summary>
        /// <value>
        /// The URL prefixes.
        /// </value>
        public List<PublisherSsoUrlPrefix> UrlPrefixes { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is saml updated.
        /// </summary>
        /// <value>
        /// Returns true if saml data is added updated or deleted otherwise false.
        /// </value>
        public bool IsSamlUpdated { get; set; }

        /// <summary>
        /// Gets or sets the authentication scope.
        /// </summary>
        /// <value>
        /// The authentication scope.
        /// </value>
        public string OAuthScope { get; set; }

        /// <summary>
        /// Gets or sets the name of the authentication user.
        /// </summary>
        /// <value>
        /// The name of the authentication user.
        /// </value>
        public string OAuthUserName { get; set; }

        /// <summary>
        /// Gets or sets the authentication password.
        /// </summary>
        /// <value>
        /// The authentication password.
        /// </value>
        public string OAuthPassword { get; set; }

        /// <summary>
        /// Gets or sets the JWT secret.
        /// </summary>
        /// <value>
        /// The JWT secret.
        /// </value>
        public string JwtSecret { get; set; }

        /// <summary>
        /// Gets or sets the JWT issuer.
        /// </summary>
        /// <value>
        /// The JWT issuer.
        /// </value>
        public string JwtIssuer { get; set; }

        #endregion
    }
}