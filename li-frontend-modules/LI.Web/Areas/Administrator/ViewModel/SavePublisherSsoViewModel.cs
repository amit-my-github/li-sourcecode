using LI.Core.Database.Tables;
using LI.Model.BusinessModel.Publisher;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Save publisher sso view model class
    /// </summary>
    public class SavePublisherSsoViewModel
    {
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
        [Mandatory]
        [MaximumLength(SsoDetails.Name)]
        [InputValidation]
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
        [MaximumLength(SsoDetails.SessionRequestUrl)]
        [InputValidation]
        public string SessionRequestUrl { get; set; }

        /// <summary>
        /// Gets or sets the protocol.
        /// </summary>
        /// <value>
        /// The protocol.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminPublisherSsoProtocolOrMethod))]
        [MaximumLength(SsoDetails.Protocol)]
        public string Protocol { get; set; }

        /// <summary>
        /// Gets or sets the session request identifier.
        /// </summary>
        /// <value>
        /// The session request identifier.
        /// </value>
        [MaximumLength(SsoDetails.SessionRequestId)]
        [InputValidation]
        public string SessionRequestId { get; set; }

        /// <summary>
        /// Gets or sets the name of the SOAP function.
        /// </summary>
        /// <value>
        /// The name of the SOAP function.
        /// </value>

        [MaximumLength(SsoDetails.SoapFunctionName)]
        [InputValidation]
        public string SoapFunctionName { get; set; }

        /// <summary>
        /// Gets or sets the SOAP function parameters.
        /// </summary>
        /// <value>
        /// The SOAP function parameters.
        /// </value>

        [MaximumLength(SsoDetails.SoapFunctionParameters)]
        [InputValidation]
        public string SoapFunctionParameters { get; set; }

        /// <summary>
        /// Gets or sets the SOAP proxy class file path.
        /// </summary>
        /// <value>
        /// The SOAP proxy class file path.
        /// </value>
        [MaximumLength(SsoDetails.SoapProxyClassFilePath)]
        [InputValidation]
        public string SoapProxyClassFilePath { get; set; }

        /// <summary>
        /// Gets or sets the type of the SOAP proxy class.
        /// </summary>
        /// <value>
        /// The type of the SOAP proxy class.
        /// </value>
        [MaximumLength(SsoDetails.SoapProxyClassType)]
        [InputValidation]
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
        [MaximumLength(SsoDetails.SoapFunctionValue)]
        [InputValidation]
        public string SoapFunctionValue { get; set; }

        /// <summary>
        /// Gets or sets the URL parameters.
        /// </summary>
        /// <value>
        /// The URL parameters.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [MaximumLength(SsoDetails.UrlParameters)]
        [InputValidation]
        public string UrlParameters { get; set; }

        /// <summary>
        /// Gets or sets the agent configuration file path.
        /// </summary>
        /// <value>
        /// The agent configuration file path.
        /// </value>
        [MaximumLength(SsoDetails.AgentConfigFilePath)]
        [InputValidation]
        public string AgentConfigFilePath { get; set; }
        
        /// <summary>
        /// Gets or sets the extra URL parameter.
        /// </summary>
        /// <value>
        /// The extra URL parameter.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [MaximumLength(SsoDetails.ExtraUrlParameter)]
        [InputValidation]
        public string ExtraUrlParameter { get; set; }

        /// <summary>
        /// Gets or sets the sso saml detail.
        /// </summary>
        /// <value>
        /// The sso saml detail.
        /// </value>
        public List<LI.Model.BusinessModel.Publisher.SsoSamlData> SsoSamlDetail { get; set; }

        /// <summary>
        /// Gets or sets the URL prefixes.
        /// </summary>
        /// <value>
        /// The URL prefixes.
        /// </value>
        public List<LI.Model.BusinessModel.Publisher.PublisherSsoUrlPrefix> UrlPrefixes { get; set; }
        
        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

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
        [MaximumLength(SsoDetails.JwtSecret)]
        [InputValidation]
        public string JwtSecret { get; set; }

        /// <summary>
        /// Gets or sets the JWT issuer.
        /// </summary>
        /// <value>
        /// The JWT issuer.
        /// </value>
        [MaximumLength(SsoDetails.JwtIssuer)]
        [InputValidation]
        public string JwtIssuer { get; set; }

    }
}