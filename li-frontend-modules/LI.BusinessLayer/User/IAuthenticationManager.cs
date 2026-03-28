using LI.BusinessLayer.User.Data;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the authentication manager.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAuthenticationManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Authenticates the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns authentication response</returns>
        UserAuthenticationResponse Authenticate(AuthenticationRequest request);

        /// <summary>
        /// The Sso authentication by email address.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns Sso authentication result
        /// </returns>
        SsoAuthenticationResult SsoAuthenticationByEmailAddress(string emailAddress);

        /// <summary>
        /// The Sso authentication by ip addresses.
        /// </summary>
        /// <param name="ipAddresses">The ip addresses.</param>
        /// <returns>
        /// Returns Sso authentication result
        /// </returns>
        SsoAuthenticationResult SsoAuthenticationByIpAddresses(ICollection<string> ipAddresses);

        /// <summary>
        /// Checks the sso configuration.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string CheckSsoConfiguration(SsoConfigurationCheckRequest request);

        /// <summary>
        /// Detects the sso by email address.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <param name="companyCode">The company code.</param>
        /// <returns>
        /// Returns Sso data
        /// </returns>
        SsoData DetectSsoByEmailAddress(string emailAddress, string companyCode);

        /// <summary>
        /// Detects the sso by ip addresses.
        /// </summary>
        /// <param name="ipAddresses">The ip addresses.</param>
        /// <param name="companyCode">The company code.</param>
        /// <returns>
        /// Returns Sso data
        /// </returns>
        SsoData DetectSsoByIpAddresses(ICollection<string> ipAddresses, string companyCode);

        /// <summary>
        /// Processes the automatic log on.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns User authentication response
        /// </returns>
        UserAuthenticationResponse ProcessAutoLogOn(AutoLogOnRequest request);

        /// <summary>
        /// Authenticates the automatic log on.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Sso authentication response
        /// </returns>
        SsoAuthenticationResponse AuthenticateAutoLogOn(AutoLogOnAuthenticationRequest request);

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
