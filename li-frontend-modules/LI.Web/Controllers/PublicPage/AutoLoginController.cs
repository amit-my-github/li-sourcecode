using LI.Core.Common.Constants;
using LI.Core.Document;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Logging;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.User;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Security;
using LI.Web.Model;
using StructureMap;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Controllers.PublicPage
{
    /// <summary>
    /// Automatic login controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
    [AllowAnonymous]
    public class AutoLoginController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The automatic login token service proxy
        /// </summary>
        private IAutoLoginTokenServiceProxy _autoLoginTokenServiceProxy;

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        /// <summary>
        /// The logging service proxy
        /// </summary>
        private ILoggingServiceProxy _loggingService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the automatic login token service proxy.
        /// </summary>
        /// <value>
        /// The automatic login token service proxy.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public IAutoLoginTokenServiceProxy AutoLoginTokenServiceProxy
        {
            get { return _autoLoginTokenServiceProxy ?? (_autoLoginTokenServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IAutoLoginTokenServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() })); }
            set { _autoLoginTokenServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILoggingManager LogManager
        {
            get { return _logManager ?? (_logManager = new LoggingManager()); }
            set { _logManager = value; }
        }

        /// <summary>
        /// Gets or sets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public ILoggingServiceProxy LoggingService
        {
            get { return _loggingService ?? (_loggingService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<ILoggingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() })); }
            set { _loggingService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Indexes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Auto login result</returns>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public ActionResult Index(AutoLoginRequest request)
        {
            var url = GetApplicationErrorPageUrl(ErrorCode.AutoLoginInvalidRequest);
            if (request != null && !string.IsNullOrWhiteSpace(request.Token) && !string.IsNullOrWhiteSpace(request.TargetUrl))
            {
                var loggingRequest = new AutoLoginLoggingRequest {Token = request.Token, TargetUrl = request.TargetUrl};
                if (!string.IsNullOrWhiteSpace(OpenRedirectValidator.ParseUrl(Request, request.TargetUrl)))
                {
                    if (!IsUserLoggedIn())
                    {
                        AutoLogOnToken userAutoLogOnToken = null;
                        try
                        {
                            userAutoLogOnToken = AutoLogOnTokenGenerator.GetToken(request.Token);
                        }
                        catch (Exception ex)
                        {
                            LogManager.LogErrorMessage(ex.ToString(), HttpContext);
                            loggingRequest.Message = ex.Message;
                            loggingRequest.EventId = EventType.InvalidAutoLoginToken;
                            AutoLoginSecurityLog(loggingRequest);
                            url = GetApplicationErrorPageUrl(ErrorCode.AutoLoginInvalidToken);
                        }

                        if (userAutoLogOnToken != null)
                        {
                            url = DoAutoLoginProcess(userAutoLogOnToken, loggingRequest);
                        }
                    }
                    else
                    {
                        url = request.TargetUrl;
                    }
                }
                else
                {
                    loggingRequest.EventId = EventType.UnknownWebsiteAccessViaToken;
                    AutoLoginSecurityLog(loggingRequest);
                    url = GetApplicationErrorPageUrl(ErrorCode.AutoLoginInvalidTargetUrl);
                }
            }
            return Redirect(url);
        }

        /// <summary>
        /// Does the automatic login process.
        /// </summary>
        /// <param name="userAutoLogOnToken">The user automatic log on token.</param>
        /// <param name="loggingRequest">The logging request.</param>
        /// <returns>
        /// Returns redirect url
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Model.AutoLoginLoggingRequest.set_Message(System.String)")]
        private string DoAutoLoginProcess(AutoLogOnToken userAutoLogOnToken, AutoLoginLoggingRequest loggingRequest)
        {
            string url;
            loggingRequest.UserId = userAutoLogOnToken.UserId;
            if (DateTime.Now <= userAutoLogOnToken.ExpiredOn)
            {
                url = SetupAutoLogin(userAutoLogOnToken, loggingRequest);
            }
            else
            {
                url = GetApplicationErrorPageUrl(ErrorCode.AutoLoginTokenExpired);
                loggingRequest.Message = UserLoggingInfo.TokenExpired;
                loggingRequest.EventId = EventType.InvalidAutoLoginToken;
                AutoLoginSecurityLog(loggingRequest);
            }
            return url;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Setups the automatic login.
        /// </summary>
        /// <param name="userAutoLogOnToken">The user automatic log on token.</param>
        /// <param name="logRequest">The log request.</param>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Model.AutoLoginLoggingRequest.set_Message(System.String)")]
        [SuppressMessage("ReSharper", "Html.PathError")]
        private string SetupAutoLogin(AutoLogOnToken userAutoLogOnToken, AutoLoginLoggingRequest logRequest)
        {
            string url;
            var autoLogOnResponse = AutoLoginTokenServiceProxy.VerifyAndUpdateFirstLogOn(userAutoLogOnToken.UserId);
            if (autoLogOnResponse != null && string.Equals(autoLogOnResponse.Status, ResponseStatus.Success))
            {
                CookieManager.AddLogOn(DateTime.Now);
                CookieManager.AddVisitor(string.Format(CultureInfo.InvariantCulture, "{0}#{1}", userAutoLogOnToken.UserId, autoLogOnResponse.EmailAddress));
                CookieManager.AddSso("0");
                CookieManager.AddAltUserId(string.Empty);
                CookieManager.AddUserLogOffWithValueN();
                logRequest.EventId = EventType.SuccessfullyAutoLoginViaToken;
                AutoLoginSecurityLog(logRequest);
                url = string.Format(CultureInfo.InvariantCulture, "{0}?{1}={2}", Url.Content("~/"), GeneralQueryStringKey.ReturnUrl, logRequest.TargetUrl.ToUrlEncode());
            }
            else
            {
                logRequest.EventId = EventType.UnauthorizedAttemptOfAutoLogin;
                AutoLoginSecurityLog(logRequest);
                LogManager.LogErrorMessage(ErrorCode.UnauthorizedAttemptOfAutoLoginRequest, HttpContext);
                url = GetApplicationErrorPageUrl(ErrorCode.UnauthorizedAttemptOfAutoLoginRequest);
            }
            return url;
        }

        /// <summary>
        /// Gets the application error page URL.
        /// </summary>
        /// <param name="autoLoginAction">The automatic login action.</param>
        /// <returns>
        /// Returns error page url with message
        /// </returns>
        [SuppressMessage("ReSharper", "Html.PathError")]
        private string GetApplicationErrorPageUrl(string autoLoginAction)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0}{1}", Url.Content("~/AppError?type="), autoLoginAction);
        }
        
        /// <summary>
        /// Determines whether user is already logged in
        /// </summary>
        /// <returns>
        /// Return true if  user logged in; otherwise false
        /// </returns>
        private bool IsUserLoggedIn()
        {
            return SessionManager.UserId.HasValue && SessionFixationValidator.IsValidToken(HttpContext);
        }

        /// <summary>
        /// Automatics the login security log.
        /// </summary>
        /// <param name="autoLoginLoggingRequest">The automatic login logging request.</param>
        private void AutoLoginSecurityLog(AutoLoginLoggingRequest autoLoginLoggingRequest)
        {
            if (autoLoginLoggingRequest != null)
            {
                var remarks = new StringBuilder();
                if (!string.IsNullOrWhiteSpace(autoLoginLoggingRequest.TargetUrl))
                {
                    remarks.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1} ", UserLoggingInfo.TargetUrl, autoLoginLoggingRequest.TargetUrl));
                }
                if (!string.IsNullOrWhiteSpace(autoLoginLoggingRequest.Message))
                {
                    remarks.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1}", UserLoggingInfo.Message, autoLoginLoggingRequest.Message));
                }
                LoggingService.LogSecurityEvent(new SecurityLogRequest { EventId = autoLoginLoggingRequest.EventId, Remark = remarks.ToString(), UserId = autoLoginLoggingRequest.UserId });
            }
        }

        #endregion

    }
}