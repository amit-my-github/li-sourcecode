using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// Interface for the authentication service proxy.
    /// </summary>
    public interface IAuthenticationServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Forces the sso logoff.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void ForceLogOff(int userId);

        /// <summary>
        /// Processes the log off stuff.
        /// </summary>
        /// <param name="logOffRequest">The object log off request.</param>
        /// <returns>
        /// Returns logoff details
        /// </returns>
        LogOffResponse ProcessLogOffStuff(LogOffRequest logOffRequest);

        /// <summary>
        /// The Sso authentication by ip addresses.
        /// </summary>
        /// <param name="ipAddresses">The ip addresses.</param>
        /// <returns>
        /// Returns Sso authentication result
        /// </returns>
        SsoAuthenticationResult SsoAuthenticationByIpAddresses(ICollection<string> ipAddresses);

        /// <summary>
        /// The Sso authentication by email address.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns Sso authentication result
        /// </returns>
        SsoAuthenticationResult SsoAuthenticationByEmailAddress(string email);

        /// <summary>
        /// Ssoes the authentication.
        /// </summary>
        /// <param name="ssoAuthenticationRequest">The object sso authentication request.</param>
        /// <returns>
        /// Returns Sso authentication details
        /// </returns>
        SsoAuthenticationResponse SsoAuthentication(SsoAuthenticationRequest ssoAuthenticationRequest);

        /// <summary>
        /// Authenticates the automatic log on.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Sso authentication response
        /// </returns>
        SsoAuthenticationResponse AuthenticateAutoLogOn(AutoLogOnAuthenticationRequest request);

        /// <summary>
        /// Authenticates the publisher sso.
        /// </summary>
        /// <param name="authenticatePublisherSsoRequest">The authenticate publisher sso request.</param>
        /// <returns>
        /// Returns Authenticate publisher sso details
        /// </returns>
        AuthenticatePublisherSsoResponse AuthenticatePublisherSso(AuthenticatePublisherSsoRequest authenticatePublisherSsoRequest);

        /// <summary>
        /// Processes the automatic log on.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns User authentication details
        /// </returns>
        UserAuthenticationResponse ProcessAutoLogOn(AutoLogOnRequest request);

        /// <summary>
        /// Authenticate user.
        /// </summary>
        /// <param name="userAuthenticationRequest">The user authentication request.</param>
        /// <returns>
        /// Returns User authentication details
        /// </returns>
        UserAuthenticationResponse Authenticate(AuthenticationRequest userAuthenticationRequest);

        /// <summary>
        /// Checks the sso configuration.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns recognition status
        /// </returns>
        string CheckSsoConfiguration(SsoConfigurationCheckRequest request);

        /// <summary>
        /// Determines whether the specified client is valid API user.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns true if valid; otherwise false.</returns>
        bool IsValidApiUser(ApiUserAuthenticationRequest request);

        /// <summary>
        /// Gets the API user detail.
        /// </summary>
        /// <param name="clientId">The client identifier.</param>
        /// <returns>
        /// Returns API user
        /// </returns>
        ApiUser GetApiUserDetail(string clientId);

        /// <summary>
        /// Sso authentication by URL code.
        /// </summary>
        /// <param name="urlCode">The URL code.</param>
        /// <returns>
        /// Returns Sso authentication result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        SsoAuthenticationResult SsoAuthenticationByUrlCode(string urlCode);

        #endregion
    }
}
