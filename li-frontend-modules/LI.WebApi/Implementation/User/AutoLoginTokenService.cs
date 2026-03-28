using LI.Core.Common.Constants;
using LI.Core.Document;
using LI.Core.Extensions;
using LI.Core.Net;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.User;
using LI.WebApi.Core.Configuration;
using LI.WebApi.Core.Extensions;
using System;
using System.Globalization;
using System.Linq;
using AutoLoginTokenResponse = LI.WebApi.Models.Version2.User.AutoLoginTokenResponse;

namespace LI.WebApi.Implementation.User
{
    /// <summary>
    /// Automatic login token service class
    /// </summary>
    /// <seealso cref="ImplementationBase" />
    /// <seealso cref="IAutoLoginTokenService" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
    public class AutoLoginTokenService : ImplementationBase, IAutoLoginTokenService
    {

        #region Member variables

        /// <summary>
        /// The automatic login token service proxy
        /// </summary>
        private readonly IAutoLoginTokenServiceProxy _autoLoginTokenServiceProxy;

        /// <summary>
        /// The logging service
        /// </summary>
        private readonly ILoggingServiceProxy _loggingServiceProxy;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoLoginTokenService" /> class.
        /// </summary>
        /// <param name="autoLoginTokenServiceProxy">The automatic login token service proxy.</param>
        /// <param name="loggingServiceProxy">The logging service proxy.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public AutoLoginTokenService(IAutoLoginTokenServiceProxy autoLoginTokenServiceProxy, ILoggingServiceProxy loggingServiceProxy)
        {
            _autoLoginTokenServiceProxy = autoLoginTokenServiceProxy;
            _loggingServiceProxy = loggingServiceProxy;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the automatic login token service proxy.
        /// </summary>
        /// <value>
        /// The automatic login token service proxy.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public IAutoLoginTokenServiceProxy AutoLoginTokenServiceProxy
        {
            get
            {
                _autoLoginTokenServiceProxy.SubSiteCode = Controller.SubSiteCode;
                _autoLoginTokenServiceProxy.SetParameter(new ServiceProxyParameter { UiCultureCode = Controller.CultureCode });
                return _autoLoginTokenServiceProxy;
            }
        }

        /// <summary>
        /// Gets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public ILoggingServiceProxy LoggingService
        {
            get
            {
                _loggingServiceProxy.SubSiteCode = Controller.SubSiteCode;
                _loggingServiceProxy.SetParameter(new ServiceProxyParameter { UiCultureCode = Controller.CultureCode });
                return _loggingServiceProxy;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether this instance is authorized.
        /// </summary>
        /// <returns>
        /// Return status of authorization
        /// </returns>
        public string IsAuthorized()
        {
            return AutoLoginTokenServiceProxy.IsAuthorized(Controller.UserId);
        }

        /// <summary>
        /// Generates the token.
        /// </summary>
        /// <returns>
        /// Returns Automatic login token response
        /// </returns>
        public AutoLoginTokenResponse GenerateToken(string emailAddress)
        {
            var response = new AutoLoginTokenResponse {Status = ResponseStatus.InvalidEmail};
            if (!string.IsNullOrWhiteSpace(emailAddress))
            {
                var autoLoginTokenRequest = new AutoLoginTokenRequest {EmailAddress = emailAddress, ReferencedUserId = Controller.UserId};
                var autoLoginResponse = AutoLoginTokenServiceProxy.GenerateToken(autoLoginTokenRequest);
                if (autoLoginResponse != null)
                {
                    if (string.Equals(ResponseStatus.Success, autoLoginResponse.Status, StringComparison.OrdinalIgnoreCase) && autoLoginResponse.UserId > 0)
                    {
                        var currentTimestamp = DateTime.Now.AddMinutes(ConfigurationParameter.AutoLoginTimeoutToAccessApplication);
                        response.Status = autoLoginResponse.Status;
                        response.Token = GetAutoLoginToken(autoLoginResponse.UserId, currentTimestamp);
                        response.ExpiredOn = currentTimestamp.ToUniversalTime().ToString(DateFormat.Utc, CultureInfo.InvariantCulture);
                        LogAutoLoginTokenGeneratedEvent(response, autoLoginResponse.UserId);
                    }
                    else
                    {
                        response.Status = autoLoginResponse.Status;
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the automatic login token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="expiredOn">The expired on.</param>
        /// <returns>
        /// Returns automatic login token
        /// </returns>
        private static string GetAutoLoginToken(int userId, DateTime expiredOn)
        {
            var autoLogOnToken = new AutoLogOnToken
            {
                UserId = userId,
                ExpiredOn = expiredOn
            };
            return AutoLogOnTokenGenerator.GetToken(autoLogOnToken);
        }

        /// <summary>
        /// Logs the automatic login token generated event.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="requestedForUserId">The requested for user identifier.</param>
        private void LogAutoLoginTokenGeneratedEvent(AutoLoginTokenResponse response, int requestedForUserId)
        {
            var clientIpAddresses = IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(Controller.Request.GetServerVariable(ServerVariables.HttpXForwardedForServerVariable), Controller.Request.GetServerVariable(ServerVariables.RemoteAddressServerVariable)), Controller.Request.GetUserHostAddress());
            var autoLoginTokenGeneratedLog = new AppUsageLogRequest
            {
                EventId = EventType.GenerateAutoLoginToken,
                ChangeByUserId = Controller.UserId,
                UserId = requestedForUserId,
                Remarks = string.Format(CultureInfo.InvariantCulture, "[Token]: {0} [Expired on]: {1}", response.Token, response.ExpiredOn),
                IpAddress = clientIpAddresses.HasItem() ? clientIpAddresses.FirstOrDefault() : string.Empty
            };
            LoggingService.LogAppUsageEvent(autoLoginTokenGeneratedLog);
        }

        #endregion

    }
}