using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Sso;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Net;
using LI.Core.Security;
using LI.Core.Security.Cryptography;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.User;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.Extension;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Security;
using LI.Web.Model;
using LI.Web.ViewModel;
using Newtonsoft.Json;
using opentoken;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Controllers.PublicPage
{
    /// <summary>
    /// Home controller class
    /// </summary>
    [AllowAnonymous]
    public class HomeController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The authentication service
        /// </summary>
        private IAuthenticationServiceProxy _authenticationService;

        /// <summary>
        /// The user setting service
        /// </summary>
        private IUserSettingServiceProxy _userSettingService;

        /// <summary>
        /// The _error constant for saml data
        /// </summary>
        private const string UserSamlDataError = "ERROR";

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        /// <summary>
        /// The user management service
        /// </summary>
        private IUserManagementServiceProxy _userManagementService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the start page URL.
        /// </summary>
        /// <value>
        /// The start page URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string StartPageUrl
        {
            get { return "~/personalhome"; }
        }

        /// <summary>
        /// Gets or sets the authentication service.
        /// </summary>
        /// <value>
        /// The authentication service.
        /// </value>
        public IAuthenticationServiceProxy AuthenticationService
        {
            get { return _authenticationService ?? (_authenticationService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAuthenticationServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _authenticationService = value; }
        }

        /// <summary>
        /// Gets or sets the user setting service.
        /// </summary>
        /// <value>
        /// The user setting service.
        /// </value>
        public IUserSettingServiceProxy UserSettingService
        {
            get { return _userSettingService ?? (_userSettingService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserSettingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _userSettingService = value; }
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
        /// Gets or sets the user management service.
        /// </summary>
        /// <value>
        /// The user management service.
        /// </value>
        public IUserManagementServiceProxy UserManagementService
        {
            get { return _userManagementService ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IUserManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = CultureManager.GetCurrentUiCultureCode() }); }
            set { _userManagementService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Login page default action, This action load default login view, recognize sso and auto login
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return home page view
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Logout"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "sso"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public ActionResult Index(HomepageRequest request)
        {
            ActionResult homeActionResult = null;
            if (!string.IsNullOrWhiteSpace(request.ReturnUrl))
            {
                request.ReturnUrl = OpenRedirectValidator.ParseUrl(Request, request.ReturnUrl);
            }
            if (!SessionFixationValidator.IsSessionFixationMechanismSet(HttpContext))
            {
                if (SessionFixationValidator.IsSessionFixationCookieSet(HttpContext) && Request.Url != null)
                {
                    SessionManager.Abandon();
                    homeActionResult = Redirect(WebsiteUrlManager.GetHttpsUrl(Request.Url.AbsoluteUri));
                }
                SessionFixationValidator.SetToken(HttpContext);
            }
            if (homeActionResult == null)
            {
                var logonDetail = new LogOnViewModel();
                var isForceSsoLogout = false;
                var redirectReturnUrl = string.Empty;
                if (!string.IsNullOrWhiteSpace(request.ForceSsoLogOff) && request.ForceSsoLogOff.IsEqualWithoutCase("1"))
                {
                    redirectReturnUrl = CommonFunction.ForceSsoLogOff();
                    if (!string.IsNullOrWhiteSpace(redirectReturnUrl))
                    {
                        isForceSsoLogout = true;
                    }
                }
                if (isForceSsoLogout)
                {
                    homeActionResult = Redirect(redirectReturnUrl);
                }
                else
                {
                    var homeModel = new HomeViewModel { LogOn = logonDetail, ReturnUrl = request.ReturnUrl };
                    if (!string.IsNullOrWhiteSpace(request.SsoEmail))
                    {
                        homeModel.LogOn.SsoEmail = request.SsoEmail;
                    }
                    var logOffStuffData = ProcessLogOffStuff(request.LogOff, request.ReturnUrl);
                    var isExitFromProcess = logOffStuffData.Item3;
                    homeActionResult = isExitFromProcess ? GetHomeView(homeModel) : CheckActionResult(homeModel, logOffStuffData, request);
                }
            }
            return homeActionResult;
        }

        /// <summary>
        /// Login action handling. This action validate credential and execute login process
        /// </summary>
        /// <param name="homeViewModel">Home view model.</param>
        /// <returns>
        /// Return view as per login action result.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(HomeViewModel homeViewModel)
        {
            ActionResult homeActionResult;
            if (!SessionFixationValidator.IsValidToken(HttpContext))
            {
                SessionManager.Abandon();
                homeActionResult = Redirect("~/");
            }
            else
            {
                homeActionResult = DoAuthentication(homeViewModel);
            }
            return homeActionResult;
        }

        /// <summary>
        /// Loads the site selection dialog.
        /// </summary>
        /// <param name="siteSelectionModelJson">The site selection model json.</param>
        /// <returns>
        /// Returns site selection dialog  view
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadSiteSelectionDialog(string siteSelectionModelJson)
        {
            var siteSelection = new SiteSelectionViewModel();
            if (!string.IsNullOrWhiteSpace(siteSelectionModelJson))
            {
                var siteSelectionModel = JsonConvert.DeserializeObject<SiteSelection>(CryptoServiceProvider.DecryptAES(siteSelectionModelJson));
                siteSelection.SubSiteSelectionJson = siteSelectionModelJson;
                ViewBag.SubSites = UserSettingService.GetAccessibleSubSites(siteSelectionModel.UserId);
                if (siteSelectionModel.ShowNoAccessMessage)
                {
                    siteSelection.PublicActionMessage = new PublicActionMessageViewModel
                    {
                        MessageMain = TextResources.SiteSelectionInvalidSiteAccess,
                        MessageSub = string.Empty,
                        MessageType = MessageType.Error
                    };
                }
            }
            siteSelection.SelectedSubSite = LI.Core.Common.Constants.SubSiteCode.DefaultSubSiteCode;
            return View("SiteSelection", siteSelection);
        }

        /// <summary>
        /// Handle sites selection action
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>Redirect user to next page as per user type.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SiteSelection(SiteSelectionViewModel model)
        {
            ActionResult siteSelectionActionResult;
            if (ModelState.IsValid)
            {
                var siteSelection = System.Web.Helpers.Json.Decode<SiteSelection>(CryptoServiceProvider.DecryptAES(model.SubSiteSelectionJson));
                var userDetails = Mapper.Map<SiteSelection, AppUser>(siteSelection);
                var accessibleSubSites = UserSettingService.GetAccessibleSubSites(userDetails.UserId);
                var isValidSiteCode = accessibleSubSites != null && accessibleSubSites.Select(x => x.Code).Contains(model.SelectedSubSite);
                SetSessionAfterLogOn(userDetails, !isValidSiteCode && accessibleSubSites != null ? accessibleSubSites[0].Code : model.SelectedSubSite);
                if (!string.IsNullOrWhiteSpace(siteSelection.UserStatus) && siteSelection.UserStatus.IsEqualWithoutCase(UserStatusCode.Released))
                {
                    if (siteSelection.IsSsoLogOn && siteSelection.UseAlternativeUserId)
                    {
                        //User has not accepted terms/conditions yet
                        if (Request.Url != null && Request.Url.ToString().IndexOf("?", StringComparison.Ordinal) > -1)
                        {
                            var qryString = Request.Url.ToString().Substring(Request.Url.ToString().IndexOf("?", StringComparison.Ordinal) + 1);
                            siteSelectionActionResult = Json(Core.Results.LightBoxResult.GetResult(true, true, false, Url.Content(string.Format(CultureInfo.InvariantCulture, "~/UserInformation?{0}=0&{1}={2}&{3}", GeneralQueryStringKey.UniversityDetailCreate, GeneralQueryStringKey.UniversityDetailShouldUseAlternativeUserId, siteSelection.UseAlternativeUserId, qryString))), ContentType.ApplicationJson, Encoding.UTF8);
                        }
                        else
                        {
                            siteSelectionActionResult = Json(Core.Results.LightBoxResult.GetResult(true, true, false, Url.Content(string.Format(CultureInfo.InvariantCulture, "~/UserInformation?{0}=0&{1}={2}", GeneralQueryStringKey.UniversityDetailCreate, GeneralQueryStringKey.UniversityDetailShouldUseAlternativeUserId, siteSelection.UseAlternativeUserId))), ContentType.ApplicationJson, Encoding.UTF8);
                        }
                    }
                    else
                    {
                        var queryStringList = new Dictionary<string, string> { { GeneralQueryStringKey.ChangePasswordNewUser, siteSelection.IsFirstTimeLogOn ? CommonConstants.ConstantsYes : CommonConstants.ConstantsNo } };
                        siteSelectionActionResult = Json(Core.Results.LightBoxResult.GetResult(true, true, false, Url.Content(string.Concat("~/ChangePassword?", QueryStringValidator.GetQueryStringWithChecksum(queryStringList)))), ContentType.ApplicationJson, Encoding.UTF8);
                    }
                }
                else
                {
                    siteSelectionActionResult = Json(Core.Results.LightBoxResult.GetResult(true, true, false, RedirectAfterLogOn(siteSelection.ReturnUrl)), ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            else
            {
                siteSelectionActionResult = View(model);
            }
            return siteSelectionActionResult;
        }

        /// <summary>
        /// Loads the browser compatibility warning dialog.
        /// </summary>
        /// <returns>
        /// Returns BrowserCompatibilityWarning dialog
        /// </returns>
        public ActionResult LoadBrowserCompatibilityWarningDialog()
        {
            ViewBag.BrowserCompatibilityWarning = TextResources.HomeBrowserCompatibilityWarningMessage;
            return View("BrowserCompatibilityWarning");
        }

        /// <summary>
        /// Sends the account validation mail.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendAccountValidationMail(string email)
        {
            if (!string.IsNullOrWhiteSpace(email))
            {
                var request = new AccountValidationMailRequest { Email = CryptoServiceProvider.DecryptAES(email), EmailTemplateData = new LI.Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder }, AccountValidationLink = string.Concat(WebsiteUrlManager.WebsiteBaseAddress, "AccountValidation") };
                var status = UserSettingService.SendAccountValidationMail(request);
                if (!string.IsNullOrWhiteSpace(status) && string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(Core.Results.LightBoxResult.GetResult(true, false, false, TextResources.SsoAccountValidationMailSent), ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return Json(Core.Results.LightBoxResult.GetResult(false, false, false, TextResources.InvalidQueryStringMain), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Sets the culture code.
        /// </summary>
        /// <param name="cultureCode">The culture code.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        public void SetCultureCode(string cultureCode)
        {
            if (CultureHelper.IsValidCultureCode(cultureCode))
            {
                CookieManager.AddCultureCode(cultureCode);
            }
        }

        /// <summary>
        /// Ssoes the login.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public ActionResult SsoLogin(string code)
        {
            return Redirect(string.Format(CultureInfo.InvariantCulture, "~/?{0}={1}", GeneralQueryStringKey.Sso, code.ToUrlEncode()));
        }

        #endregion

        #region Common Function

        /// <summary>
        /// Function to work on log off stuff as per logoff status.
        /// </summary>
        /// <param name="logOff">The logOff querystring.</param>
        /// <param name="returnUrl">The return URL.</param>
        /// <returns>
        /// Returns Tuple of bool of SsoSessionTimeout, DeepLinkLogoffValue, ExitFromProcess
        /// </returns>
        private static Tuple<bool, bool, bool> ProcessLogOffStuff(string logOff, string returnUrl)
        {
            var isSsoSessionTimeout = false;
            var isDeepLinkLogoffValue = false;
            var isExitFromProcess = false;
            var processData = Tuple.Create(false, false, false);
            if (!SessionManager.UserId.HasValue && !string.IsNullOrWhiteSpace(logOff) && (logOff.IsEqualWithoutCase(LogOffType.LogOffAction) || logOff.IsEqualWithoutCase(LogOffType.HomeInLogOffMode) || logOff.IsEqualWithoutCase(LogOffType.SessionTimeout) || logOff.IsEqualWithoutCase(LogOffType.ForceLogOff)))
            {
                //Y = When user click logoff button
                //S = When user logoff due to session timeout
                //H = When user click Home link in logoff mode
                //F = When user force logoff due login in another PC
                if (!logOff.IsEqualWithoutCase(LogOffType.ForceLogOff) && !string.IsNullOrWhiteSpace(CookieManager.SsoUser) && CookieManager.SsoUser.IsEqualWithoutCase("1"))
                {
                    isSsoSessionTimeout = true;
                }
                if (!isSsoSessionTimeout)
                {
                    if (logOff.IsEqualWithoutCase(LogOffType.SessionTimeout))
                    {
                        isDeepLinkLogoffValue = string.IsNullOrWhiteSpace(returnUrl);
                    }
                    else
                    {
                        isExitFromProcess = true;
                    }
                }
                processData = Tuple.Create(isSsoSessionTimeout, isDeepLinkLogoffValue, isExitFromProcess);
            }
            return processData;
        }

        /// <summary>
        /// Function to authorize by email for sso users .
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <param name="ssoAuthenticationResult">The sso authentication result.</param>
        /// <param name="homeView">The home view.</param>
        /// <returns>
        /// Returns the URL
        /// </returns>
        private string SingleSignOnAuthorizationByEmail(string emailAddress, SsoAuthenticationResult ssoAuthenticationResult, HomeViewModel homeView)
        {
            var ssoAuthorization = ssoAuthenticationResult ?? AuthenticationService.SsoAuthenticationByEmailAddress(emailAddress);
            return ParseSsoAuthorizationResult(homeView, ssoAuthorization);
        }

        /// <summary>
        /// Singles the sign on authorization by code.
        /// </summary>
        /// <param name="ssoCode">The sso code.</param>
        /// <param name="homeView">The home view.</param>
        /// <returns>
        /// Returns the URL
        /// </returns>
        private string SingleSignOnAuthorizationByCode(string ssoCode, HomeViewModel homeView)
        {
            var ssoAuthorization = AuthenticationService.SsoAuthenticationByUrlCode(ssoCode);
            return ParseSsoAuthorizationResult(homeView, ssoAuthorization);
        }

        /// <summary>
        /// Parses the sso authorization result.
        /// </summary>
        /// <param name="homeView">The home view.</param>
        /// <param name="ssoAuthorization">The sso authorization.</param>
        /// <returns>
        /// Returns the URL
        /// </returns>
        private string ParseSsoAuthorizationResult(HomeViewModel homeView, SsoAuthenticationResult ssoAuthorization)
        {
            var returnUrl = string.Empty;
            if (ssoAuthorization == null || !ssoAuthorization.IsStartSso || ssoAuthorization.CompanyId <= 0 || !string.Equals(ssoAuthorization.SubscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase)) return returnUrl;
            var request = new StartSsoRequest
            {
                PartnerIdPid = ssoAuthorization.PartnerIdPid,
                ServerDetailType = ssoAuthorization.ServerDetailType,
                FullSsoUrl = ssoAuthorization.FullSsoUrl,
                HomeView = homeView
            };
            return ssoAuthorization.IsSsoStatusLive ? StartSsoRequest(request) : returnUrl;
        }

        /// <summary>
        /// Function for Automatic authentication and do auto login for successful authentication.
        /// </summary>
        /// <param name="autoLogOnAuthenticationRequest">The automatic log on authentication request.</param>
        /// <param name="homeView">The home view.</param>
        /// <returns>
        /// Returns the return url as string
        /// </returns>
        private string AutoLogOnAuthentication(AutoLogOnAuthenticationRequest autoLogOnAuthenticationRequest, HomeViewModel homeView)
        {
            var authenticationResponse = AuthenticationService.AuthenticateAutoLogOn(autoLogOnAuthenticationRequest);
            if (authenticationResponse == null || !authenticationResponse.IsValid)
            {
                CookieManager.AddUserLogOffWithValueY();
                if (authenticationResponse != null && authenticationResponse.IsRedirect && authenticationResponse.Status.IsEqualWithoutCase(ResponseStatus.Redirect))
                {
                    return "~/";
                }
                CookieManager.AddLIRememberMe(0, string.Empty, DateTime.Now, string.Empty);
                return string.Empty;
            }

            var authenticationRequest = new AutoLogOnRequest
            {
                IsSyncRequired = false,
                Subject = string.Empty,
                FullName = string.Empty,
                Department = string.Empty,
                Telephone = string.Empty,
                IsSsoLogOn = authenticationResponse.IsSsoLogOn.HasValue && authenticationResponse.IsSsoLogOn.Value,
                IsInOffice = authenticationResponse.IsInOffice,
                IsLogOnCookieBased = true,
                IsUniversityCompany = authenticationResponse.IsUniversityCompany.HasValue && authenticationResponse.IsUniversityCompany.Value,
                FunctionArea = string.Empty,
                UserId = autoLogOnAuthenticationRequest.UserId,
                EmailAddress = authenticationResponse.Email,
                UpdateLogOnCount = true
            };
            if (homeView.LogOn.UseAlternativeUserId)
            {
                authenticationRequest.UseAlternativeUserId = homeView.LogOn.UseAlternativeUserId;
                authenticationRequest.AlternativeUserId = homeView.LogOn.AlternativeUserId;
            }
            return DoAutoLogOn(homeView, authenticationRequest);
        }

        /// <summary>
        /// Function to authenticate user.
        /// </summary>
        /// <param name="homeView">The home view.</param>
        /// <returns>
        /// Returns the return url as string 
        /// </returns>
        private string UserAuthenticationProcess(HomeViewModel homeView)
        {
            var returnUrl = string.Empty;
            var emailAddress = string.Empty;
            var password = string.Empty;
            var redirectUrl = string.Empty;
            var useAlternativeUserId = false;
            var rememberMe = false;
            var rememberMyEmail = false;
            if (homeView != null)
            {
                redirectUrl = homeView.ReturnUrl;
                if (homeView.LogOn != null)
                {
                    emailAddress = homeView.LogOn.UserName;
                    password = homeView.LogOn.Password;
                    useAlternativeUserId = homeView.LogOn.UseAlternativeUserId;
                    rememberMe = homeView.LogOn.RememberMe;
                    rememberMyEmail = homeView.LogOn.RememberMyEmail;
                }
            }
            var authenticationResponse = AuthenticationService.Authenticate(new AuthenticationRequest
            {
                EmailAddress = emailAddress,
                Password = password ?? string.Empty,
                SelfServiceLink = string.Concat(WebsiteUrlManager.WebsiteBaseAddress, "ConfirmRegistration"),
                UnblockUserLink = string.Concat(WebsiteUrlManager.WebsiteBaseAddress, "UnblockAccount"),
                EmailTemplateData = new LI.Model.BusinessModel.General.EmailTemplate
                {
                    GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
                },
                UpdateLogOnCount = true
            });
            if (authenticationResponse == null) return returnUrl;
            if (authenticationResponse.IsValid)
            {
                if (authenticationResponse.IsSsoAuthorizationByEmail && authenticationResponse.SsoAuthenticationResult != null)
                {
                    returnUrl = SingleSignOnAuthorizationByEmail(emailAddress, authenticationResponse.SsoAuthenticationResult, homeView);
                    if (!string.IsNullOrWhiteSpace(returnUrl))
                    {
                        return returnUrl;
                    }
                }
                SessionManager.UserEmailAddress = emailAddress;
                SetCookiesAfterSuccessfulLogOn(authenticationResponse.AuthenticateUser.Email, authenticationResponse.AuthenticateUser.UserId, false, homeView, false);
                if (authenticationResponse.IsSiteSelection)
                {
                    if (homeView != null)
                    {
                        var siteSelection = new SiteSelection
                        {
                            ShowNoAccessMessage = !authenticationResponse.HasAccessOnSubSite,
                            UserId = authenticationResponse.AuthenticateUser.UserId,
                            FullName = authenticationResponse.AuthenticateUser.FullName,
                            EmailAddress = authenticationResponse.AuthenticateUser.Email,
                            UserStatus = authenticationResponse.AuthenticateUser.UserStatus,
                            Department = authenticationResponse.AuthenticateUser.Department,
                            FunctionArea = authenticationResponse.AuthenticateUser.FunctionArea,
                            IsUniversity = false,
                            UseAlternativeUserId = useAlternativeUserId,
                            IsSsoLogOn = false,
                            IsFirstTimeLogOn = authenticationResponse.Status.IsEqualWithoutCase(ResponseStatus.Unblocked) && authenticationResponse.IsFirstTimeLogOn,
                            IsRememberMe = rememberMe,
                            ReturnUrl = homeView.ReturnUrl,
                            IsRememberMyEmail = rememberMyEmail
                        };
                        homeView.SiteSelection = new SiteSelectionViewModel
                        {
                            SubSiteSelection = siteSelection,
                        };
                    }
                }
                else
                {
                    if (authenticationResponse.Status.IsEqualWithoutCase(ResponseStatus.Unblocked) || authenticationResponse.Status.IsEqualWithoutCase(ResponseStatus.Valid))
                    {
                        SetSessionAfterLogOn(authenticationResponse.AuthenticateUser, authenticationResponse.SiteCode);
                        if (authenticationResponse.Status.IsEqualWithoutCase(ResponseStatus.Unblocked))
                        {
                            var queryStringList = new Dictionary<string, string> { { GeneralQueryStringKey.ChangePasswordNewUser, authenticationResponse.IsFirstTimeLogOn ? CommonConstants.ConstantsYes : CommonConstants.ConstantsNo } };
                            return string.Concat("~/ChangePassword?", QueryStringValidator.GetQueryStringWithChecksum(queryStringList));
                        }
                        returnUrl = RedirectAfterLogOn(redirectUrl);
                        if (!string.IsNullOrWhiteSpace(returnUrl))
                        {
                            return returnUrl;
                        }
                    }
                }
            }
            else
            {
                ProcessNotValidStatuses(authenticationResponse.Status, authenticationResponse.IsBypassSso);
            }
            return returnUrl;
        }

        /// <summary>
        /// Function to do the automatic log on.
        /// </summary>
        /// <param name="homeView">The home view.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the return url as string
        /// </returns>
        private string DoAutoLogOn(HomeViewModel homeView, AutoLogOnRequest request)
        {
            return AutoLogOnProcess(request, homeView);
        }

        /// <summary>
        /// Function for Auto log on process.
        /// </summary>
        /// <param name="authenticationRequestData">The authentication request data.</param>
        /// <param name="homeView">The home view.</param>
        /// <returns>
        /// Returns the return url as string 
        /// </returns>
        private string AutoLogOnProcess(AutoLogOnRequest authenticationRequestData, HomeViewModel homeView)
        {
            var returnUrl = string.Empty;
            var authenticationResponse = AuthenticationService.ProcessAutoLogOn(authenticationRequestData);
            if (authenticationResponse == null) return returnUrl;
            if (authenticationResponse.IsValid)
            {
                if (authenticationRequestData.IsSsoLogOn)
                {
                    SessionManager.IsSsoLogOn = true;
                }
                SetCookiesAfterSuccessfulLogOn(authenticationResponse.AuthenticateUser.Email, authenticationResponse.AuthenticateUser.UserId, authenticationRequestData.IsSsoLogOn, homeView, true);
                if (authenticationResponse.IsSiteSelection)
                {
                    if (homeView != null)
                    {
                        var siteSelection = new SiteSelection
                        {
                            ShowNoAccessMessage = !authenticationResponse.HasAccessOnSubSite,
                            UserId = authenticationResponse.AuthenticateUser.UserId,
                            FullName = authenticationResponse.AuthenticateUser.FullName,
                            EmailAddress = authenticationResponse.AuthenticateUser.Email,
                            UserStatus = authenticationResponse.AuthenticateUser.UserStatus,
                            Department = authenticationResponse.AuthenticateUser.Department,
                            FunctionArea = authenticationResponse.AuthenticateUser.FunctionArea,
                            IsSsoPasswordGenerated = authenticationResponse.AuthenticateUser.IsSsoPasswordGenerated,
                            IsUniversity = authenticationRequestData.IsUniversityCompany,
                            UseAlternativeUserId = homeView.LogOn.UseAlternativeUserId,
                            IsSsoLogOn = authenticationRequestData.IsSsoLogOn,
                            SsoPasswordGeneration = authenticationResponse.SsoPasswordGeneration,
                            IsAllowUserLevelPasswordGeneration = authenticationResponse.IsAllowUserLevelPasswordGeneration,
                            IsFirstTimeLogOn = false,
                            IsRememberMe = homeView.LogOn.RememberMe,
                            ReturnUrl = homeView.ReturnUrl
                        };
                        homeView.SiteSelection = new SiteSelectionViewModel
                        {
                            SubSiteSelection = siteSelection,
                        };
                    }
                }
                else
                {
                    returnUrl = ProcessWithoutSiteSelection(authenticationRequestData, authenticationResponse, homeView.LogOn.UseAlternativeUserId, homeView.ReturnUrl);
                    if (!string.IsNullOrWhiteSpace(returnUrl))
                    {
                        return returnUrl;
                    }
                }
            }
            else if (!string.Equals(authenticationResponse.Status, ResponseStatus.Invalid, StringComparison.OrdinalIgnoreCase))
            {
                ProcessNotValidStatuses(authenticationResponse.Status, authenticationResponse.IsBypassSso);
            }
            return returnUrl;
        }

        /// <summary>
        /// Processes the not valid statuses.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <param name="isBypassSso">true instance determine that user bypass sso authentication</param>
        private void ProcessNotValidStatuses(string status, bool isBypassSso)
        {
            var resStatusErrorMsg = GetResponseStatusErrorMessage(status, isBypassSso);
            if (!string.IsNullOrWhiteSpace(resStatusErrorMsg))
            {
                ModelState.AddModelError("ResponseStatusError", resStatusErrorMsg);
                ModelState.SetModelValue("LogOn.Password", new ValueProviderResult(string.Empty, string.Empty, CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Function to processes without site selection after successful log on.
        /// </summary>
        /// <param name="authenticationRequestData">The authentication request data.</param>
        /// <param name="authenticationResponse">The authentication response.</param>
        /// <param name="useAlternativeUserId">if set to <c>true</c> [use alternative user identifier].</param>
        /// <param name="returnUrl">The return URL.</param>
        /// <returns>
        /// Returns redirect url
        /// </returns>
        private string ProcessWithoutSiteSelection(AutoLogOnRequest authenticationRequestData, UserAuthenticationResponse authenticationResponse, bool useAlternativeUserId, string returnUrl)
        {
            SetSessionAfterLogOn(authenticationResponse.AuthenticateUser, authenticationResponse.SiteCode);
            if (authenticationRequestData.IsSsoLogOn && authenticationRequestData.UseAlternativeUserId && !string.IsNullOrWhiteSpace(authenticationResponse.AuthenticateUser.UserStatus) && authenticationResponse.AuthenticateUser.UserStatus.IsEqualWithoutCase(UserStatusCode.Released))
            {
                if (AllowPasswordGeneration(authenticationResponse.SsoPasswordGeneration, authenticationResponse.IsAllowUserLevelPasswordGeneration) && authenticationResponse.AuthenticateUser.IsSsoPasswordGenerated.HasValue && authenticationResponse.AuthenticateUser.IsSsoPasswordGenerated.Value)
                {
                    var queryStringList = new Dictionary<string, string> { { GeneralQueryStringKey.ChangePasswordNewUser, CommonConstants.ConstantsNo } };
                    return string.Concat("~/ChangePassword?", QueryStringValidator.GetQueryStringWithChecksum(queryStringList));
                }
                var qryString = (Request.Url != null && Request.Url.ToString().GetIndexWithoutCase("?") > -1) ? Request.Url.ToString().Substring(Request.Url.ToString().GetIndexWithoutCase("?") + 1) : string.Empty;
                return string.Format(CultureInfo.InvariantCulture, "~/UserInformation?{0}=0&{1}={2}{3}", GeneralQueryStringKey.UniversityDetailCreate, GeneralQueryStringKey.UniversityDetailShouldUseAlternativeUserId, useAlternativeUserId, !string.IsNullOrWhiteSpace(qryString) ? string.Concat("&", qryString) : string.Empty);
            }
            var finalRedirectUrl = RedirectAfterLogOn(returnUrl);
            return !string.IsNullOrWhiteSpace(finalRedirectUrl) ? finalRedirectUrl : string.Empty;
        }

        /// <summary>
        /// Function for Process sso log on for sso users.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="homeView">The home view.</param>
        /// <returns>
        /// Returns the return url as string
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "sso"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        private string ProcessSsoLogOn(HomepageRequest request, HomeViewModel homeView)
        {
            var returnUrl = string.Empty;
            var ipV4Addresses = IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(Request.ServerVariables[ServerVariables.HttpXForwardedForServerVariable], Request.ServerVariables[ServerVariables.RemoteAddressServerVariable]), HttpContext.Request.UserHostAddress);

            if (string.IsNullOrWhiteSpace(request.Done))
            {
                returnUrl = InternalProcessLogOn(request, ipV4Addresses, homeView);
            }
            else
            {
                var ssoResult = GetSsoResult();
                var userSamlData = ssoResult.Item1;
                if (userSamlData != null)
                {
                    var redirectUrl = ValidateSamlData(userSamlData);
                    if (!string.IsNullOrWhiteSpace(redirectUrl))
                    {
                        returnUrl = redirectUrl;
                    }
                    else
                    {
                        var ssoAuthenticationRequest = new SsoAuthenticationRequest
                        {
                            CompanyCode = userSamlData.CompanyCode,
                            Email = userSamlData.Email,
                            Subject = userSamlData.Subject,
                            FullName = !string.IsNullOrWhiteSpace(userSamlData.FullName) ? userSamlData.FullName : string.Empty,
                            Department = !string.IsNullOrWhiteSpace(userSamlData.Department) ? userSamlData.Department : string.Empty,
                            Telephone = !string.IsNullOrWhiteSpace(userSamlData.Telephone) ? userSamlData.Telephone : string.Empty,
                            AllowAccountCreate = !string.IsNullOrWhiteSpace(userSamlData.AllowAccountCreate) && string.Equals(userSamlData.AllowAccountCreate, "1", StringComparison.OrdinalIgnoreCase),
                            FunctionArea = !string.IsNullOrWhiteSpace(userSamlData.FunctionArea) ? userSamlData.FunctionArea : string.Empty,
                            EducationPersonAffiliation = !string.IsNullOrWhiteSpace(userSamlData.EducationPersonAffiliation) ? userSamlData.EducationPersonAffiliation : string.Empty,
                            TermsAccepted = TempData[GeneralTempDataKeyName.TermsAccepted] != null && string.Equals(TempData[GeneralTempDataKeyName.TermsAccepted].ToString().Trim(), "1", StringComparison.OrdinalIgnoreCase)
                        };
                        ssoAuthenticationRequest.IpAddresses.AddRange(ipV4Addresses);
                        if (TempData[GeneralTempDataKeyName.UserProfile] != null)
                        {
                            var alternateProfile = (Tuple<string, string, int?>)TempData[GeneralTempDataKeyName.UserProfile];
                            ssoAuthenticationRequest.UniversityUserFullName = alternateProfile.Item2;
                            ssoAuthenticationRequest.UniversityUserEmail = alternateProfile.Item1;
                        }
                        ssoAuthenticationRequest.BaseUrlForEmailVerification = string.Concat(WebsiteUrlManager.WebsiteBaseAddress, "EmailVerified");
                        ssoAuthenticationRequest.EmailTemplateData = new LI.Model.BusinessModel.General.EmailTemplate
                        {
                            GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
                        };
                        returnUrl = SsoAuthentication(ssoAuthenticationRequest, ssoResult.Item2, homeView);
                    }
                }
            }
            return returnUrl;
        }

        /// <summary>
        /// Validates the saml data.
        /// </summary>
        /// <param name="userSamlData">The user saml data.</param>
        /// <returns>
        /// Returns the return url as string 
        /// </returns>
        private string ValidateSamlData(UserSamlData userSamlData)
        {
            var returnUrl = string.Empty;
            if (string.IsNullOrWhiteSpace(userSamlData.Subject))
            {
                LogSsoFault(GeneralQueryStringValue.HomeSsoMandatoryFieldMissing);
                returnUrl = "~/AppError?" + GeneralQueryStringKey.ErrorType + "=" + GeneralQueryStringValue.HomeSsoMandatoryFieldMissing;
            }
            else if (string.IsNullOrWhiteSpace(userSamlData.CompanyCode))
            {
                LogSsoFault(GeneralQueryStringValue.HomeSsoInvalidCompanyCode);
                returnUrl = "~/AppError?" + GeneralQueryStringKey.ErrorType + "=" + GeneralQueryStringValue.HomeSsoInvalidCompanyCode;
            }
            else if (userSamlData.Subject.IsEqualWithoutCase(UserSamlDataError) || userSamlData.Email.IsEqualWithoutCase(UserSamlDataError) || userSamlData.FullName.IsEqualWithoutCase(UserSamlDataError))
            {
                LogSsoFault(GeneralQueryStringValue.HomeSsoLogOnError);
                returnUrl = "~/AppError?" + GeneralQueryStringKey.ErrorType + "=" + GeneralQueryStringValue.HomeSsoLogOnError;
            }
            return returnUrl;
        }

        /// <summary>
        /// Function to get the sso result using open token manager.
        /// </summary>
        /// <returns>returns the sso result get from the open token manager  </returns>
        private Tuple<UserSamlData, Dictionary<string, string>> GetSsoResult()
        {
            var userSamlData = new UserSamlData();
            var dictExtraData = new Dictionary<string, string>();
            var ssoResult = new Dictionary<string, string>();
            var tokenDictionary = OpenTokenManager.ReadTokenMultistringDictionary(AppSettingManager.AgentConfigFile, HttpContext);
            if (tokenDictionary != null)
            {
                AddSsoResult(SamlSsoDataKey.Subject, Agent.TOKEN_SUBJECT, tokenDictionary, ssoResult);
                AddSsoResult(SamlSsoDataKey.Email, SamlSsoDataKey.Email, tokenDictionary, ssoResult);
                AddSsoResult(SamlSsoDataKey.FullName, SamlSsoDataKey.FullName, tokenDictionary, ssoResult);
                AddSsoResult(SamlSsoDataKey.Department, SamlSsoDataKey.Department, tokenDictionary, ssoResult);
                AddSsoResult(SamlSsoDataKey.Telephone, SamlSsoDataKey.Telephone, tokenDictionary, ssoResult);
                AddSsoResult(SamlSsoDataKey.AllowAccountCreate, SamlSsoDataKey.AllowAccountCreate, tokenDictionary, ssoResult);
                AddSsoResult(SamlSsoDataKey.FunctionArea, SamlSsoDataKey.FunctionArea, tokenDictionary, ssoResult);
                AddSsoResult(SamlSsoDataKey.CompanyCode, SamlSsoDataKey.CompanyCode, tokenDictionary, ssoResult);
                AddSsoResult(SamlSsoDataKey.EducationPersonAffiliation, SamlSsoDataKey.EducationPersonAffiliation, tokenDictionary, ssoResult);
                var isCompCodeExist = tokenDictionary.ContainsKey(SamlSsoDataKey.CompanyCode) && tokenDictionary[SamlSsoDataKey.CompanyCode].Any();

                foreach (var entry in tokenDictionary)
                {
                    if (entry.Key == null || !entry.Key.Trim().StartsWith(CommonConstants.SsoResultTokenGeneric, StringComparison.OrdinalIgnoreCase) || dictExtraData.ContainsKey(entry.Key) || string.IsNullOrWhiteSpace(entry.Key) || string.IsNullOrWhiteSpace(entry.Value[0])) continue;
                    dictExtraData.Add(entry.Key, entry.Value[0]);
                    ssoResult.Add(entry.Key, entry.Value[0]);
                }

                TempData[GeneralTempDataKeyName.SsoResult] = ssoResult;
                userSamlData.Subject = CommonFunction.GetDictionaryValue(ssoResult, SamlSsoDataKey.Subject);
                userSamlData.Email = CommonFunction.GetDictionaryValue(ssoResult, SamlSsoDataKey.Email);
                userSamlData.FullName = CommonFunction.GetDictionaryValue(ssoResult, SamlSsoDataKey.FullName);
                userSamlData.Department = CommonFunction.GetDictionaryValue(ssoResult, SamlSsoDataKey.Department);
                userSamlData.FunctionArea = CommonFunction.GetDictionaryValue(ssoResult, SamlSsoDataKey.FunctionArea);
                userSamlData.Telephone = CommonFunction.GetDictionaryValue(ssoResult, SamlSsoDataKey.Telephone);
                userSamlData.AllowAccountCreate = CommonFunction.GetDictionaryValue(ssoResult, SamlSsoDataKey.AllowAccountCreate);
                userSamlData.CompanyCode = CommonFunction.GetDictionaryValue(ssoResult, SamlSsoDataKey.CompanyCode);
                userSamlData.EducationPersonAffiliation = CommonFunction.GetDictionaryValue(ssoResult, SamlSsoDataKey.EducationPersonAffiliation);
                userSamlData.IsCompanyCodeExistInResponse = isCompCodeExist;
            }
            return Tuple.Create(userSamlData, dictExtraData);
        }

        /// <summary>
        /// Function to Add sso result.
        /// </summary>
        /// <param name="ssoKey">The sso key.</param>
        /// <param name="multiStringKey">The multi string key.</param>
        /// <param name="tokenDict">The token dictionary.</param>
        /// <param name="ssoDataDictionary">The sso dictionary.</param>
        private static void AddSsoResult(string ssoKey, string multiStringKey, MultiStringDictionary tokenDict, Dictionary<string, string> ssoDataDictionary)
        {
            var key = tokenDict.Keys.FirstOrDefault(x => string.Equals(x, multiStringKey, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(key) && tokenDict.ContainsKey(key) && tokenDict[key].Any())
            {
                ssoDataDictionary.Add(ssoKey, tokenDict[key][0]);
            }
        }

        /// <summary>
        /// Function to do Sso authentication.
        /// </summary>
        /// <param name="ssoAuthenticationRequest">The sso authentication request.</param>
        /// <param name="ssoExtraData">The sso extra data.</param>
        /// <param name="homeView">The home view.</param>
        /// <returns>
        /// Returns the return url as string 
        /// </returns>
        private string SsoAuthentication(SsoAuthenticationRequest ssoAuthenticationRequest, Dictionary<string, string> ssoExtraData, HomeViewModel homeView)
        {
            var returnUrl = string.Empty;
            if (ssoAuthenticationRequest != null)
            {
                ssoAuthenticationRequest.EmailTemplateData = new LI.Model.BusinessModel.General.EmailTemplate
                {
                    GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
                };
            }
            var ssoAuthenticationResponse = AuthenticationService.SsoAuthentication(ssoAuthenticationRequest);
            if (ssoAuthenticationResponse == null) return returnUrl;

            if (ssoAuthenticationResponse.IsValid)
            {
                var isSyncData = ssoAuthenticationResponse.IsUserExist;
                if (ssoAuthenticationResponse.UseAlternativeUserId.HasValue && ssoAuthenticationResponse.UseAlternativeUserId.Value)
                {
                    homeView.LogOn.UseAlternativeUserId = true;
                    homeView.LogOn.AlternativeUserId = ssoAuthenticationResponse.AlternativeUserId;
                }
                if (ssoAuthenticationResponse.IsRedirect && ssoAuthenticationResponse.Status.IsEqualWithoutCase(ResponseStatus.Redirect))
                {
                    SetTempDataForUserInformationPage(ssoAuthenticationRequest);
                    string url = string.Empty;
                    if (Request.Url != null)
                    {
                        url = WebsiteUrlManager.GetHttpsUrl(Request.Url.ToString());
                    }
                    var dict = new Dictionary<string, string> { { GeneralQueryStringKey.UniversityDetailCreate, "1" }, { GeneralQueryStringKey.UniversityDetailShouldUseAlternativeUserId, homeView.LogOn.UseAlternativeUserId.ToString() } };
                    returnUrl = GetRedirectUrl(url, "UserInformation", dict);
                }
                if (string.IsNullOrWhiteSpace(returnUrl) && ssoAuthenticationRequest != null)
                {
                    var authenticationRequest = new AutoLogOnRequest
                    {
                        IsSyncRequired = isSyncData,
                        Subject = ssoAuthenticationRequest.Subject,
                        FullName = ssoAuthenticationRequest.FullName,
                        Department = ssoAuthenticationRequest.Department,
                        Telephone = ssoAuthenticationRequest.Telephone,
                        IsSsoLogOn = true,
                        IsInOffice = ssoAuthenticationResponse.IsIpRecognition,
                        IsLogOnCookieBased = false,
                        IsUniversityCompany = ssoAuthenticationResponse.IsUniversityCompany.HasValue && ssoAuthenticationResponse.IsUniversityCompany.Value,
                        FunctionArea = ssoAuthenticationRequest.FunctionArea,
                        UserId = null,
                        EmailAddress = ssoAuthenticationResponse.Email,
                        UpdateLogOnCount = true,
                        EducationPersonAffiliation = ssoAuthenticationRequest.EducationPersonAffiliation
                    };
                    authenticationRequest.SamlExtraData.AddRange(ssoExtraData);
                    if (homeView.LogOn.UseAlternativeUserId)
                    {
                        authenticationRequest.UseAlternativeUserId = homeView.LogOn.UseAlternativeUserId;
                        authenticationRequest.AlternativeUserId = homeView.LogOn.AlternativeUserId;
                    }
                    returnUrl = DoAutoLogOn(homeView, authenticationRequest);
                }
                if (!string.IsNullOrWhiteSpace(returnUrl))
                {
                    return returnUrl;
                }
            }
            else
            {
                if (ssoAuthenticationResponse.Status.IsEqualWithoutCase(ResponseStatus.SsoAutoCreateNotAllowedToAlumniCompanyUser))
                {
                    LogSsoFault(GeneralQueryStringValue.SsoAutoCreateNotAllowedToAlumniCompanyUser);
                    returnUrl = "~/AppError?" + GeneralQueryStringKey.ErrorType + "=" + GeneralQueryStringValue.SsoAutoCreateNotAllowedToAlumniCompanyUser;
                }
                if (ssoAuthenticationResponse.Status.IsEqualWithoutCase(ResponseStatus.SsoUnknownCompany))
                {
                    LogSsoFault(GeneralQueryStringValue.SsoUnknownCompany);
                    returnUrl = "~/AppError?" + GeneralQueryStringKey.ErrorType + "=" + GeneralQueryStringValue.SsoUnknownCompany;
                }
                if (ssoAuthenticationResponse.Status.IsEqualWithoutCase(ResponseStatus.SsoEmailDomainInvalid))
                {
                    LogSsoFault(GeneralQueryStringValue.SsoEmailDomainInvalid);
                    if (ssoAuthenticationRequest != null && ssoAuthenticationRequest.TermsAccepted)
                    {
                        if (Request.Url != null)
                        {
                            returnUrl = GetRedirectUrl(WebsiteUrlManager.GetHttpsUrl(Request.Url.ToString()), "UserInformation", new Dictionary<string, string> { { GeneralQueryStringKey.EmailDomainInvalid, "1" } });
                        }
                    }
                    else
                    {
                        returnUrl = "~/AppError?" + GeneralQueryStringKey.ErrorType + "=" + GeneralQueryStringValue.SsoEmailDomainInvalid;
                    }
                }
                if (string.IsNullOrWhiteSpace(returnUrl) && ssoAuthenticationResponse.Status.IsEqualWithoutCase(ResponseStatus.SsoMandatoryFieldsMissing))
                {
                    LogSsoFault(GeneralQueryStringValue.HomeSsoMandatoryFieldMissing);
                    returnUrl = "~/AppError?" + GeneralQueryStringKey.ErrorType + "=" + GeneralQueryStringValue.HomeSsoMandatoryFieldMissing;
                }
                if (string.IsNullOrWhiteSpace(returnUrl))
                {
                    var resStatusErrorMsg = GetResponseStatusErrorMessage(ssoAuthenticationResponse.Status, false);
                    if (!string.IsNullOrWhiteSpace(resStatusErrorMsg))
                    {
                        ModelState.AddModelError("ResponseStatusError", resStatusErrorMsg);
                        ModelState.SetModelValue("LogOn.Password", new ValueProviderResult(string.Empty, string.Empty, CultureInfo.InvariantCulture));
                    }
                }
            }
            return returnUrl;
        }

        /// <summary>
        /// Sets the temporary data for user information page.
        /// </summary>
        /// <param name="ssoAuthenticationRequest">The sso authentication request.</param>
        private void SetTempDataForUserInformationPage(SsoAuthenticationRequest ssoAuthenticationRequest)
        {
            if (ssoAuthenticationRequest != null)
            {
                if (!string.IsNullOrWhiteSpace(ssoAuthenticationRequest.Email))
                {
                    TempData[GeneralTempDataKeyName.SamlEmail] = ssoAuthenticationRequest.Email;
                }
                if (!string.IsNullOrWhiteSpace(ssoAuthenticationRequest.FullName))
                {
                    TempData[GeneralTempDataKeyName.SamlFullName] = ssoAuthenticationRequest.FullName;
                }
            }
        }

        /// <summary>
        /// Function to Start  sso request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the return url as string
        /// </returns>
        private string StartSsoRequest(StartSsoRequest request)
        {
            if (Request.Url != null)
            {
                var targetResource = WebsiteUrlManager.GetHttpsUrl(Request.Url.AbsoluteUri);

                if (IsKeyExist(targetResource.Trim(), GeneralQueryStringKey.HomeLogOff))
                {
                    targetResource = UrlProvider.RemoveQueryStringByKey(targetResource.Trim(), GeneralQueryStringKey.HomeLogOff);
                }
                if (IsKeyExist(targetResource.Trim(), GeneralQueryStringKey.HomeOpenToken))
                {
                    targetResource = UrlProvider.RemoveQueryStringByKey(targetResource.Trim(), GeneralQueryStringKey.HomeOpenToken);
                }

                var url = new StringBuilder(targetResource);
                if (url.ToString().GetIndexWithoutCase("?") != -1)
                {
                    url.Append("&" + GeneralQueryStringKey.HomeDone + "=1");
                }
                else
                {
                    url.Append("?" + GeneralQueryStringKey.HomeDone + "=1");
                }
                if (request.HomeView.LogOn.RememberMe)
                {
                    if (url.ToString().GetIndexWithoutCase("?") != -1)
                    {
                        url.Append("&" + GeneralQueryStringKey.HomeRemember + "=1");
                    }
                    else
                    {
                        url.Append("?" + GeneralQueryStringKey.HomeRemember + "=1");
                    }
                }
                targetResource = HttpUtility.UrlEncode(url.ToString());
                var errorPageUrl = AppSettingManager.InErrorResource;
                errorPageUrl = HttpUtility.UrlEncode(errorPageUrl);
                if (!string.IsNullOrWhiteSpace(targetResource) && !string.IsNullOrWhiteSpace(errorPageUrl))
                {
                    if (string.Equals(request.ServerDetailType, CompanySsoServerDetailType.CustomUrl, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(request.FullSsoUrl))
                    {
                        return request.FullSsoUrl.Replace(ResourcePlaceholder.Target, targetResource).Replace(ResourcePlaceholder.Error, errorPageUrl);
                    }
                    if (!string.IsNullOrWhiteSpace(request.PartnerIdPid))
                    {
                        var spUrlInnerValue = AppSettingManager.PingFederateSpurl;
                        spUrlInnerValue = string.Concat(spUrlInnerValue, "?", GeneralQueryStringKey.PartnerIdpId, "=", request.PartnerIdPid, "&", GeneralQueryStringKey.TargetResource, "=", targetResource, "&", GeneralQueryStringKey.InErrorResource, "=", errorPageUrl);
                        return spUrlInnerValue;
                    }
                }

            }
            return string.Empty;
        }

        /// <summary>
        /// To Set the cookies after successful log on.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="isSsoLogOn">if set to <c>true</c> is sso log on.</param>
        /// <param name="homeView">The home view.</param>
        /// <param name="isAutoLogOn">if set to <c>true</c> is auto log on.</param>
        private void SetCookiesAfterSuccessfulLogOn(string email, int userId, bool isSsoLogOn, HomeViewModel homeView, bool isAutoLogOn)
        {
            CookieManager.AddLogOn(DateTime.Now);
            CookieManager.AddVisitor(userId.ToString(CultureInfo.InvariantCulture) + "#" + email.Trim());
            CookieManager.AddSso(isSsoLogOn ? "1" : "0");
            CookieManager.AddAltUserId(homeView.LogOn.UseAlternativeUserId ? homeView.LogOn.AlternativeUserId : string.Empty);
            CookieManager.AddUserLogOffWithValueN();
            if (!isAutoLogOn)
            {
                if (homeView.LogOn.RememberMyEmail)
                {
                    CookieManager.AddEmailAddress(email);
                }
                else
                {
                    CookieManager.AddEmailAddress(string.Empty, DateTime.Now);
                }
            }
            if (homeView.LogOn.RememberMe || (!string.IsNullOrWhiteSpace(homeView.LogOn.SsoEmail) && isSsoLogOn))
            {
                var autoLogOnKey = UserManagementService.GetUserAutoLogOnKeyById(userId);
                CookieManager.AddLIRememberMe(userId, !string.IsNullOrWhiteSpace(homeView.LogOn.SsoEmail) && isSsoLogOn ? homeView.LogOn.SsoEmail : email, autoLogOnKey);
            }

        }

        /// <summary>
        /// Gets the response status error message as per response status .
        /// </summary>
        /// <param name="responseStatus">The response status.</param>
        /// <param name="isBypassSso">true instance determine that user bypass sso authentication.</param>
        /// <returns>
        /// respected error message
        /// </returns>
        private string GetResponseStatusErrorMessage(string responseStatus, bool isBypassSso)
        {
            var responseErrorMessage = string.Empty;

            if (string.Equals(responseStatus, ResponseStatus.AccountBlocked, StringComparison.OrdinalIgnoreCase))
            {
                responseErrorMessage = TextResources.HomeAccountBlocked;
            }
            else if (string.Equals(responseStatus, ResponseStatus.UserNotConfirm, StringComparison.OrdinalIgnoreCase))
            {
                responseErrorMessage = TextResources.HomeUserNotConfirmed;
            }
            else if (string.Equals(responseStatus, ResponseStatus.InvalidUserNamePassword, StringComparison.OrdinalIgnoreCase))
            {
                responseErrorMessage = TextResources.HomeInvalidUserNamePassword;
            }
            else if (string.Equals(responseStatus, ResponseStatus.LogOnBeforeContract, StringComparison.OrdinalIgnoreCase))
            {
                responseErrorMessage = TextResources.HomeLogOnBeforeContract;
            }
            else if (string.Equals(responseStatus, ResponseStatus.LogOnAfterContract, StringComparison.OrdinalIgnoreCase))
            {
                responseErrorMessage = TextResources.HomeLogOnAfterContract;
            }
            else if (string.Equals(responseStatus, ResponseStatus.LogOnBeforeUserContract, StringComparison.OrdinalIgnoreCase))
            {
                responseErrorMessage = TextResources.HomeLogOnBeforeEmployeeContract;
            }
            else if (string.Equals(responseStatus, ResponseStatus.LogOnAfterUserContract, StringComparison.OrdinalIgnoreCase))
            {
                responseErrorMessage = TextResources.HomeLogOnAfterEmployeeContract;
            }
            else if (string.Equals(responseStatus, ResponseStatus.ReactivationMailSent, StringComparison.OrdinalIgnoreCase))
            {
                responseErrorMessage = TextResources.HomeReactivationMailSent;
            }
            else if (string.Equals(responseStatus, ResponseStatus.NewPasswordSent, StringComparison.OrdinalIgnoreCase))
            {
                responseErrorMessage = TextResources.HomeNewPasswordSent;
            }
            else if (string.Equals(responseStatus, ResponseStatus.SsoEmailInvalid, StringComparison.OrdinalIgnoreCase))
            {
                responseErrorMessage = TextResources.HomeSsoEmailInvalid;
            }
            else if (string.Equals(responseStatus, ResponseStatus.SsoAutoAccountCreationNotAllowedToUser, StringComparison.OrdinalIgnoreCase))
            {
                responseErrorMessage = TextResources.HomeSsoAutoAccountCreationNotAllowedToUser;
            }
            else if (string.Equals(responseStatus, ResponseStatus.SsoMaxUserExceeded, StringComparison.OrdinalIgnoreCase))
            {
                responseErrorMessage = TextResources.HomeSsoMaxUserExceeded;
            }
            else if (string.Equals(responseStatus, ResponseStatus.SsoAutoAccountCreationNotAllowed, StringComparison.OrdinalIgnoreCase))
            {
                responseErrorMessage = TextResources.HomeSsoAutoAccountCreationNotAllowed;
            }
            else if (string.Equals(responseStatus, ResponseStatus.SsoContractDateCheckFail, StringComparison.OrdinalIgnoreCase))
            {
                responseErrorMessage = TextResources.HomeSsoContractDateCheckFail;
            }
            else if (string.Equals(responseStatus, ResponseStatus.SsoUserNewAccountFailure, StringComparison.OrdinalIgnoreCase))
            {
                responseErrorMessage = TextResources.SsoUserNewAccountFailure;
            }
            else if (string.Equals(responseStatus, ResponseStatus.SsoUserExists, StringComparison.OrdinalIgnoreCase))
            {
                responseErrorMessage = TextResources.HomeSsoUserExists;
            }
            else if (string.Equals(responseStatus, ResponseStatus.AccountDeactivated, StringComparison.OrdinalIgnoreCase))
            {
                responseErrorMessage = TextResources.HomeAccountDeactivated;
            }
            else if (string.Equals(responseStatus, ResponseStatus.SsoAccountValidationRequired, StringComparison.OrdinalIgnoreCase))
            {
                ViewBag.HideLoginBox = true;
                responseErrorMessage = isBypassSso ? GetReactivationMessage() : TextResources.SsoAccountValidationWarning;
            }
            return responseErrorMessage;
        }

        /// <summary>
        /// Redirect to respected page after log on.
        /// </summary>
        /// <param name="returnUrl">The return URL.</param>
        /// <returns>
        /// Returns the return url
        /// </returns>
        private string RedirectAfterLogOn(string returnUrl)
        {
            return Url.Content(!string.IsNullOrWhiteSpace(returnUrl) ? returnUrl : StartPageUrl);
        }

        /// <summary>
        /// Sets the session variables after successful  log on.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <param name="siteCode">The site code.</param>
        private void SetSessionAfterLogOn(AppUser userDetails, string siteCode)
        {
            var isSubSiteCodeUpdated = !siteCode.IsEqualWithoutCase(SubSiteManager.GetSubSiteCode());
            SubSiteManager.UpdateSubSiteSelection(siteCode);
            SessionManager.UserId = userDetails.UserId;
            SessionManager.UserFullName = userDetails.FullName;
            SessionManager.UserEmailAddress = userDetails.Email;
            SessionManager.UserStatus = userDetails.UserStatus;
            SessionFixationValidator.SetToken(HttpContext);
            if (!string.IsNullOrWhiteSpace(userDetails.Department))
            {
                SessionManager.UserDepartment = userDetails.Department;
            }
            if (!string.IsNullOrWhiteSpace(userDetails.FunctionArea))
            {
                SessionManager.UserFunctionArea = userDetails.FunctionArea;
            }
            if (isSubSiteCodeUpdated)
            {
                UserSettingService = new UserSettingServiceProxy(SubSiteManager.GetSubSiteCode());
            }
            var request = new UserSessionDetailRequest
            {
                UserId = userDetails.UserId
            };
            var sessionDetail = UserSettingService.GetUserSessionDetail(request);
            if (sessionDetail != null)
            {
                SessionManager.CompanyId = sessionDetail.CompanyId;
                SessionManager.UserRoles = sessionDetail.UserRoles.ToList();
                SessionManager.IsIgnoreSso = sessionDetail.IgnoreSso;
                SessionManager.CompanyName = sessionDetail.CompanyName?.Trim();
                SessionManager.IsInternalCompany = sessionDetail.IsInternalCompany;
                SessionManager.CompanyType = sessionDetail.CompanyType;
                CultureManager.SetCurrentUiCultureCode(sessionDetail.DefaultLanguage);
                SessionManager.IsAllowInternalContent = sessionDetail.AllowInternalContent;
                SessionManager.IsAllowAccessToLibraryCatalog = sessionDetail.IsAllowAccessToLibraryCatalog;
                SessionManager.IsAllowToBorrowLibraryCatalog = sessionDetail.IsAllowToBorrowLibraryCatalog;
                SessionManager.IsAllowCheckInForUser = sessionDetail.IsAllowCheckInForUser;
                if (sessionDetail.UseAlternativeUserIdentification.HasValue)
                {
                    SessionManager.ShouldUseAlternativeUserIdentification = sessionDetail.UseAlternativeUserIdentification.Value;
                }
                if (!string.IsNullOrWhiteSpace(sessionDetail.SortingPreference))
                {
                    SessionManager.SortingPreference = sessionDetail.SortingPreference;
                }
                if (!string.IsNullOrWhiteSpace(sessionDetail.SourcePageSortingPreference))
                {
                    SessionManager.SourcePageSortingPreference = sessionDetail.SourcePageSortingPreference;
                }
                if (!string.IsNullOrWhiteSpace(sessionDetail.SortingDossier))
                {
                    SessionManager.DossierSortingPreference = sessionDetail.SortingDossier;
                }
                if (!string.IsNullOrWhiteSpace(sessionDetail.SortingAlert))
                {
                    SessionManager.AlertSortingPreference = sessionDetail.SortingAlert;
                }
                SessionManager.KluwerEipEnabled = sessionDetail.KluwerEipEnabled;
                SessionManager.AllowPasswordGeneration = sessionDetail.AllowPasswordGeneration;
                SessionManager.IsSsoPasswordGenerated = sessionDetail.IsSsoPasswordGenerated;
                SessionManager.IsPublisherLogOn = sessionDetail.IsPublisher;
                SessionManager.EnableHelpdeskChat = sessionDetail.EnableHelpdeskChat;
                SessionManager.PrimaryThemeColor = sessionDetail.PrimaryThemeColor;
                SessionManager.SecondaryThemeColor = sessionDetail.SecondaryThemeColor;
                SessionManager.SecondaryThemeForeColor = sessionDetail.SecondaryThemeForeColor;
                SessionManager.ModifiedOn = sessionDetail.ModifiedOn;
                SessionManager.IsShowResultNumber = sessionDetail.IsShowResultNumber;
                SessionManager.LogVisitedDocumentAndSource = sessionDetail.LogVisitedDocumentAndSource;
                SessionManager.CustomerSegment = sessionDetail.CustomerSegment;
                SessionManager.CustomerSegmentUnit = sessionDetail.CustomerSegmentUnit;
                SessionManager.IsAllowNpsDashboardToCompanyAdmin = sessionDetail.IsAllowNpsDashboardToCompanyAdmin;
                SessionManager.AllowAccessOfSourceUsageReportToPublisherAdmin = sessionDetail.AllowAccessOfSourceUsageReportToPublisherAdmin;
                SessionManager.MultiviewOptionPreference = string.IsNullOrWhiteSpace(sessionDetail.MultiviewOptionPreference) ? MultiviewType.Regular : sessionDetail.MultiviewOptionPreference;
                SessionManager.RestrictMultipleLogOnSessions = sessionDetail.RestrictMultipleLogOnSessions;
                SessionManager.AllowAllUsersAccessToLibraryShop = sessionDetail.AllowAllUsersAccessToLibraryShop;
                AddMultipleSessionsPreventionToken(userDetails.UserId, sessionDetail.RestrictMultipleLogOnSessions);
            }
            CommonFunction.LogUserVisit(true, true, Request != null && Request.Url != null ? WebsiteUrlManager.GetHttpsUrl(Request.Url.AbsoluteUri) : string.Empty);
            CommonFunction.UpdateLastActivity();
        }

        /// <summary>
        /// Adds the user log on session token.
        /// </summary>
        private void AddMultipleSessionsPreventionToken(int userId, bool restrictMultipleLogOnSessions)
        {
            if (userId > 0 && restrictMultipleLogOnSessions)
            {
                var ipV4Addresses = IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(Request.ServerVariables[ServerVariables.HttpXForwardedForServerVariable], Request.ServerVariables[ServerVariables.RemoteAddressServerVariable]), HttpContext.Request.UserHostAddress);
                CommonFunction.AddMultipleSessionsPreventionToken(ipV4Addresses != null && ipV4Addresses.Count > 0 ? string.Join(",", ipV4Addresses) : string.Empty, userId);
            }
        }


        /// <summary>
        /// Logs the sso fault.
        /// </summary>
        /// <param name="faultType">Type of the fault.</param>
        private void LogSsoFault(string faultType)
        {
            var logString = new StringBuilder();
            logString.Append("SSO - Error while login" + Environment.NewLine);
            logString.Append("[Type]: " + faultType);
            if (TempData[GeneralTempDataKeyName.SsoResult] != null)
            {
                var data = (Dictionary<string, string>)TempData[GeneralTempDataKeyName.SsoResult];
                if (data != null && data.Count > 0)
                {
                    foreach (KeyValuePair<string, string> item in data)
                    {
                        logString.Append(Environment.NewLine + "[" + item.Key + "]: " + item.Value);
                    }
                }
            }
            LogManager.LogErrorMessage(logString.ToString(), HttpContext);
        }

        /// <summary>
        /// Checks the action result.
        /// </summary>
        /// <param name="homeModel">The home model.</param>
        /// <param name="logOffStuffData">The log off stuff data.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return action result
        /// </returns>
        private ActionResult CheckActionResult(HomeViewModel homeModel, Tuple<bool, bool, bool> logOffStuffData, HomepageRequest request)
        {
            ActionResult indexActionResult = null;
            string redirectReturnUrl;
            var cookieData = Tuple.Create(false, string.Empty, 0, false, string.Empty);
            var isSsoSessionTimeout = logOffStuffData.Item1;
            var isDeepLinkLogoffValue = logOffStuffData.Item2;
            var autoLogOnCookieData = CommonFunction.RememberMeCookieData;
            if (autoLogOnCookieData.Item1)
            {
                cookieData = new Tuple<bool, string, int, bool, string>(true, string.Empty, autoLogOnCookieData.Item2, false, string.Empty);
            }
            if (!autoLogOnCookieData.Item1 && !isSsoSessionTimeout && !isDeepLinkLogoffValue)
            {
                cookieData = CommonFunction.CookiesData;
            }
            if (!cookieData.Item1)
            {
                redirectReturnUrl = ProcessSsoLogOn(request, homeModel);
                if (!string.IsNullOrWhiteSpace(redirectReturnUrl))
                {
                    indexActionResult = Redirect(redirectReturnUrl);
                }
                if (isSsoSessionTimeout && !string.IsNullOrWhiteSpace(CookieManager.Visitor))
                {
                    var logOnUserCookieData = CookieManager.GetLogOnUserCookieData;
                    if (!string.IsNullOrWhiteSpace(logOnUserCookieData.Item1))
                    {
                        redirectReturnUrl = SingleSignOnAuthorizationByEmail(logOnUserCookieData.Item1, null, homeModel);
                        if (!string.IsNullOrWhiteSpace(redirectReturnUrl))
                        {
                            indexActionResult = Redirect(redirectReturnUrl);
                        }
                    }
                }
            }
            else
            {
                var autoLogOnAuthenticationRequest = new AutoLogOnAuthenticationRequest
                {
                    UserId = cookieData.Item3,
                    IsSsoLogOn = cookieData.Item4
                };
                autoLogOnAuthenticationRequest.IpAddresses.AddRange(IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(Request.ServerVariables[ServerVariables.HttpXForwardedForServerVariable], Request.ServerVariables[ServerVariables.RemoteAddressServerVariable]), HttpContext.Request.UserHostAddress));
                if (!string.IsNullOrWhiteSpace(cookieData.Item5))
                {
                    homeModel.LogOn.UseAlternativeUserId = true;
                    homeModel.LogOn.AlternativeUserId = cookieData.Item5;
                }
                redirectReturnUrl = AutoLogOnAuthentication(autoLogOnAuthenticationRequest, homeModel);
                if (!string.IsNullOrWhiteSpace(redirectReturnUrl))
                {
                    indexActionResult = Redirect(redirectReturnUrl);
                }
            }
            return indexActionResult ?? GetHomeView(homeModel);
        }

        /// <summary>
        /// Internals the process log on.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="ipV4Addresses">The ip v4 addresses.</param>
        /// <param name="homeView">The home view.</param>
        /// <returns>
        /// Returns the return url as string
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "To prevent infinite recursive loop of error page.")]
        private string InternalProcessLogOn(HomepageRequest request, ICollection<string> ipV4Addresses, HomeViewModel homeView)
        {
            var returnUrl = string.Empty;
            var isIgnoreAutoSso = !string.IsNullOrWhiteSpace(request.IgnoreAutoSso) && request.IgnoreAutoSso.IsEqualWithoutCase("1");
            if (!isIgnoreAutoSso)
            {
                SsoAuthenticationResult ssoAuthenticationResponse = null;
                try
                {
                    ssoAuthenticationResponse = AuthenticationService.SsoAuthenticationByIpAddresses(ipV4Addresses);
                }
                catch (Exception exception)
                {
                    LogManager.LogException(exception, ControllerContext.HttpContext);
                }

                if (ssoAuthenticationResponse != null && ssoAuthenticationResponse.IsStartSso && ssoAuthenticationResponse.CompanyId > 0 && ssoAuthenticationResponse.SubscriptionType.IsEqualWithoutCase(SubscriptionTypeCode.Sso) && (ssoAuthenticationResponse.IsSsoStatusLive || string.Equals(request.SsoTest, "1", StringComparison.OrdinalIgnoreCase)))
                {
                    var startSsoRequest = new StartSsoRequest
                    {
                        PartnerIdPid = ssoAuthenticationResponse.PartnerIdPid,
                        ServerDetailType = ssoAuthenticationResponse.ServerDetailType,
                        FullSsoUrl = ssoAuthenticationResponse.FullSsoUrl,
                        HomeView = homeView
                    };
                    returnUrl = StartSsoRequest(startSsoRequest);
                    if (!string.IsNullOrWhiteSpace(returnUrl))
                    {
                        return returnUrl;
                    }
                }
                else if (!string.IsNullOrWhiteSpace(request.SsoEmail))
                {

                    var redirectReturnUrl = SingleSignOnAuthorizationByEmail(request.SsoEmail, null, homeView);
                    if (!string.IsNullOrWhiteSpace(redirectReturnUrl))
                    {
                        return redirectReturnUrl;
                    }
                }
                else if (!string.IsNullOrWhiteSpace(request.SsoCode))
                {
                    var redirectReturnUrl = SingleSignOnAuthorizationByCode(request.SsoCode, homeView);
                    if (!string.IsNullOrWhiteSpace(redirectReturnUrl))
                    {
                        return redirectReturnUrl;
                    }
                }

            }
            return returnUrl;
        }

        /// <summary>
        /// Determines whether specified key exist in url or not .
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="key">The key.</param>
        /// <returns>return True if key exist otherwise return false </returns>
        private static bool IsKeyExist(string url, string key)
        {
            var uri = new Uri(url);
            var queryItems = HttpUtility.ParseQueryString(uri.Query);
            return queryItems.HasKeys() && queryItems.AllKeys.Contains(key);
        }

        /// <summary>
        /// Does the authentication.
        /// </summary>
        /// <param name="homeViewModel">The home view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        private ActionResult DoAuthentication(HomeViewModel homeViewModel)
        {
            ActionResult homeActionResult = null;
            if (ModelState.IsValid)
            {
                if (!string.IsNullOrWhiteSpace(homeViewModel.ReturnUrl))
                {
                    homeViewModel.ReturnUrl = OpenRedirectValidator.ParseUrl(Request, homeViewModel.ReturnUrl);
                }
                if (string.IsNullOrWhiteSpace(homeViewModel.LogOn.UserName))
                {
                    ModelState.AddModelError("UserNameRequired", TextResources.HomeInvalidUserNamePassword);
                }
                else
                {
                    var redirectReturnUrl = UserAuthenticationProcess(homeViewModel);
                    if (!string.IsNullOrWhiteSpace(redirectReturnUrl))
                    {
                        homeActionResult = Redirect(redirectReturnUrl);
                    }
                }
            }
            if (homeActionResult == null)
            {
                ActionResult loginView = View(homeViewModel);
                homeActionResult = loginView;
            }
            return homeActionResult;
        }

        /// <summary>
        /// Gets the view.
        /// </summary>
        /// <param name="homeModel">The home model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        private ActionResult GetHomeView(HomeViewModel homeModel)
        {
            ViewBag.IsLogonPage = true;
            homeModel.LogOn.RememberMe = true;
            if (!string.IsNullOrWhiteSpace(CookieManager.EmailAddress))
            {
                homeModel.LogOn.UserName = CookieManager.EmailAddress;
                homeModel.LogOn.RememberMyEmail = true;
            }
            return View(homeModel);
        }

        /// <summary>
        /// Gets the redirect URL.
        /// </summary>
        /// <param name="baseUrl">The base URL.</param>
        /// <param name="controllerName">Name of the controller.</param>
        /// <param name="keyValues">The key values.</param>
        /// <returns>
        /// Returns url
        /// </returns>
        private static string GetRedirectUrl(string baseUrl, string controllerName, Dictionary<string, string> keyValues)
        {
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                baseUrl = WebsiteUrlManager.WebsiteBaseAddress;
            }
            var uri = new Uri(baseUrl);
            var queryItems = HttpUtility.ParseQueryString(uri.Query);
            if (keyValues.HasItem())
            {
                foreach (KeyValuePair<string, string> kvp in keyValues)
                {
                    if (!queryItems.AllKeys.Contains(kvp.Key))
                    {
                        queryItems.Add(kvp.Key, kvp.Value);
                    }
                }
            }
#pragma warning disable S1075 // URIs should not be hardcoded
            var pathWithoutQueryString = uri.GetLeftPart(UriPartial.Path).TrimEnd("/".ToCharArray()) + "/";
#pragma warning restore S1075 // URIs should not be hardcoded
            return string.Format(CultureInfo.InvariantCulture, "{0}?{1}", pathWithoutQueryString + controllerName, queryItems);
        }

        /// <summary>
        /// Gets the reactivation message.
        /// </summary>
        /// <returns>
        /// Returns message
        /// </returns>
        private static string GetReactivationMessage()
        {
            return TextResources.SsoAccountValidationRequiredMessage.Replace(ResourcePlaceholderKey.ReactivationLink, string.Format(CultureInfo.InvariantCulture, "<a href=\"javascript:void(0);\" onclick=\"javascript:sendAccountValidationMail();\">{0}</a>", TextResources.SsoAccountValidationRequiredSubMessage));
        }

        /// <summary>
        /// Allows the password generation.
        /// </summary>
        /// <param name="ssoPasswordGeneration">The sso password generation.</param>
        /// <param name="isAllowUserLevelPasswordGeneration">if set to <c>true</c> [is allow user level password generation].</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        private static bool AllowPasswordGeneration(string ssoPasswordGeneration, bool isAllowUserLevelPasswordGeneration)
        {
            return !string.IsNullOrWhiteSpace(ssoPasswordGeneration) && (string.Equals(ssoPasswordGeneration, SsoPasswordGenerationOptions.Company) || (string.Equals(ssoPasswordGeneration, SsoPasswordGenerationOptions.User) && isAllowUserLevelPasswordGeneration));
        }

        #endregion
    }
}