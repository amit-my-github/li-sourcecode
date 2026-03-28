using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.SubSite;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.User;
using LI.Web.Core.Controllers;
using LI.Web.Core.Extension;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Results;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Controllers.User
{
    /// <summary>
    /// User Menu Controller
    /// </summary>
    public class UserMenuController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The user setting service
        /// </summary>
        private IUserSettingServiceProxy _userSettingService;

        /// <summary>
        /// The authentication service
        /// </summary>
        private IAuthenticationServiceProxy _authenticationService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user setting service.
        /// </summary>
        /// <value>
        /// The user setting service.
        /// </value>
        public IUserSettingServiceProxy UserSettingService
        {
            get { return _userSettingService ?? ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserSettingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }); }
            set { _userSettingService = value; }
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
        /// site selection option view model.
        /// </summary>
        /// <returns>
        /// Returns List
        /// </returns>
        private List<SubSiteInformation> SubSiteInformationList
        {
            get
            {
                List<SubSiteInformation> sites = null;
                if (SessionManager.UserId.HasValue && SessionManager.UserId.Value > 0)
                {
                    var accessibleSubSites = UserSettingService.GetAccessibleSubSites(SessionManager.UserId.Value);
                    if (accessibleSubSites.HasItem())
                    {
                        var currentSubsite = SubSiteManager.GetSubSiteCode();
                        sites = accessibleSubSites.Where(s => s.Code != currentSubsite).ToList();
                    }
                }
                return sites;
            }
        }

        #endregion

        #region Actions

        /// <summary>
        /// default method for user menu 
        /// </summary>
        /// <returns>User menu view</returns>
        public ActionResult Index()
        {
            var model = new UserMenuViewModel
            {
                ShowUserProfileLink = !IsAdministratorArea
            };

            if (!IsAdministratorArea)
            {
                model.SubSiteInformationList = SubSiteInformationList;
                SetAdministratorLink(model);
                SetPublicLibraryCatalogLink(model);
            }
            return View(model);
        }

        /// <summary>
        /// Updates the site selection.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        /// <param name="currentRequestUrl">The current request URL.</param>
        /// <returns>
        /// Returns json result of action message
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateSiteSelection(string siteCode, string currentRequestUrl)
        {
            if (siteCode != null && SubSiteInformationList.Select(x => x.Code).Contains(siteCode))
            {
                SubSiteManager.UpdateSubSiteSelection(siteCode);
                CommonFunction.SetSessionAfterSiteSelection();
            }
            var uriNew = currentRequestUrl;
            if (!string.IsNullOrWhiteSpace(currentRequestUrl) && currentRequestUrl.IndexOf("/Awareness", StringComparison.OrdinalIgnoreCase) != -1 && currentRequestUrl.IndexOf("subscribedAlertID", StringComparison.OrdinalIgnoreCase) != -1)
            {
                uriNew = currentRequestUrl.Remove(currentRequestUrl.IndexOf("subscribedAlertID", StringComparison.OrdinalIgnoreCase)).TrimEnd('?');
            }
            return Json(LightBoxResult.GetResult(true, false, false, uriNew), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Action method for Log  off .
        /// </summary>
        /// <param name="logOff">The log off.</param>
        /// <param name="returnUrl">The return URL.</param>
        /// <returns>
        /// Default home view with particular query string for log off
        /// </returns>
        [SuppressMessage("Microsoft.Naming", "CA1719:ParameterNamesShouldNotMatchMemberNames")]
        [SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
        [AllowAnonymous]
        public ActionResult LogOff(string logOff, string returnUrl)
        {
            if (!string.IsNullOrWhiteSpace(logOff))
            {
                if (!logOff.IsEqualWithoutCase(LogOffType.HomeInLogOffMode) && !string.IsNullOrWhiteSpace(CookieManager.Visitor))
                {
                    var userIdFromCookie = CookieManager.GetLogOnUserCookieData.Item2;
                    if (userIdFromCookie > 0)
                    {
                        var logOffRequestData = new LogOffRequest
                        {
                            UserId = userIdFromCookie,
                            LogOffMode = logOff,
                            IsOriginatedFromApp = true
                        };
                        AuthenticationService.ProcessLogOffStuff(logOffRequestData);
                    }
                }
                var isSso = false;
                if (logOff.IsEqualWithoutCase(LogOffType.LogOffAction) && SessionManager.UserId.HasValue)
                {
                    if (SessionManager.IsSsoLogOn.HasValue && SessionManager.IsSsoLogOn.Value)
                    {
                        AuthenticationService.ForceLogOff(SessionManager.UserId.Value);
                        isSso = true;
                    }
                    if (!string.IsNullOrWhiteSpace(CookieManager.LIRememberMe))
                    {
                        CookieManager.AddLIRememberMe(0, string.Empty, DateTime.Now, string.Empty);
                    }
                }
                CookieManager.AddUserLogOffWithValueY();
                CommonFunction.RemoveMultipleSessionsTokenCache();
                SessionManager.Abandon();
                if (isSso)
                {
                    return Redirect(string.Format(CultureInfo.InvariantCulture, "{0}?{1}=1", "~/", GeneralQueryStringKey.HomeIgnoreAutoSso));
                }
                var redirectUrlText = !string.IsNullOrWhiteSpace(returnUrl) ? "&" + GeneralQueryStringKey.ReturnUrl + "=" + HttpUtility.UrlEncode(returnUrl) : string.Empty;
                return Redirect(string.Concat("~/", "?", GeneralQueryStringKey.HomeLogOff, "=", logOff, redirectUrlText));
            }
            return new HttpStatusCodeResult(HttpStatusCode.NotFound);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Sets the administrator link.
        /// </summary>
        /// <param name="model">The model.</param>
        private void SetAdministratorLink(UserMenuViewModel model)
        {
            if (UserRoleManagement.IsAccessible(new List<string>(new[] { UserRole.LegalIntelligenceAdministrator })))
            {
                model.ShowAdministratorLink = true;
                model.AdministratorLink = Url.Action("Index", "Companies", new { Area = "Administrator" });
            }
            else if (UserRoleManagement.IsAccessible(new List<string>(new[] { UserRole.CompanyAdministrator })))
            {
                model.AdministratorLink = Url.Action("Index", "Users", new { Area = "Administrator" });
                model.ShowAdministratorLink = true;
            }
            else if (UserRoleManagement.IsAccessible(new List<string>(new[] { UserRole.InternalContentAdministrator })))
            {
                model.AdministratorLink = Url.Action("Index", "InternalContent", new { Area = "Administrator" });
                model.ShowAdministratorLink = true;
            }
            else if (UserRoleManagement.IsAccessible(new List<string>(new[] { UserRole.LibraryCatalogAdministrator })) && SessionManager.IsAllowAccessToLibraryCatalog.HasValue && SessionManager.IsAllowAccessToLibraryCatalog.Value)
            {
                model.AdministratorLink = Url.Action("Index", "LibraryCatalogs", new { Area = "Administrator" });
                model.ShowAdministratorLink = true;
            }
            else if (UserRoleManagement.IsAccessible(new List<string>(new[] { UserRole.PublisherShopAdministrator })) && SessionManager.IsPublisherLogOn.HasValue && SessionManager.IsPublisherLogOn.Value)
            {
                model.AdministratorLink = Url.Action("LoadPublisher", "Library", new { Area = "Administrator" });
                model.ShowAdministratorLink = true;
            }
            else if (UserRoleManagement.IsAccessible(new List<string>(new[] { UserRole.SalesAdministrator })) && !UserRoleManagement.IsAccessible(new List<string> { UserRole.InternalContentAdministrator, UserRole.ExternalContentManager, UserRole.DigibiebShopAdministrator, UserRole.LibraryCatalogAdministrator,
                UserRole.PublisherShopAdministrator, UserRole.LibraryCatalogPublicPageAdministrator}))
            {
                model.ShowAdministratorLink = true;
                model.AdministratorLink = Url.Action("Index", "SalesReport", new { Area = "Administrator" });
            }
            else if (UserRoleManagement.IsAccessible(new List<string>(new[] { UserRole.AcademicEBookshopAdministrator })))
            {
                model.AdministratorLink = Url.Action("Index", "BookshopReport", new { Area = "Administrator" });
                model.ShowAdministratorLink = true;
            }
            else if (UserRoleManagement.IsAccessible(new List<string>(new[] { UserRole.SsoAdministrator })))
            {
                model.AdministratorLink = Url.Action("Index", "Companies", new { Area = "Administrator" });
                model.ShowAdministratorLink = true;
            }
        }

        /// <summary>
        /// Sets the public library catalog link.
        /// </summary>
        /// <param name="model">The model.</param>
        public void SetPublicLibraryCatalogLink(UserMenuViewModel model)
        {
            if (UserRoleManagement.IsAccessible(new List<string>(new[] { UserRole.LibraryCatalogPublicPageAdministrator })) && SessionManager.IsAllowAccessToLibraryCatalog.HasValue && SessionManager.IsAllowAccessToLibraryCatalog.Value)
            {
                model.ShowPublicLibraryCatalogHomeLink = true;
                model.PublicLibraryCatalogHomeLink = Url.Action("Index", "PublicLibraryCatalogHome", new { Area = "Administrator" });
            }
        }

        #endregion

    }
}