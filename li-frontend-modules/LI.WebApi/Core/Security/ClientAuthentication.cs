using LI.Core.Common.Constants;
using LI.Core.Security.Cryptography;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.User;
using LI.WebApi.Core.Constants;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Claims;
using System.Threading.Tasks;

namespace LI.WebApi.Core.Security
{
    /// <summary>
    /// Client authentication class
    /// </summary>
    public class ClientAuthentication : IClientAuthentication
    {
        #region Member variables

        /// <summary>
        /// The role separator
        /// </summary>
        public const string ValueSeparator = "#";

        /// <summary>
        /// The encryption version2
        /// </summary>
        public const string EncryptionVersion2 = "v2";

        /// <summary>
        /// The sub site code
        /// </summary>
        private string _subSiteCode = SubSiteCode.DefaultSubSiteCode;

        /// <summary>
        /// The UI culture code
        /// </summary>
        private string _uiCultureCode = CultureCode.DutchNetherlands;

        /// <summary>
        /// The authentication service
        /// </summary>
        private IAuthenticationServiceProxy _authenticationService;

        /// <summary>
        /// The logging service
        /// </summary>
        private ILoggingServiceProxy _loggingService;

        /// <summary>
        /// The user setting service proxy
        /// </summary>
        private IUserSettingServiceProxy _userSettingServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the authentication service.
        /// </summary>
        /// <value>
        /// The authentication service.
        /// </value>
        public IAuthenticationServiceProxy AuthenticationService
        {
            get { return _authenticationService ?? (_authenticationService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(_subSiteCode).GetInstance<IAuthenticationServiceProxy>().SetParameter(new ServiceProxyParameter { UiCultureCode = _uiCultureCode })); }
            set { _authenticationService = value; }
        }

        /// <summary>
        /// Gets or sets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public ILoggingServiceProxy LoggingService
        {
            get { return _loggingService ?? (_loggingService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(_subSiteCode).GetInstance<ILoggingServiceProxy>().SetParameter(new ServiceProxyParameter { UiCultureCode = _uiCultureCode })); }
            set { _loggingService = value; }
        }

        /// <summary>
        /// Gets or sets the user setting service proxy.
        /// </summary>
        /// <value>
        /// The user setting service proxy.
        /// </value>
        public IUserSettingServiceProxy UserSettingServiceProxy
        {
            get { return _userSettingServiceProxy ?? (_userSettingServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(_subSiteCode).GetInstance<IUserSettingServiceProxy>().SetParameter(new ServiceProxyParameter { UiCultureCode = _uiCultureCode }));}
            set { _userSettingServiceProxy = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Authenticates the specified client identifier.
        /// </summary>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="clientSecret">The client secret.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Return true if valid client; otherwise false
        /// </returns>
        public Task<bool> Authenticate(string clientId, string clientSecret, string subSiteCode, string uiCultureCode)
        {
            _subSiteCode = subSiteCode;
            _uiCultureCode = uiCultureCode;
            if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
            {
                return Task.FromResult(false);
            }
            var request = new ApiUserAuthenticationRequest
                {
                    ClientId = clientId,
                    ClientSecret = clientSecret
                };
            return Task.FromResult(AuthenticationService.IsValidApiUser(request));
        }

        /// <summary>
        /// Gets the API user detail.
        /// </summary>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns API user
        /// </returns>
        public Task<ApiUser> GetApiUserDetail(string clientId, string subSiteCode, string uiCultureCode)
        {
            _subSiteCode = subSiteCode;
            _uiCultureCode = uiCultureCode;
            return string.IsNullOrWhiteSpace(clientId) ? Task.FromResult<ApiUser>(null) : Task.FromResult(AuthenticationService.GetApiUserDetail(clientId));
        }

        /// <summary>
        /// Validate the user email verification while access web api token
        /// </summary>
        /// <param name="emailAddress">The email addresss.</param>
        /// <param name="userId">The userid.</param>
        /// <returns>
        /// Returns true if email is valid otherwise false
        /// </returns>
        public bool ValidateUserEmail(int userId, string emailAddress)
        {
            if (userId > 0 && !string.IsNullOrWhiteSpace(emailAddress))
            {
                var email = UserSettingServiceProxy.GetEmailByUserId(userId);
                return string.Equals(emailAddress, email, StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }
            
        /// <summary>
        /// Gets the identity.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="authenticationType">Type of the authentication.</param>
        /// <returns>
        /// Returns Claims identity
        /// </returns>
        public ClaimsIdentity GetIdentity(ApiUser user, string authenticationType)
        {
            var identity = new ClaimsIdentity(authenticationType);
            identity.AddClaim(new Claim(IdentityKeys.ClientId, GetEncryptedValue(user.EmailAddress)));
            identity.AddClaim(new Claim(IdentityKeys.UserId, GetEncryptedValue(user.UserId.ToString(CultureInfo.InvariantCulture))));
            identity.AddClaim(new Claim(IdentityKeys.Roles, GetEncryptedValue(CombineValues(user.Roles))));
            identity.AddClaim(new Claim(IdentityKeys.AccessibleSubSites, GetEncryptedValue(CombineValues(user.AccessibleSubSites))));
            identity.AddClaim(new Claim(IdentityKeys.EncryptionVersion, EncryptionVersion2));
            return identity;
        }

        /// <summary>
        /// Logs the specified event identifier.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="message">The message.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public void Log(int eventId, string clientId, string message, string uiCultureCode)
        {
            _uiCultureCode = uiCultureCode;
            var clientIdText = string.IsNullOrWhiteSpace(clientId) ? string.Empty : "[ClientId]: " + clientId;
            var messageText = string.IsNullOrWhiteSpace(message) ? string.Empty : "[Error]: " + message;
            var linefeedText = !string.IsNullOrWhiteSpace(clientIdText) && !string.IsNullOrWhiteSpace(messageText) ? UsageLoggingControlCharacters.Linefeed : string.Empty;
            var logRequest = new SecurityLogRequest { EventId = eventId, Remark = clientIdText + linefeedText + messageText };
            LoggingService.LogSecurityEvent(logRequest);
        }

        /// <summary>
        /// Combines the roles.
        /// </summary>
        /// <param name="values">The roles.</param>
        /// <returns>
        /// Returns roles
        /// </returns>
        private static string CombineValues(IEnumerable<string> values)
        {
            return values == null ? string.Empty : string.Join(ValueSeparator, values);
        }

        /// <summary>
        /// Gets the encrypted value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns encrypted value
        /// </returns>
        private static string GetEncryptedValue(string value)
        {
            return CryptoServiceProvider.EncryptAES(value);
        }

        #endregion
    }
}