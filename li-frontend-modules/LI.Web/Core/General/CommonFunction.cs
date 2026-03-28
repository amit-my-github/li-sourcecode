using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Core.Security.Cryptography;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Language;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.AcademicBookshop;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Language;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.User;
using LI.Web.Core.Configuration;
using LI.Web.Core.Features;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Browser;
using LI.Web.Model;
using Newtonsoft.Json;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace LI.Web.Core.General
{
    /// <summary>
    /// Class used for containing common function used across web layer.
    /// </summary>
    public static class CommonFunction
    {
        #region Member variables

        /// <summary>
        /// The user management service
        /// </summary>
        private static IUserManagementServiceProxy _userManagementService;

        /// <summary>
        /// The user setting service
        /// </summary>
        private static IUserSettingServiceProxy _userSettingService;

        /// <summary>
        /// The logging service proxy
        /// </summary>
        private static ILoggingServiceProxy _loggingServiceProxy;

        /// <summary>
        /// The authentication service
        /// </summary>
        private static IAuthenticationServiceProxy _authenticationService;

        /// <summary>
        /// The website tour count
        /// </summary>
        private static ITourCount _websiteTourCount;

        /// <summary>
        /// The more like this feature
        /// </summary>
        private static IFeature _moreLikeThisFeature;

        /// <summary>
        /// The Nps feedback campaign manager
        /// </summary>
        private static INpsFeedbackCampaignManager _npsFeedbackCampaignManager;

        /// <summary>
        /// The company management service
        /// </summary>
        private static ICompanyManagementServiceProxy _companyManagementService;

        /// <summary>
        /// The ranking visualization
        /// </summary>
        private static IFeature _rankingVisualization;

        /// <summary>
        /// The language service
        /// </summary>
        private static ILanguageServiceProxy _languageService;

        /// <summary>
        /// The source and catalog alert
        /// </summary>
        private static IFeature _sourceAndCatalogAlert;

        /// <summary>
        /// The display in application message
        /// </summary>
        private static IFeature _displayInAppMessage;

        /// <summary>
        /// The web content service
        /// </summary>
        private static IWebContentServiceProxy _webContentService;

        /// <summary>
        /// The log manager
        /// </summary>
        private static ILoggingManager _logManager;

        /// <summary>
        /// The basket service proxy
        /// </summary>
        private static IBasketServiceProxy _basketServiceProxy;

        /// <summary>
        /// The citation extraction
        /// </summary>
        private static IFeature _citationExtraction;

        /// <summary>
        /// The alumni company feature
        /// </summary>
        private static IFeature _alumniCompanyFeature;

        /// <summary>
        /// The thumbnail on dossier result page
        /// </summary>
        private static IFeature _thumbnailOnDossierResultPage;

        /// <summary>
        /// The show document highlighted annotation
        /// </summary>
        private static IFeature _showDocumentHighlightedAnnotation;

        /// <summary>
        /// The law document open preference
        /// </summary>
        private static IFeature _lawDocumentOpenPreference;

        /// <summary>
        /// The justi bot
        /// </summary>
        private static IFeature _justiBot;

        /// <summary>
        /// The jurisprudence document open preference
        /// </summary>
        private static IFeature _jurisprudenceDocumentOpenPreference;

        /// <summary>
        /// The enhanced jurisprudence viewer
        /// </summary>
        private static IFeature _enhancedJurisprudenceViewer;

        /// <summary>
        /// The InView label change feature
        /// </summary>
        private static IFeature _inViewLabelChangeFeature;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user management service.
        /// </summary>
        /// <value>
        /// The user management service.
        /// </value>
        public static IUserManagementServiceProxy UserManagementService
        {
            get { return _userManagementService ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IUserManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }); }
            set { _userManagementService = value; }
        }

        /// <summary>
        /// Gets or sets the user setting service.
        /// </summary>
        /// <value>
        /// The user setting service.
        /// </value>
        public static IUserSettingServiceProxy UserSettingService
        {
            get { return _userSettingService ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IUserSettingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }); }
            set { _userSettingService = value; }
        }

        /// <summary>
        /// Gets or sets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public static ILoggingServiceProxy LoggingService
        {
            get { return _loggingServiceProxy ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<ILoggingServiceProxy>(); }
            set { _loggingServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the authentication service.
        /// </summary>
        /// <value>
        /// The authentication service.
        /// </value>
        public static IAuthenticationServiceProxy AuthenticationService
        {
            get { return _authenticationService ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IAuthenticationServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }); }
            set { _authenticationService = value; }
        }

        /// <summary>
        /// Gets the browser CSS.
        /// </summary>
        /// <value>
        /// The browser CSS.
        /// </value>
        public static string BrowserCss
        {
            get
            {
                var cssName = string.Empty;
                switch (BrowserManager.BrowserName.ToUpper(CultureInfo.InvariantCulture))
                {
                    case BrowserNames.Ie:
                        if (!string.IsNullOrWhiteSpace(BrowserManager.BrowserType))
                        {
                            cssName = "b-" + BrowserManager.BrowserType.ToLower(CultureInfo.CurrentCulture);
                        }
                        break;
                    default:
                        cssName = "b-" + BrowserManager.BrowserName.ToLower(CultureInfo.CurrentCulture);
                        break;
                }
                return cssName;
            }
        }

        /// <summary>
        /// Gets the cookies data.
        /// </summary>
        /// <value>
        /// Returns Tuple Data: IsCookieFound,Email,UserId,IsSso,AltUserId
        /// </value>
        public static Tuple<bool, string, int, bool, string> CookiesData
        {
            get
            {
                var cookieData = GetDefaultCookieData();
                if (CookieManager.DoesBrowserSupportCookie && !(!string.IsNullOrWhiteSpace(CookieManager.UserLogOff) && string.Equals(CookieManager.UserLogOff, "Y", StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrWhiteSpace(CookieManager.LogOn) && DateTime.TryParseExact(CookieManager.LogOn, CommonConstants.CookieDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTime cookieDate))
                {
                    cookieData = SetCookieData(cookieDate);
                }
                return cookieData;
            }
        }

        /// <summary>
        /// Gets the li remember me cookie data.
        /// </summary>
        /// <value>
        /// The check li remember me cookie, return tuple data : IsValidCookieFound, UserId
        /// </value>
        public static Tuple<bool, int> RememberMeCookieData
        {
            get
            {
                var cookieData = Tuple.Create(false, 0);
                if (CookieManager.DoesBrowserSupportCookie && !string.IsNullOrWhiteSpace(CookieManager.LIRememberMe))
                {
                    var response = JsonConvert.DeserializeObject<RememberMeCookieParameter>(CookieManager.LIRememberMe);
                    if (response != null && response.UserId > 0 && !string.IsNullOrWhiteSpace(response.ExpireDateTime) && DateTime.TryParseExact(response.ExpireDateTime, CommonConstants.CookieDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTime cookieDate) && (DateTime.Now - cookieDate).Days <= CookieManager.LIRememberMeCookieExpiryDays && UserManagementService.IsValidUser(response.UserId, response.Identity) && UserManagementService.IsValidAutoLogOnKey(response.UserId, response.AutoLogOnKey))
                    {
                        return new Tuple<bool, int>(true, response.UserId);
                    }
                    CookieManager.AddLIRememberMe(0, string.Empty, DateTime.Now, string.Empty);
                }
                return cookieData;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is non verified email address.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is non verified email address; otherwise, <c>false</c>.
        /// </value>
        public static bool IsNonVerifiedEmailAddress
        {
            get { return SessionManager.ShouldUseAlternativeUserIdentification.HasValue && SessionManager.ShouldUseAlternativeUserIdentification.Value && (string.IsNullOrWhiteSpace(SessionManager.UserEmailAddress) || (!string.IsNullOrWhiteSpace(SessionManager.UserEmailAddress) && !GetEmailVerificationStatus(SessionManager.UserId ?? 0))); }
        }

        /// <summary>
        /// Determines whether logged in user belongs to a company with Alternate User Identification feature enabled or not
        /// </summary>
        /// <returns>True, if user belongs to a company with Alternate User Identification feature enabled; else False</returns>
        public static bool IsAlternateUserIdOn
        {
            get { return SessionManager.ShouldUseAlternativeUserIdentification.HasValue && SessionManager.ShouldUseAlternativeUserIdentification.Value; }
        }

        /// <summary>
        /// Gets Email address separators (useful when multiple email addresses are specified)
        /// </summary>
        [SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
        public static char[] EmailAddressSeparators
        {
            get { return new[] { ',', ';', ' ', '\n' }; }
        }

        /// <summary>
        /// Gets or sets the website tour count.
        /// </summary>
        /// <value>
        /// The website tour count.
        /// </value>
        public static ITourCount WebsiteTours
        {
            get { return _websiteTourCount ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<ITourCount>(); }
            set { _websiteTourCount = value; }
        }

        /// <summary>
        /// Gets or sets the more like this.
        /// </summary>
        /// <value>
        /// The more like this.
        /// </value>
        public static IFeature MoreLikeThis
        {
            get { return _moreLikeThisFeature ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IFeature>("MoreLikeThis"); }
            set { _moreLikeThisFeature = value; }
        }

        /// <summary>
        /// Gets or sets the citation extraction.
        /// </summary>
        /// <value>
        /// The citation extraction.
        /// </value>
        public static IFeature CitationExtraction
        {
            get { return _citationExtraction ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IFeature>("CitationExtraction"); }
            set { _citationExtraction = value; }
        }

        /// <summary>
        /// Gets or sets the Nps Nps manager.
        /// </summary>
        /// <value>
        /// The Nps Nps manager.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static INpsFeedbackCampaignManager NpsFeedbackCampaignManager
        {
            get { return _npsFeedbackCampaignManager ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<INpsFeedbackCampaignManager>(); }
            set { _npsFeedbackCampaignManager = value; }
        }

        /// <summary>
        /// Gets or sets the company management service.
        /// </summary>
        /// <value>
        /// The company management service.
        /// </value>
        public static ICompanyManagementServiceProxy CompanyManagementService
        {
            get { return _companyManagementService ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }); }
            set { _companyManagementService = value; }
        }

        /// <summary>
        /// Gets or sets the ranking visualization.
        /// </summary>
        /// <value>
        /// The ranking visualization.
        /// </value>
        public static IFeature RankingVisualization
        {
            get { return _rankingVisualization ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IFeature>("RankingVisualization"); }
            set { _rankingVisualization = value; }
        }

        /// <summary>
        /// Gets or sets the language service.
        /// </summary>
        /// <value>
        /// The language service.
        /// </value>
        public static ILanguageServiceProxy LanguageService
        {
            get { return _languageService ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<ILanguageServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }); }
            set { _languageService = value; }
        }

        /// <summary>
        /// Gets or sets the source and catalog alert.
        /// </summary>
        /// <value>
        /// The source and catalog alert.
        /// </value>
        public static IFeature SourceAndCatalogAlert
        {
            get { return _sourceAndCatalogAlert ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IFeature>("SourceAndCatalogAlert"); }
            set { _sourceAndCatalogAlert = value; }
        }

        /// <summary>
        /// Gets or sets the display in application message.
        /// </summary>
        /// <value>
        /// The display in application message.
        /// </value>
        public static IFeature DisplayInAppMessage
        {
            get => _displayInAppMessage ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IFeature>("DisplayInAppMessage");
            set => _displayInAppMessage = value;
        }

        /// <summary>
        /// Gets or sets the web content service.
        /// </summary>
        /// <value>
        /// The web content service.
        /// </value>
        public static IWebContentServiceProxy WebContentService
        {
            get { return _webContentService ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IWebContentServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }); }
            set { _webContentService = value; }
        }

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public static ILoggingManager LogManager
        {
            get { return _logManager ?? (_logManager = new LoggingManager()); }
            set { _logManager = value; }
        }

        /// <summary>
        /// Gets or sets the basket service proxy.
        /// </summary>
        /// <value>
        /// The basket service proxy.
        /// </value>
        public static IBasketServiceProxy BasketServiceProxy
        {
            get { return _basketServiceProxy ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IBasketServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }); }
            set { _basketServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the alumni company feature.
        /// </summary>
        /// <value>
        /// The alumni company feature.
        /// </value>
        public static IFeature AlumniCompanyFeature
        {
            get { return _alumniCompanyFeature ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IFeature>("AlumniCompany"); }
            set { _alumniCompanyFeature = value; }
        }

        /// <summary>
        /// Gets or sets the thumbnail on dossier result page.
        /// </summary>
        /// <value>
        /// The thumbnail on dossier result page.
        /// </value>
        public static IFeature ThumbnailOnDossierResultPage
        {
            get { return _thumbnailOnDossierResultPage ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IFeature>("ThumbnailOnDossierResultPage"); }
            set { _thumbnailOnDossierResultPage = value; }
        }

        /// <summary>
        /// Gets or sets the show document highlighted annotation.
        /// </summary>
        /// <value>
        /// The show document highlighted annotation.
        /// </value>
        public static IFeature ShowDocumentHighlightedAnnotation
        {
            get { return _showDocumentHighlightedAnnotation ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IFeature>("ShowDocumentHighlightedAnnotation"); }
            set { _showDocumentHighlightedAnnotation = value; }
        }

        /// <summary>
        /// Gets or sets the law document open preference.
        /// </summary>
        /// <value>
        /// The law document open preference.
        /// </value>
        public static IFeature LawDocumentOpenPreference
        {
            get { return _lawDocumentOpenPreference ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IFeature>("LawDocumentOpenPreference"); }
            set { _lawDocumentOpenPreference = value; }
        }

        /// <summary>
        /// Gets or sets the justi bot.
        /// </summary>
        /// <value>
        /// The justi bot.
        /// </value>
        public static IFeature JustiBot
        {
            get { return _justiBot ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IFeature>("JustiBot"); }
            set { _justiBot = value; }
        }

        /// <summary>
        /// Gets or sets the jurisprudence document open preference.
        /// </summary>
        /// <value>
        /// The jurisprudence document open preference.
        /// </value>
        public static IFeature JurisprudenceDocumentOpenPreference
        {
            get { return _jurisprudenceDocumentOpenPreference ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IFeature>("JurisprudenceDocumentOpenPreference"); }
            set { _jurisprudenceDocumentOpenPreference = value; }
        }

        /// <summary>
        /// Gets or sets the enhanced jurisprudence viewer.
        /// </summary>
        /// <value>
        /// The enhanced jurisprudence viewer.
        /// </value>
        public static IFeature EnhancedJurisprudenceViewer
        {
            get { return _enhancedJurisprudenceViewer ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IFeature>("EnhancedJurisprudenceViewer"); }
            set { _enhancedJurisprudenceViewer = value; }
        }

        /// <summary>
        /// Gets or sets the InView label change feature.
        /// </summary>
        /// <value>
        /// The InView label change feature.
        /// </value>
        public static IFeature InViewLabelChangeFeature
        {
            get { return _inViewLabelChangeFeature ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IFeature>("InViewLabelChange"); }
            set { _inViewLabelChangeFeature = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the sub site code from HttpContext.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns>
        /// Returns SubSiteCode
        /// </returns>
        public static string GetSubSiteCode(HttpContextBase context)
        {
            return GetSubSiteCode(RouteTable.Routes.GetRouteData(context));
        }

        /// <summary>
        /// Gets the sub site code from routing data.
        /// </summary>
        /// <param name="routingData">The routing data.</param>
        /// <returns>Returns SubSiteCode</returns>
        public static string GetSubSiteCode(RouteData routingData)
        {
            var subSiteCode = GetRouteDataValue(routingData, RouteDataKeys.Site);
            subSiteCode = string.IsNullOrWhiteSpace(subSiteCode) ? string.Empty : subSiteCode;
            return SessionManager.UserId.HasValue ? SubSiteManager.GetSubSiteCode() : SubSiteManager.GetSubSiteCode(subSiteCode);
        }

        /// <summary>
        /// Gets the route data value.
        /// </summary>
        /// <param name="routingData">The routing data.</param>
        /// <param name="routeKey">The route key.</param>
        /// <returns>Return RouteData Value based on key </returns>
        public static string GetRouteDataValue(RouteData routingData, string routeKey)
        {
            object action = null;
            routingData?.Values.TryGetValue(routeKey, out action);
            return action != null ? action.ToString() : string.Empty;
        }

        /// <summary>
        /// Shows the generate password for sso user.
        /// </summary>
        /// <returns></returns>
        public static bool ShowGeneratePasswordForSsoUser()
        {
            var isShow = SessionManager.IsSsoLogOn.HasValue && SessionManager.IsSsoLogOn.Value && SessionManager.AllowPasswordGeneration.HasValue && SessionManager.AllowPasswordGeneration.Value && !(SessionManager.IsSsoPasswordGenerated.HasValue && SessionManager.IsSsoPasswordGenerated.Value) && !(SessionManager.IsIgnoreSso.HasValue && SessionManager.IsIgnoreSso.Value);
            if (isShow && IsAlternateUserIdOn)
            {
                isShow = !IsNonVerifiedEmailAddress;
            }
            return isShow;
        }

        /// <summary>
        /// Forces the log off.
        /// </summary>
        /// <param name="context">The context.</param>
        public static void ForceLogOff(HttpContextBase context)
        {
            RemoveMultipleSessionsTokenCache();
            SessionManager.Abandon();
            if (!context.Response.IsRequestBeingRedirected)
            {
                context.Response.Redirect(string.Format(CultureInfo.InvariantCulture, "~/{0}?{1}=F", "UserMenu/LogOff", GeneralQueryStringKey.HomeLogOff));
            }
        }

        /// <summary>
        /// Gets the dictionary value.
        /// </summary>
        /// <param name="dictionary">The dictionary.</param>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        public static string GetDictionaryValue(Dictionary<string, string> dictionary, string key)
        {
            return dictionary.ContainsKey(key) ? dictionary[key] : string.Empty;
        }

        /// <summary>
        /// Gets the select list item.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <param name="isSelected">if set to <c>true</c> [is selected].</param>
        /// <returns>Retune SelectListItem</returns>
        public static SelectListItem GetSelectListItem(string key, string value, bool isSelected)
        {
            return new SelectListItem
            {
                Text = key,
                Value = value,
                Selected = isSelected
            };
        }

        /// <summary>
        /// Emails the verification URL.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns></returns>
        [SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        public static string EmailVerificationUrl(int userId, string emailAddress)
        {
            var baseAddress = WebsiteUrlManager.WebsiteBaseAddress;
            var encryptedId = CryptoServiceProvider.EncryptAES(userId.ToString(CultureInfo.InvariantCulture));
            var encryptedEmail = CryptoServiceProvider.EncryptAES(emailAddress);
            return baseAddress + "EmailVerified?token=" + HttpUtility.UrlEncode(encryptedId) + "&email=" + HttpUtility.UrlEncode(encryptedEmail);
        }


        /// <summary>
        /// Updates the last activity.
        /// </summary>
        /// <returns> Return true</returns>
        public static void UpdateLastActivity()
        {
            if (!SessionManager.UserId.HasValue) return;
            if (!SessionManager.LastActivityLogDateTime.HasValue || (DateTime.Now - SessionManager.LastActivityLogDateTime.Value).TotalMinutes > ConfigurationParameter.UpdateUserActivityAfterMinutes)
            {
                var activeStatus = UserActiveStatusCode.ActiveRegular;
                if (SessionManager.IsSsoLogOn.HasValue && SessionManager.IsSsoLogOn.Value)
                {
                    activeStatus = UserActiveStatusCode.ActiveSsoOffice;
                    //Rather, verifying again for SSO active-status (db pings or fill-session-at-login etc.), let's pick one of the values (A_S_O OR A_S_X)
                }
                var requestData = new UpdateUserStatusRequest
                {
                    UserId = SessionManager.UserId.Value,
                    Status = activeStatus
                };
                UserSettingService.UpdateLastActivity(requestData);
                SessionManager.LastActivityLogDateTime = DateTime.Now;
            }
        }

        /// <summary>
        /// Logs the user visit.
        /// </summary>
        /// <param name="isNewSession">if set to <c>true</c> the new session.</param>
        /// <param name="ignoreReadOnly">if set to <c>true</c> [ignore read only].</param>
        /// <param name="requestUrl">The request URL.</param>
        [SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "2#")]
        public static void LogUserVisit(bool isNewSession, bool ignoreReadOnly, string requestUrl)
        {
            if (!SessionManager.UserId.HasValue || SessionManager.IsInternalCompany || (SessionManager.IsReadOnly() && !ignoreReadOnly))
            {
                return;
            }
            if (isNewSession || !SessionManager.LastActivityLogDateTime.HasValue || (DateTime.Now - SessionManager.LastActivityLogDateTime.Value).TotalMinutes > ConfigurationParameter.LogUserVisitAfterMinutes)
            {
                var userId = SessionManager.UserId ?? 0;
                var lastActivity = UserSettingService.GetLastActivity(userId) ?? DateTime.Now.AddHours(-1);
                if ((DateTime.Now - lastActivity).TotalMinutes > ConfigurationParameter.LogUserVisitAfterMinutes)
                {
                    var requestData = new UpdateUserStatusRequest
                    {
                        UserId = SessionManager.UserId.Value
                    };
                    UserSettingService.UpdateLastActivity(requestData);
                    var userVisitLog = new AppUsageLogRequest
                    {
                        UserId = userId,
                        CompanyId = SessionManager.CompanyId ?? 0,
                        EventId = EventType.UserVisits,
                        CustomerSegment = SessionManager.CustomerSegment,
                        CustomerSegmentUnit = SessionManager.CustomerSegmentUnit,
                        Remarks = "[Request URL]: " + (!string.IsNullOrWhiteSpace(requestUrl) ? requestUrl : string.Empty) + " [SessionID]: " + SessionManager.SessionId + " [UserAgent]: " + BrowserManager.UserAgent,
                        LanguageCode = CultureManager.GetCurrentUiCultureCode(),
                        Browser = string.Format(CultureInfo.InvariantCulture, "{0} {1}", BrowserManager.BrowserName, BrowserManager.MajorVersion)
                    };
                    LoggingService.LogAppUsageEvent(userVisitLog);
                }
            }
        }

        /// <summary>
        /// Logs the user security event.
        /// </summary>
        /// <param name="eventType">Type of the event.</param>
        public static void LogUserSecurityEvent(int eventType)
        {
            var securityLog = new SecurityLogRequest
            {
                EventId = eventType,
                UserId = null
            };
            if (!string.IsNullOrWhiteSpace(CookieManager.Visitor))
            {
                var logOnData = CookieManager.GetLogOnUserCookieData;
                securityLog.UserId = logOnData.Item2 > 0 ? logOnData.Item2 : (int?)null;
            }
            LoggingService.LogSecurityEvent(securityLog);
        }

        /// <summary>
        /// Gets the verification flag.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns></returns>
        public static bool GetEmailVerificationStatus(int userId)
        {
            return UserSettingService.GetEmailVerificationStatus(userId);
        }

        /// <summary>
        /// Gets the common image path.
        /// </summary>
        /// <param name="imageName">Name of the image.</param>
        /// <returns></returns>
        public static string GetCommonImagePath(string imageName)
        {
            return WebsiteUrlManager.CommonImagePath + imageName;
        }

        /// <summary>
        /// Gets the common image relative path.
        /// </summary>
        /// <param name="imageName">Name of the image.</param>
        /// <returns></returns>
        public static string GetCommonImageRelativePath(string imageName)
        {
            return WebsiteUrlManager.CommonImageRelativePath + imageName;
        }

        /// <summary>
        /// Forces the sso log off.
        /// </summary>
        /// <returns>
        /// Returns String
        /// </returns>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static string ForceSsoLogOff()
        {
            if (!SessionManager.UserId.HasValue || !SessionManager.IsSsoLogOn.HasValue || !SessionManager.IsSsoLogOn.Value) return string.Empty;
            AuthenticationService.ForceLogOff(SessionManager.UserId.Value);
            CookieManager.AddUserLogOffWithValueY();
            SessionManager.Abandon();
            return string.Format(CultureInfo.InvariantCulture, "~/?{0}=1", GeneralQueryStringKey.HomeIgnoreAutoSso);
        }

        /// <summary>
        /// Checks the input validation.
        /// </summary>
        /// <param name="inputText">The input text.</param>
        /// <returns>
        /// Returns false, if validation fails; else true
        /// </returns>
        public static bool CheckInputValidation(string inputText)
        {
            var reInputValidation = new Regex(ConfigurationParameter.InputValidationRegex, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            return !reInputValidation.IsMatch(inputText.Trim());
        }

        /// <summary>
        /// Removes the unsafe characters.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>Returns string without unsafe characters</returns>
        public static string RemoveUnsafeCharacters(string value)
        {
            return !string.IsNullOrWhiteSpace(value)
                ? ConfigurationParameter.GetUnsafeCharacters().Aggregate(value, (current, character) => current.Replace(character, string.Empty))
                : string.Empty;
        }

        /// <summary>
        /// Sets the session after site selection.
        /// </summary>
        public static void SetSessionAfterSiteSelection()
        {
            var sessionDetail = UserSettingService.GetUserSessionDetailAfterSiteSelection(SessionManager.UserId ?? 0, SessionManager.CompanyId ?? 0);
            if (sessionDetail != null)
            {
                SessionManager.PrimaryThemeColor = sessionDetail.PrimaryThemeColor;
                SessionManager.SecondaryThemeColor = sessionDetail.SecondaryThemeColor;
                SessionManager.SecondaryThemeForeColor = sessionDetail.SecondaryThemeForeColor;
            }
        }

        /// <summary>
        /// Shows the capability message.
        /// </summary>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        public static bool ShowCapabilityMessage()
        {
            var isShow = false;
            if (BrowserManager.IsInternetExplorer && BrowserManager.MajorVersion < 10)
            {
                isShow = true;
            }
            else if (BrowserManager.IsFirefox && BrowserManager.MajorVersion < 4)
            {
                isShow = true;
            }
            else if (BrowserManager.IsSafari && BrowserManager.MajorVersion < 5 && !(BrowserManager.IsMobileDevice && BrowserManager.MajorVersion == 0))
            {
                isShow = true;
            }
            return isShow;
        }

        /// <summary>
        /// Allows the forgot and change password for sso user.
        /// </summary>
        /// <returns>
        /// Returns true if forgot and change password is allowed otherwise false
        /// </returns>
        public static bool AllowForgotAndChangePasswordForSsoUser()
        {
            return SessionManager.IsSsoLogOn.HasValue && SessionManager.IsSsoLogOn.Value && SessionManager.AllowPasswordGeneration.HasValue && SessionManager.AllowPasswordGeneration.Value && SessionManager.IsSsoPasswordGenerated.HasValue && SessionManager.IsSsoPasswordGenerated.Value && !(SessionManager.IsIgnoreSso.HasValue && SessionManager.IsIgnoreSso.Value);
        }

        /// <summary>
        /// Gets the name of the resource alert key.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns></returns>
        public static string GetResourceAlertKeyName(string key)
        {
            var keyName = string.Empty;
            if (string.Equals(key, AlertSearchInformation.SearchType, StringComparison.OrdinalIgnoreCase))
            {
                keyName = TextResources.SearchType;
            }
            else if (string.Equals(key, AlertSearchInformation.SearchFor, StringComparison.OrdinalIgnoreCase))
            {
                keyName = TextResources.SearchedOn;
            }
            else if (string.Equals(key, AlertSearchInformation.Filters, StringComparison.OrdinalIgnoreCase))
            {
                keyName = TextResources.Filters;
            }
            else if (string.Equals(key, AlertSearchInformation.SearchInTitles, StringComparison.OrdinalIgnoreCase))
            {
                keyName = TextResources.AlertPreviewAlertInfoSearchInTitles;
            }
            else if (string.Equals(key, AlertSearchInformation.Author, StringComparison.OrdinalIgnoreCase))
            {
                keyName = TextResources.Author;
            }
            else if (string.Equals(key, AlertSearchInformation.WithoutWords, StringComparison.OrdinalIgnoreCase))
            {
                keyName = TextResources.NotText;
            }
            else if (string.Equals(key, AlertSearchInformation.SearchOptions, StringComparison.OrdinalIgnoreCase))
            {
                keyName = TextResources.SearchOptions;
            }
            else if (string.Equals(key, AlertSearchInformation.Extended, StringComparison.OrdinalIgnoreCase))
            {
                keyName = TextResources.AlertPreviewAlertInfoExtended;
            }
            else if (string.Equals(key, AlertSearchInformation.Criteria, StringComparison.OrdinalIgnoreCase))
            {
                keyName = TextResources.AlertPreviewAlertInfoCriteria;
            }
            else if (string.Equals(key, AlertSearchInformation.Sources, StringComparison.OrdinalIgnoreCase))
            {
                keyName = TextResources.Sources;
            }
            else if (string.Equals(key, AlertSearchInformation.Dossier, StringComparison.OrdinalIgnoreCase))
            {
                keyName = TextResources.Dossier;
            }
            else if (string.Equals(key, AlertSearchInformation.MappedBy, StringComparison.OrdinalIgnoreCase))
            {
                keyName = TextResources.DossierResultAlertLinkedByUser;
            }
            return keyName;
        }

        /// <summary>
        /// Parses the company status.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <returns>
        /// Returns status of the company
        /// </returns>
        public static string ParseCompanyStatus(string status)
        {
            var keyName = string.Empty;
            switch (status)
            {
                case CompanyStatus.Valid:
                    keyName = TextResources.Valid;
                    break;
                case CompanyStatus.NotYetActive:
                    keyName = TextResources.NotYetActive;
                    break;
                case CompanyStatus.Expired:
                    keyName = TextResources.Expired;
                    break;
            }
            return keyName;
        }

        /// <summary>
        /// Gets the dossier type display text.
        /// </summary>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <param name="dossierDisplayText">The dossier display text.</param>
        /// <returns>
        /// Returns dossier type display text
        /// </returns>
        public static string GetDossierTypeDisplayText(string dossierType, string dossierDisplayText)
        {
            string displayText;
            switch (dossierType)
            {
                case DossierType.Collection:
                    if (string.Equals(dossierDisplayText, DossierDisplayText.Text, StringComparison.OrdinalIgnoreCase))
                    {
                        displayText = TextResources.Collection;
                    }
#pragma warning disable IDE0045 // Convert to conditional expression
                    else if (string.Equals(dossierDisplayText, DossierDisplayText.Empty, StringComparison.OrdinalIgnoreCase))
                    {
                        displayText = TextResources.Title;
                    }
                    else if (string.Equals(dossierDisplayText, DossierDisplayText.PlaceholderName, StringComparison.OrdinalIgnoreCase))
                    {
                        displayText = TextResources.SaveDocumentInDossierPlaceholderNewCollection;
                    }
                    else
                    {
                        displayText = string.Equals(dossierDisplayText, DossierDisplayText.PlaceholderNote, StringComparison.OrdinalIgnoreCase) ? TextResources.SaveDocumentInDossierPlaceholderNewCollectionNote : string.Empty;
                    }
#pragma warning restore IDE0045 // Convert to conditional expression
                    break;
                default:
                    if (string.Equals(dossierDisplayText, DossierDisplayText.Text, StringComparison.OrdinalIgnoreCase))
                    {
                        displayText = TextResources.Dossier;
                    }
#pragma warning disable IDE0045 // Convert to conditional expression
                    else if (string.Equals(dossierDisplayText, DossierDisplayText.Empty, StringComparison.OrdinalIgnoreCase))
                    {
                        displayText = TextResources.Title;
                    }
                    else if (string.Equals(dossierDisplayText, DossierDisplayText.PlaceholderName, StringComparison.OrdinalIgnoreCase))
                    {
                        displayText = TextResources.NewDossier;
                    }
                    else
                    {
                        displayText = string.Equals(dossierDisplayText, DossierDisplayText.PlaceholderNote, StringComparison.OrdinalIgnoreCase) ? TextResources.SaveDocumentInDossierPlaceholderNewDossierNote : string.Empty;
                    }
#pragma warning restore IDE0045 // Convert to conditional expression
                    break;
            }
            return displayText;
        }

        /// <summary>
        /// Determines whether is log visited document and source.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if is log visited document and source; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsLogVisitedDocumentAndSource()
        {
            return SessionManager.LogVisitedDocumentAndSource.HasValue && SessionManager.LogVisitedDocumentAndSource.Value;
        }

        /// <summary>
        /// Gets the tour count.
        /// </summary>
        /// <returns>
        /// Returns unvisited and new tours count.
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static int GetTourCount()
        {
            return WebsiteTours.GetCount(SessionManager.UserId ?? 0);
        }

        /// <summary>
        /// Gets the module URL.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Returns module url.
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        public static string GetModuleUrl(string code)
        {
            var url = string.Empty;
            if (code == WebsiteTourCode.MainPage || code == WebsiteTourCode.TourOverview || code == WebsiteTourCode.Search || code == WebsiteTourCode.PersonalHomepage || code == WebsiteTourCode.InfoPanel || code == WebsiteTourCode.AcademicBookshopBasic || code == WebsiteTourCode.JustiBot)
            {
                url = string.Concat(WebsiteUrlManager.WebsiteBaseAddress, "personalhome", "?tour=", code);
            }
            else if (code == WebsiteTourCode.AlertPage)
            {
                url = string.Concat(WebsiteUrlManager.WebsiteBaseAddress, "awareness", "?tour=", code);
            }
            else if (code == WebsiteTourCode.Newsletters || code == WebsiteTourCode.Dossiers)
            {
                url = string.Concat(WebsiteUrlManager.WebsiteBaseAddress, "dossiers", "?tour=", code);
            }
            else if (code == WebsiteTourCode.Sources)
            {
                url = string.Concat(WebsiteUrlManager.WebsiteBaseAddress, "sources", "?tour=", code);
            }
            else if (code == WebsiteTourCode.AdvancedSearch)
            {
                url = string.Concat(WebsiteUrlManager.WebsiteBaseAddress, "search/comprehensive", "?tour=", code);
            }
            else if (code == WebsiteTourCode.AcademicBookshop)
            {
                url = string.Concat(WebsiteUrlManager.WebsiteBaseAddress, "bookshop/order", "?tour=", code);
            }
            return url;
        }

        /// <summary>
        /// Determines whether more like this feature is enable.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if more like this feature is enable; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsEnableMoreLikeThis()
        {
            return SessionManager.UserId.HasValue && MoreLikeThis.IsEnable();
        }

        /// <summary>
        /// Determines whether Nps feedback campaigns is enable.
        /// </summary>
        /// <returns>
        /// <c>true</c> if Nps feedback campaigns is enable; otherwise, <c>false</c>.
        /// </returns>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static bool IsNpsFeedbackCampaignsEnable()
        {
            return SessionManager.IsEligibleForNpsFeedbackCampaign.HasValue && SessionManager.IsEligibleForNpsFeedbackCampaign.Value;
        }

        /// <summary>
        /// Gets the type of the subscription.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>Return subscription type with respect to code.</returns>
        public static string GetSubscriptionType(string code)
        {
            string subscriptionType;
            switch (code)
            {
                case NewsletterSubscriptionType.Month:
                    subscriptionType = TextResources.NewsletterRepeatAfterMonth;
                    break;
                case NewsletterSubscriptionType.TwoWeeks:
                    subscriptionType = TextResources.NewsletterRepeatAfterTwoWeeks;
                    break;
                case NewsletterSubscriptionType.Week:
                    subscriptionType = TextResources.NewsletterRepeatWeekly;
                    break;
                case NewsletterSubscriptionType.None:
                    subscriptionType = TextResources.NewsletterNeverRepeat;
                    break;
                case NewsletterSubscriptionType.Daily:
                    subscriptionType = TextResources.Daily;
                    break;
                default:
                    subscriptionType = string.Empty;
                    break;
            }
            return subscriptionType;
        }

        /// <summary>
        /// Sets the user eligible for nps feedback campaign.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static void SetUserEligibleForNpsFeedbackCampaign()
        {
            SessionManager.IsEligibleForNpsFeedbackCampaign = NpsFeedbackCampaignManager.IsEligibleForNpsFeedbackCampaign(SessionManager.UserId ?? 0);
        }

        /// <summary>
        /// Gets the company unique identifier.
        /// </summary>
        /// <returns>
        /// Returns uniqueid.
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static string GetCompanyUniqueId()
        {
            return CompanyManagementService.GetCompanyUniqueIdById(SessionManager.CompanyId ?? 0);
        }

        /// <summary>
        /// Gets the user unique identifier by identifier.
        /// </summary>
        /// <returns>
        /// Returns the user uniqueId.
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static string GetUserUniqueIdById()
        {
            return UserManagementService.GetUserUniqueIdById(SessionManager.UserId ?? 0);
        }

        /// <summary>
        /// Sets the user log off with value n.
        /// </summary>
        private static void SetUserLogOffWithValueN()
        {
            if (!string.IsNullOrWhiteSpace(CookieManager.UserLogOff))
            {
                CookieManager.AddUserLogOffWithValueN();
            }
        }

        /// <summary>
        /// Sets the cookie data.
        /// </summary>
        /// <param name="cookieDate">The cookie date.</param>
        /// <returns>
        /// Returns cookie data
        /// </returns>
        private static Tuple<bool, string, int, bool, string> SetCookieData(DateTime cookieDate)
        {
            var cookieData = GetDefaultCookieData();
            var currentSystemDate = DateTime.Now;
            //To prevent user to fail in auto login if it active more then session timeout time
            var isAlreadyLogin = SessionManager.UserId.HasValue;
            if (!string.IsNullOrWhiteSpace(CookieManager.Visitor))
            {
                var dateDiff = currentSystemDate - cookieDate;
                if (dateDiff.TotalMinutes < SessionManager.Timeout || isAlreadyLogin)
                {
                    SetUserLogOffWithValueN();
                    var loginUserCookieData = CookieManager.GetLogOnUserCookieData;
                    var email = loginUserCookieData.Item1;
                    var userId = loginUserCookieData.Item2;
                    if (userId > 0 && UserManagementService.IsValidUser(userId, email))
                    {
                        if (!isAlreadyLogin)
                        {
                            var dbUserId = UserManagementService.GetUserIdByEmail(email);
                            if (dbUserId != userId)
                            {
                                return cookieData;
                            }
                        }
                        cookieData = Tuple.Create(true, email, userId, string.Equals(CookieManager.SsoUser, "1"), CookieManager.AltUserId);
                    }
                }
                else
                {
                    SetUserLogOffWithValueN();
                }
            }
            return cookieData;
        }

        /// <summary>
        /// Gets the default cookie data.
        /// </summary>
        /// <returns>
        /// Returns default cookie data
        /// </returns>
        private static Tuple<bool, string, int, bool, string> GetDefaultCookieData()
        {
            return Tuple.Create(false, string.Empty, 0, false, string.Empty);
        }

        /// <summary>
        /// Determines whether specific company has an access of content api access rights page.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///  true indicate that specific company can include/exclude content api access rights.
        /// </returns>
        public static bool IsAllowAccessToContentApi(int companyId)
        {
            return CompanyManagementService.IsContentApiAccessEnable(companyId);
        }

        /// <summary>
        /// Fills the culture code drop down.
        /// </summary>
        /// <returns>
        /// Returns Language List
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "To prevent infinite recursive loop of error page.")]
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<SelectListItem> GetLanguages()
        {
            var listItems = new List<SelectListItem>();

            ICollection<LanguageDetail> languages;
            try
            {
                languages = LanguageService.GetLanguageList();
            }
            catch (Exception exception)
            {
                LogManager.LogException(exception, null);
                languages = new List<LanguageDetail> { new LanguageDetail { CultureCode = CultureCode.DutchNetherlands, Name = "Dutch (Netherlands)" } };
            }
            if (languages.HasItem())
            {
                listItems.AddRange(languages.Select(language => new SelectListItem
                {
                    Text = language.Name,
                    Value = language.CultureCode,
                    Selected = language.CultureCode.Equals(CookieManager.CultureCode)
                }));
            }
            return listItems;
        }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <returns>
        /// Returns the companies
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<SelectListItem> GetCompanies()
        {
            var companyData = CompanyManagementService.GetCompaniesByName(string.Empty, false, SessionManager.CompanyId ?? 0, true);
            var companies = new List<SelectListItem>();
            if (companyData.HasItem())
            {
                companies.AddRange(companyData.Select(item => new SelectListItem
                {
                    Text = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", item.CompanyName, item.CompanyType),
                    Value = item.CompanyId.ToString(CultureInfo.InvariantCulture)
                }));
            }
            return companies;
        }

        /// <summary>
        /// Gets the customer segment units.
        /// </summary>
        /// <param name="customerSegmentUnitList">The customer segment unit list.</param>
        /// <returns>
        /// Returns the customer segment unit list for selection option.
        /// </returns>
        public static ICollection<SelectListItem> GetCustomerSegmentUnits(ICollection<CustomerSegmentUnit> customerSegmentUnitList)
        {
            var customerSegments = new List<SelectListItem>();
            if (customerSegmentUnitList.HasItem())
            {
                var segments = customerSegmentUnitList.Select(x => new SelectListItem { Value = x.Id.ToString(CultureInfo.InvariantCulture), Text = x.Name }).ToList();
                customerSegments.AddRange(segments);
            }
            return customerSegments;
        }

        /// <summary>
        /// Gets the customer segments.
        /// </summary>
        /// <returns>
        /// Returns customer segments data
        /// </returns>
        public static ICollection<SelectListItem> GetCustomerSegments(ICollection<CustomerSegment> customerSegmentList)
        {
            var customerSegments = new List<SelectListItem>();
            if (customerSegmentList.HasItem())
            {
                var segments = customerSegmentList.Select(customerSegment => new SelectListItem { Value = customerSegment.Id.ToString(CultureInfo.InvariantCulture), Text = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", customerSegment.Name, customerSegment.CustomerSegmentUnitName) }).ToList();
                customerSegments.AddRange(segments);
            }
            return customerSegments;
        }

        /// <summary>
        /// Gets the account managers.
        /// </summary>
        /// <param name="accountManagerData">The account manager data.</param>
        /// <returns>Returns account manager data.</returns>
        public static ICollection<SelectListItem> GetAccountManagers(ICollection<string> accountManagerData)
        {
            var accountManagers = new List<SelectListItem>();
            if (accountManagerData.HasItem())
            {
                accountManagers.AddRange(accountManagerData.Select(item => new SelectListItem { Text = item, Value = item.ToString(CultureInfo.InvariantCulture) }));
            }
            return accountManagers;
        }

        /// <summary>
        /// Gets the source types.
        /// </summary>
        /// <param name="sourceTypeData">The source type data.</param>
        /// <returns>Returns source type data</returns>
        public static ICollection<SelectListItem> GetSourceTypes(ICollection<SourceTypeData> sourceTypeData)
        {
            var sourceTypes = new List<SelectListItem>();
            if (sourceTypeData.HasItem())
            {
                sourceTypes.AddRange(sourceTypeData.Select(item => new SelectListItem { Text = item.Text, Value = item.Type }));
            }
            return sourceTypes;
        }

        /// <summary>
        /// Generates the multiple session prevention token.
        /// </summary>
        /// <param name="ipAddress">The ip address.</param>
        /// <returns>Returns SHA512 hash</returns>
        public static string GenerateMultipleSessionPreventionToken(string ipAddress)
        {
            return CryptoServiceProvider.GetSHA512Hash(Guid.NewGuid().ToString() + BrowserManager.UserAgent + ipAddress);
        }

        /// <summary>
        /// Determines whether is enable display in application message.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if display in application message is enable; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsEnableDisplayInAppMessage()
        {
            return SessionManager.UserId.HasValue && DisplayInAppMessage.IsEnable();
        }

        /// <summary>
        /// Gets the in application messages.
        /// </summary>
        /// <returns>Return the in application messages.</returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static Dictionary<string, string> GetInAppMessages()
        {
            return WebContentService.GetWebContentByKeys(new List<string> { ContentKey.InAppMessage, ContentKey.InAppMessageUrlText });
        }

        /// <summary>
        /// Adds the multiple session prevention token.
        /// </summary>
        /// <param name="ipV4Addresses">The ip v4 addresses.</param>
        /// <param name="userId">The user identifier.</param>
        public static void AddMultipleSessionsPreventionToken(string ipV4Addresses, int userId)
        {
            if (userId > 0)
            {
                var token = GenerateMultipleSessionPreventionToken(ipV4Addresses);
                if (!string.IsNullOrWhiteSpace(token))
                {
                    var request = new MultipleSessionsPreventionTokenRequest { Hash = token, UserId = userId };
                    var status = UserManagementService.AddMultipleSessionsPreventionToken(request);
                    if (!string.IsNullOrWhiteSpace(status) && string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        CookieManager.AddMultipleSessionsToken(token);
                    }
                }
            }
        }

        /// <summary>
        /// Determines whether multiple session is contain valid token or not.
        /// </summary>
        /// <returns>
        /// Returns true instance is a valid token otherwise invalid.
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", MessageId = "System.String.Format(System.String,System.Object,System.Object,System.Object)")]
        public static bool IsValidMultipleSessionsToken()
        {
            if (SessionManager.RestrictMultipleLogOnSessions && SessionManager.UserId.HasValue)
            {
                var token = UserManagementService.GetMultipleSessionsPreventionToken(SessionManager.UserId ?? 0);
                if (!string.IsNullOrWhiteSpace(CookieManager.MultipleSessionsToken) && !string.Equals(token, CookieManager.MultipleSessionsToken, StringComparison.OrdinalIgnoreCase))
                {
                    ApplicationLogManager.Logger.Warn($"[UserId]: {SessionManager.UserId}, [Multi-Session CookieToken]: {CookieManager.MultipleSessionsToken ?? string.Empty}, [Multi-Session token]: {token ?? string.Empty} forcefully logout. Multi-Session Cookie token not match with multi session token.");
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Gets the language.
        /// </summary>
        /// <returns>
        /// Return list of the language detail
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<LanguageDetail> GetLanguage()
        {
            return LanguageService.GetLanguageList();
        }

        /// <summary>
        /// Determines whether is university user.
        /// </summary>
        /// <returns>
        /// Returns true if is university user; otherwise, false.
        /// </returns>
        public static bool IsUniversityUser()
        {
            return !string.IsNullOrWhiteSpace(SessionManager.CompanyType) && string.Equals(SessionManager.CompanyType, CompanyType.University, StringComparison.OrdinalIgnoreCase) && SessionManager.UserId.HasValue;
        }

        /// <summary>
        /// Gets the basket item count.
        /// </summary>
        /// <returns>Returns basket item count</returns>
        public static int GetBasketItemCount(bool reset)
        {
            if (!SessionManager.CartItemCount.HasValue || reset)
            {
                var itemCount = BasketServiceProxy.GetBasketItemCount(SessionManager.UserId ?? 0);
                SessionManager.CartItemCount = itemCount;
            }
            return SessionManager.CartItemCount ?? 0;
        }

        /// <summary>
        /// Gets the date validation message.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>
        /// Returns validation message string
        /// </returns>
        public static string GetDateValidationMessage(DateTime startDate, DateTime endDate)
        {
            var validationMessage = string.Empty;
            if (startDate == DateTime.MinValue || endDate == DateTime.MinValue)
            {
                validationMessage = TextResources.IncorrectDateErrorMessage;
            }
            else if (startDate > DateTime.Today.Date || endDate > DateTime.Today.Date)
            {
                validationMessage = TextResources.ReportDateNotValidMessage;
            }
            else if (startDate > endDate)
            {
                validationMessage = TextResources.ReportDateDifferenceMessage;
            }
            else
            {
                const int maxTimePeriodLimit = ConfigurationParameter.MaxDaysForReportExport;
                var timeDifference = (endDate - startDate).TotalDays;
                if (timeDifference > maxTimePeriodLimit)
                {
                    validationMessage = TextResources.SearchReportMaximumDateMessage;
                }
            }
            return validationMessage;
        }

        /// <summary>
        /// Gets the date validation message.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>
        /// Returns validation message string
        /// </returns>

        public static string GetDateValidationMessage(string startDate, string endDate)
        {
            if (string.IsNullOrWhiteSpace(startDate) || string.IsNullOrWhiteSpace(endDate) || !IsValidDate(startDate) || !IsValidDate(endDate))
            {
                return TextResources.IncorrectDateErrorMessage;
            }
            var startDateValue = DateTime.ParseExact(startDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            var endDateValue = DateTime.ParseExact(endDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            return GetDateValidationMessage(startDateValue, endDateValue);
        }

        /// <summary>
        /// Determines whether it is valid date for the specified date value.
        /// </summary>
        /// <param name="dateValue">The date value.</param>
        /// <returns>
        /// True, if it is valid date for the specified date value; otherwise false.
        /// </returns>
        private static bool IsValidDate(string dateValue)
        {
            return DateTime.TryParseExact(dateValue, DateFormat.InputDateFormat, null, DateTimeStyles.None, out _);
        }

        /// <summary>
        /// Removes the cache.
        /// </summary>
        public static void RemoveMultipleSessionsTokenCache()
        {
            if (SessionManager.RestrictMultipleLogOnSessions && SessionManager.UserId.HasValue)
            {
                UserManagementService.RemoveMultipleSessionsTokenCache(SessionManager.UserId ?? 0);
            }
        }

        /// <summary>
        /// Determines whether citation extraction feature is enable or not.
        /// </summary>
        /// <returns>
        /// true instance means citation extraction is enable to user's otherwise not.
        /// </returns>
        public static bool IsEnableCitationExtraction()
        {
            return SessionManager.UserId.HasValue && CitationExtraction.IsEnable();
        }

        /// <summary>
        /// Gets the NPS usage type sanitized.
        /// </summary>
        /// <param name="npsUsageType">Type of the NPS usage.</param>
        /// <returns>
        /// Returns the nps usage type.
        /// </returns>
        public static string GetNpsUsageTypeSanitized(string npsUsageType)
        {
            if (!string.IsNullOrWhiteSpace(npsUsageType))
            {
                var validUsageTypes = new List<string> { NpsUsageType.First, NpsUsageType.Mature, NpsUsageType.Intermediate };
                if (validUsageTypes.Exists(x => string.Equals(x, npsUsageType.ToUpper(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase)))
                {
                    return npsUsageType.ToUpper(CultureInfo.InvariantCulture);
                }
            }
            return null;
        }

        /// <summary>
        /// Determines whether alumni company feature is enable.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if alumni company feature is enable; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsEnableAlumniCompanyFeature()
        {
            return SessionManager.UserId.HasValue && AlumniCompanyFeature.IsEnable();
        }

        /// <summary>
        /// Determines whether feature is enable or not.
        /// </summary>
        /// <returns>
        ///  true indicate that feature is enable otherwise not.
        /// </returns>
        public static bool IsEnableThumbnailOnDossierResultPage()
        {
            return SessionManager.UserId.HasValue && ThumbnailOnDossierResultPage.IsEnable();
        }

        /// <summary>
        /// Determines whether it is alumni company user.
        /// </summary>
        /// <returns>
        /// True, if it is alumni company user; Otherwise, False.
        /// </returns>
        public static bool IsAlumniCompanyUser()
        {
            return !string.IsNullOrWhiteSpace(SessionManager.CompanyType) && string.Equals(SessionManager.CompanyType, CompanyType.Alumni, StringComparison.OrdinalIgnoreCase) && SessionManager.UserId.HasValue;
        }

        /// <summary>
        /// Determines whether allow publisher to include book in academic bookshop for the specified company.
        /// </summary>
        /// <returns>
        /// Returns true if allow publisher to include book in academic bookshop; otherwise, false.
        /// </returns>
        public static bool IsAllowPublisherToIncludeBookInAcademicBookshop()
        {
            return CompanyManagementService.IsAllowPublisherToIncludeBookInAcademicBookshop(SessionManager.CompanyId ?? 0);
        }

        /// <summary>
        /// Determines whether is valid email address.
        /// </summary>
        /// <param name="emailAddresses">The email address.</param>
        /// <returns>
        /// Returns true instance if is valid email address, otherwise invalid.
        /// </returns>
        public static bool IsValidEmailAddress(string emailAddresses)
        {
            var regexMail = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
            if (!string.IsNullOrWhiteSpace(emailAddresses))
            {
                var splittedArray = emailAddresses.Split(EmailAddressSeparators, StringSplitOptions.RemoveEmptyEntries);
                if (splittedArray.Length > 0)
                {
                    foreach (var email in splittedArray)
                    {
                        if (!regexMail.IsMatch(email))
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Determines whether show document highlighted annotation feature enabled.
        /// </summary>
        /// <returns>
        /// True if is show document highlighted annotation feature enabled otherwise, false.
        /// </returns>
        public static bool IsShowDocumentHighlightedAnnotationFeatureEnabled()
        {
            return SessionManager.UserId.HasValue && ShowDocumentHighlightedAnnotation.IsEnable();
        }

        /// <summary>
        /// Determines whether law document open preference is enabled or not.
        /// </summary>
        /// <returns>
        /// true if law document open preference is enabled otherwise,false.
        /// </returns>
        public static bool IsEnableLawDocumentOpenPreference()
        {
            return SessionManager.UserId.HasValue && LawDocumentOpenPreference.IsEnable();
        }

        /// <summary>
        /// Determines whether is enable justi bot feature.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if is enable justi bot feature; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsEnableJustiBotFeature()
        {
            return SessionManager.UserId.HasValue && JustiBot.IsEnable();
        }

        /// <summary>
        /// Determines status of jurisprudence document open preference.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if jurisprudence document open preference feature is enabled; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsEnableJurisprudenceDocumentOpenPreference()
        {
            return SessionManager.UserId.HasValue && JurisprudenceDocumentOpenPreference.IsEnable();
        }

        /// <summary>
        /// Determines whether is enable enhanced jurisprudence viewer feature.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if enhanced jurisprudence viewer feature is enabled; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsEnableEnhancedJurisprudenceViewerFeature()
        {
            return SessionManager.UserId.HasValue && EnhancedJurisprudenceViewer.IsEnable();
        }

        /// <summary>
        /// Determines whether is enable InView label change feature.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if InView label change feature is enabled; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsEnableInViewLabelChangeFeature()
        {
            return SessionManager.UserId.HasValue && InViewLabelChangeFeature.IsEnable();
        }

        #endregion
    }
}