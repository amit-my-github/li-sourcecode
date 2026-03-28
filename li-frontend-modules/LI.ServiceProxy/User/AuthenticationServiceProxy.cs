using System.Collections.Generic;
using System.Globalization;
using LI.Model.BusinessModel.User;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// Authentication service proxy class
    /// </summary>
    public class AuthenticationServiceProxy : ServiceProxyBase, IAuthenticationServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthenticationServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public AuthenticationServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/User/Authentication/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Authenticates the publisher sso.
        /// </summary>
        /// <param name="authenticatePublisherSsoRequest">The authenticate publisher sso request.</param>
        /// <returns>
        /// Returns Authenticate publisher sso details
        /// </returns>
        public AuthenticatePublisherSsoResponse AuthenticatePublisherSso(AuthenticatePublisherSsoRequest authenticatePublisherSsoRequest)
        {
            return MakeRequest<AuthenticatePublisherSsoResponse, AuthenticatePublisherSsoRequest>("AuthenticatePublisherSso", ServiceRequestType.Post, authenticatePublisherSsoRequest);
        }

        /// <summary>
        /// Forces the sso logoff.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void ForceLogOff(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            GetRequest<object>("ForceLogOff", queryParam);
        }

        /// <summary>
        /// Processes the log off stuff.
        /// </summary>
        /// <param name="logOffRequest">The object log off request.</param>
        /// <returns>
        /// Returns logoff details
        /// </returns>
        public LogOffResponse ProcessLogOffStuff(LogOffRequest logOffRequest)
        {
            return MakeRequest<LogOffResponse, LogOffRequest>("ProcessLogOffStuff", ServiceRequestType.Post, logOffRequest);
        }

        /// <summary>
        /// The Sso authentication by ip addresses.
        /// </summary>
        /// <param name="ipAddresses">The ip addresses.</param>
        /// <returns>
        /// Returns Sso authentication result
        /// </returns>
        public SsoAuthenticationResult SsoAuthenticationByIpAddresses(ICollection<string> ipAddresses)
        {
            return MakeRequest<SsoAuthenticationResult, ICollection<string>>("SsoAuthenticationByIpAddresses", ServiceRequestType.Post, ipAddresses);
        }

        /// <summary>
        /// The Sso authentication by email address.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns Sso authentication result
        /// </returns>
        public SsoAuthenticationResult SsoAuthenticationByEmailAddress(string email)
        {
            return MakeRequest<SsoAuthenticationResult, string>("SsoAuthenticationByEmailAddress", ServiceRequestType.Post, email);
        }

        /// <summary>
        /// Ssoes the authentication.
        /// </summary>
        /// <param name="ssoAuthenticationRequest">The object sso authentication request.</param>
        /// <returns>
        /// Returns Sso authentication details
        /// </returns>
        public SsoAuthenticationResponse SsoAuthentication(SsoAuthenticationRequest ssoAuthenticationRequest)
        {
            return MakeRequest<SsoAuthenticationResponse, SsoAuthenticationRequest>("SsoAuthentication", ServiceRequestType.Post, ssoAuthenticationRequest);
        }

        /// <summary>
        /// Authenticates the automatic log on.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Sso authentication response
        /// </returns>
        public SsoAuthenticationResponse AuthenticateAutoLogOn(AutoLogOnAuthenticationRequest request)
        {
            return MakeRequest<SsoAuthenticationResponse, AutoLogOnAuthenticationRequest>("AuthenticateAutoLogOn", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Processes the automatic log on.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns User authentication details
        /// </returns>
        public UserAuthenticationResponse ProcessAutoLogOn(AutoLogOnRequest request)
        {
            return MakeRequest<UserAuthenticationResponse, AutoLogOnRequest>("ProcessAutoLogOn", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Authenticate user.
        /// </summary>
        /// <param name="userAuthenticationRequest">The user authentication request.</param>
        /// <returns>
        /// Returns User authentication details
        /// </returns>
        public UserAuthenticationResponse Authenticate(AuthenticationRequest userAuthenticationRequest)
        {
            return MakeRequest<UserAuthenticationResponse, AuthenticationRequest>("Authenticate", ServiceRequestType.Post, userAuthenticationRequest);
        }

        /// <summary>
        /// Checks the sso configuration.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns recognition status
        /// </returns>
        public string CheckSsoConfiguration(SsoConfigurationCheckRequest request)
        {
            return MakeRequest<string, SsoConfigurationCheckRequest>("CheckSsoConfiguration", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Determines whether the specified client is valid API user.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true if valid; otherwise false.
        /// </returns>
        /// <exception cref="System.NotImplementedException"></exception>
        public bool IsValidApiUser(ApiUserAuthenticationRequest request)
        {
            return MakeRequest<bool, ApiUserAuthenticationRequest>("IsValidApiUser", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the API user detail.
        /// </summary>
        /// <param name="clientId">The client identifier.</param>
        /// <returns>
        /// Returns API user
        /// </returns>
        public ApiUser GetApiUserDetail(string clientId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"clientId", clientId}
                };
            return GetRequest<ApiUser>("GetApiUserDetail", queryParam);
        }

        /// <summary>
        /// Sso authentication by URL code.
        /// </summary>
        /// <param name="urlCode">The URL code.</param>
        /// <returns>
        /// Returns Sso authentication result
        /// </returns>
        public SsoAuthenticationResult SsoAuthenticationByUrlCode(string urlCode)
        {
            return MakeRequest<SsoAuthenticationResult, string>("SsoAuthenticationByUrlCode", ServiceRequestType.Post, urlCode);
        }

        #endregion
    }
}
