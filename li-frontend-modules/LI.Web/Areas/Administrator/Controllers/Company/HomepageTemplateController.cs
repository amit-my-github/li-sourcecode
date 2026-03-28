using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.PersonalHomepageTemplate;
using LI.ServiceProxy.User;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.Extension;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Areas.Administrator.Controllers.Company
{
    /// <summary>
    /// Homepage template controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator })]
    public class HomepageTemplateController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The rss service proxy
        /// </summary>
        private IHomepageTemplateRssServiceProxy _rssService;

        /// <summary>
        /// The custom link service
        /// </summary>
        private IHomepageTemplateCustomLinkProxy _customLinkService;

        /// <summary>
        /// Gets the number of feeds a user can add on php page
        /// </summary>
        /// <value>
        /// The number of feeds a user can add on php page
        /// </value>
        public static List<int> RssFeedCountOptions
        {
            get { return new List<int> { 5, 10, 15, 20, 25 }; }
        }

        /// <summary>
        /// The homepage template dossier service proxy
        /// </summary>
        private IHomepageTemplateDossierServiceProxy _homepageTemplateDossierServiceProxy;

        /// <summary>
        /// The homepage template custom filter service proxy
        /// </summary>
        private IHomepageTemplateCustomFilterServiceProxy _homepageTemplateCustomFilterServiceProxy;

        /// <summary>
        /// The homepage template awareness service proxy
        /// </summary>
        private IHomepageTemplateAwarenessServiceProxy _homepageTemplateAwarenessServiceProxy;

        /// <summary>
        /// The _homepage template source service proxy
        /// </summary>
        private IHomepageTemplateSourceServiceProxy _homepageTemplateSourceServiceProxy;

        /// <summary>
        /// The homepage template service proxy
        /// </summary>
        private IHomepageTemplateServiceProxy _homepageTemplateServiceProxy;

        /// <summary>
        /// The user setting service
        /// </summary>
        private IUserSettingServiceProxy _userSettingService;

        /// <summary>
        /// The company management service
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        /// <summary>
        /// The homepage widget template position service proxy
        /// </summary>
        private IHomepageWidgetTemplatePositionServiceProxy _homepageWidgetTemplatePositionServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the homepage widget template position service proxy.
        /// </summary>
        /// <value>
        /// The homepage widget template position service proxy.
        /// </value>
        public IHomepageWidgetTemplatePositionServiceProxy HomepageWidgetTemplatePositionServiceProxy
        {
            get { return _homepageWidgetTemplatePositionServiceProxy ?? (_homepageWidgetTemplatePositionServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageWidgetTemplatePositionServiceProxy>()); }
            set { _homepageWidgetTemplatePositionServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the rss service.
        /// </summary>
        /// <value>
        /// The rss service.
        /// </value>
        public IHomepageTemplateRssServiceProxy RssService
        {
            get { return _rssService ?? (_rssService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageTemplateRssServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _rssService = value; }
        }

        /// <summary>
        /// Gets or sets the custom link service.
        /// </summary>
        /// <value>
        /// The custom link service.
        /// </value>
        public IHomepageTemplateCustomLinkProxy CustomLinkService
        {
            get { return _customLinkService ?? (_customLinkService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageTemplateCustomLinkProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _customLinkService = value; }
        }

        /// <summary>
        /// Gets or sets the homepage template dossier service proxy.
        /// </summary>
        /// <value>
        /// The homepage template dossier service proxy.
        /// </value>
        public IHomepageTemplateDossierServiceProxy HomepageTemplateDossierService
        {
            get
            {
                return _homepageTemplateDossierServiceProxy ?? (_homepageTemplateDossierServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageTemplateDossierServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _homepageTemplateDossierServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the homepage template custom filter service proxy.
        /// </summary>
        /// <value>
        /// The homepage template custom filter service proxy.
        /// </value>
        public IHomepageTemplateCustomFilterServiceProxy HomepageTemplateCustomFilterService
        {
            get
            {
                return _homepageTemplateCustomFilterServiceProxy ?? (_homepageTemplateCustomFilterServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageTemplateCustomFilterServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _homepageTemplateCustomFilterServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the homepage template awareness service.
        /// </summary>
        /// <value>
        /// The homepage template awareness service.
        /// </value>
        public IHomepageTemplateAwarenessServiceProxy HomepageTemplateAwarenessService
        {
            get
            {
                return _homepageTemplateAwarenessServiceProxy ?? (_homepageTemplateAwarenessServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageTemplateAwarenessServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _homepageTemplateAwarenessServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the homepage template source service.
        /// </summary>
        /// <value>
        /// The homepage template source service.
        /// </value>
        public IHomepageTemplateSourceServiceProxy HomepageTemplateSourceService
        {
            get
            {
                return _homepageTemplateSourceServiceProxy ?? (_homepageTemplateSourceServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageTemplateSourceServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _homepageTemplateSourceServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the homepage template service.
        /// </summary>
        /// <value>
        /// The homepage template service.
        /// </value>
        public IHomepageTemplateServiceProxy HomepageTemplateService
        {
            get
            {
                return _homepageTemplateServiceProxy ?? (_homepageTemplateServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageTemplateServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _homepageTemplateServiceProxy = value; }
        }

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
        /// Gets or sets the company management service.
        /// </summary>
        /// <value>
        /// The company management service.
        /// </value>
        public ICompanyManagementServiceProxy CompanyManagementService
        {
            get
            {
                return _companyManagementService ?? (_companyManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _companyManagementService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Page default action .
        /// </summary>
        /// <returns>Returns home page template View</returns>
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult Index(int? id)
        {
            ActionResult result;
            var model = new HomepageTemplateViewModel { IsCompanyAdmin = IsCompanyAdministrator() };
            var companyId = model.IsCompanyAdmin ? SessionManager.CompanyId ?? 0 : id ?? 0;
            model.CompanyName = CompanyManagementService.GetCompanyNameById(companyId);

            if (Convert.ToInt32(id, CultureInfo.InvariantCulture) > 0)
            {
                if (IsUserAdmin())
                {
                    if (id.HasValue)
                    {
                        if (CompanyManagementService.IsCompanyExist(id.Value))
                        {
                            model.CompanyId = id.Value;
                            result = View(model);
                        }
                        else
                        {
                            result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                        }
                    }
                    else
                    {
                        result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    }
                }
                else
                {
                    result = View(model);
                }
            }
            else
            {
                result = View(model);
            }
            return result;
        }

        /// <summary>
        /// get home page template list .
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// List of home page template
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This is an action method")]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetHomepageTemplateList(int? companyId)
        {
            JsonResult result;
            var response = HomepageTemplateService.GetHomepageTemplateList(GetCompanyId(companyId));
            if (response != null && response.Count > 0)
            {
                result = Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            else
            {
                result = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return result;
        }

        /// <summary>
        /// Deletes the homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Deleted Status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult DeleteHomepageTemplate(int homepageTemplateId, int? companyId)
        {
            ActionResult result;
            var request = new DeleteHomepageTemplateRequest { CompanyId = GetCompanyId(companyId), HomepageTemplateId = homepageTemplateId };
            var response = HomepageTemplateService.DeleteHomepageTemplate(request);
            if (string.Equals(response, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
            {
                result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                result = Json(LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return result;
        }

        /// <summary>
        /// Loads the add dossier on personal homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// List of dossier on personal home page template partial view.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadAddDossierOnPersonalHomepageTemplate(int homepageTemplateId, int? companyId)
        {
            ActionResult result;
            if (SessionManager.UserId.HasValue)
            {
                var request = new AddToHomepageTemplateDossierRequest
                {
                    UserId = SessionManager.UserId.Value,
                    CompanyId = GetCompanyId(companyId),
                    HomepageTemplateId = homepageTemplateId,
                    UserRoles = SessionManager.UserRoles
                };
                var response = HomepageTemplateDossierService.GetAddToHomepageTemplateDossierList(request);
                if (string.Equals(response.Status, ResponseStatus.MaxLimitReached, StringComparison.OrdinalIgnoreCase))
                {
                    result = PartialView(PartialViewPath.MaxLimitReachOnPersonalHomepage, PersonalHomepageHelper.GetMaximumLimitReachedViewModel(WidgetType.Dossier));
                }
                else
                {
                    var model = new AddDossierOnPersonalHomepageViewModel();
                    model.DossierInfo.AddRange(response.AddToHomepageDossierListResponse);
                    if (!(model.DossierInfo.HasItem() && model.DossierInfo.Count > 0))
                    {
                        model = new AddDossierOnPersonalHomepageViewModel { FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.HomepageNoDossierFoundMessage } };
                    }
                    result = PartialView(PartialViewPath.AddDossierOnPersonalHomepage, model);
                }
            }
            else
            {
                result = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return result;
        }

        /// <summary>
        /// Loads the add awareness on personal homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns list of awareness items to add on home page template
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadAddCustomFilterOnHomepageTemplate(int homepageTemplateId, int? companyId, int? siteId)
        {
            ActionResult result;
            if (SessionManager.UserId.HasValue)
            {
                var request = new AddToHomepageTemplateAwarenessRequest
                {
                    UserId = SessionManager.UserId.Value,
                    CompanyId = GetCompanyId(companyId),
                    HomepageTemplateId = homepageTemplateId,
                    UserRoleList = SessionManager.UserRoles,
                    SiteId = siteId.HasValue ? siteId.Value : SubSiteManager.GetSubSiteId(SubSiteCode)
                };
                var response = HomepageTemplateCustomFilterService.GetCustomFilters(request);
                if (response != null && string.Equals(response.Status, ResponseStatus.MaxLimitReached, StringComparison.OrdinalIgnoreCase))
                {
                    result = PartialView(PartialViewPath.MaxLimitReachOnPersonalHomepage, PersonalHomepageHelper.GetMaximumLimitReachedViewModel(WidgetType.Awareness));
                }
                else
                {
                    result = GetAddCustomFilterOnPersonalHomepageTemplate(response);
                }
            }
            else
            {
                result = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return result;
        }

        /// <summary>
        /// Adds the dossier on homepage template.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns add dossier status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult AddDossierOnHomepageTemplate(AddHomepageTemplateDossierRequest request)
        {
            ActionResult result;
            request.CompanyId = GetCompanyId(request.CompanyId);
            var response = HomepageTemplateDossierService.AddHomepageTemplateDossier(request);
            if (response.IsEqualWithoutCase(ResponseStatus.MaxLimitReached))
            {
                result = GetAddDossierOnPersonalHomepageViewModel(TextResources.HomepageMaximumLimitForDossierReachedMessage);
            }
            else if (!string.IsNullOrWhiteSpace(response) && string.Equals(response, ResponseStatus.AlreadyExist))
            {
                result = GetAddDossierOnPersonalHomepageViewModel(TextResources.HomepageTemplateDossierAlreadyAdded);
            }
            else if (!string.IsNullOrWhiteSpace(response) && string.Equals(response, ResponseStatus.NoAccess))
            {
                result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                result = Json(LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return result;
        }

        /// <summary>
        /// Gets the homepage template dossier list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of dossier added on home page template
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetHomepageTemplateDossierList(int homepageTemplateId, int? companyId)
        {
            JsonResult dossierActionResult;
            var request = new HomepageTemplateDossierListRequest { CompanyId = GetCompanyId(companyId), HomepageTemplateId = homepageTemplateId };
            var response = HomepageTemplateDossierService.GetHomepageTemplateDossierList(request);
            if (response != null && response.Count > 0)
            {
                dossierActionResult = Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            else
            {
                dossierActionResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return dossierActionResult;
        }

        /// <summary>
        /// Deletes the dossier of homepage template.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns deleted dossier status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult DeleteHomepageTemplateDossier(DeleteHomepageTemplateDossierRequest request)
        {
            ActionResult result;
            request.CompanyId = GetCompanyId(request.CompanyId);
            var response = HomepageTemplateDossierService.DeleteHomepageTemplateDossier(request);
            if (string.Equals(response, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
            {
                result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                result = Json(LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return result;
        }

        /// <summary>
        /// Loads the add awareness on personal homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns list of awareness items to add on home page template
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadAddAwarenessOnPersonalHomepageTemplate(int homepageTemplateId, int? companyId, int? siteId)
        {
            ActionResult result;
            if (SessionManager.UserId.HasValue)
            {
                var request = new AddToHomepageTemplateAwarenessRequest
                {
                    UserId = SessionManager.UserId.Value,
                    CompanyId = GetCompanyId(companyId),
                    HomepageTemplateId = homepageTemplateId,
                    UserRoleList = SessionManager.UserRoles,
                    SiteId = siteId.HasValue ? siteId.Value : SubSiteManager.GetSubSiteId(SubSiteCode)
                };
                var response = HomepageTemplateAwarenessService.GetAddToHomepageTemplateAwarenessList(request);
                if (response != null && string.Equals(response.Status, ResponseStatus.MaxLimitReached, StringComparison.OrdinalIgnoreCase))
                {
                    result = PartialView(PartialViewPath.MaxLimitReachOnPersonalHomepage, PersonalHomepageHelper.GetMaximumLimitReachedViewModel(WidgetType.Awareness));
                }
                else
                {
                    result = GetAddAwarenessOnPersonalHomepageTemplate(response);
                }
            }
            else
            {
                result = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return result;
        }

        /// <summary>
        /// Adds the awareness on homepage template.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>
        /// Returns add awareness status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult AddAwarenessOnHomepageTemplate(AddHomepageTemplateAwarenessRequest model)
        {
            ActionResult result;
            model.CompanyId = GetCompanyId(model.CompanyId);
            var response = HomepageTemplateAwarenessService.AddHomepageTemplateAwareness(model);
            if (!string.IsNullOrWhiteSpace(response) && response.IsEqualWithoutCase(ResponseStatus.MaxLimitReached))
            {
                result = Json(LightBoxResult.GetResult(false, false, false, TextResources.PersonalHomepageMaximumLimitForAwarenessReachedMessage), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else if (!string.IsNullOrWhiteSpace(response) && string.Equals(response, ResponseStatus.NoAccess))
            {
                result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                result = Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return result;
        }

        /// <summary>
        /// Adds the awareness on homepage template.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>
        /// Returns add awareness status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult AddCustomFilterOnHomepageTemplate(AddToHomepageTemplateAwarenessRequest model)
        {
            ActionResult result;
            model.CompanyId = GetCompanyId(model.CompanyId);
            var response = HomepageTemplateCustomFilterService.Add(model);
            if (!string.IsNullOrWhiteSpace(response) && response.IsEqualWithoutCase(ResponseStatus.MaxLimitReached))
            {
                result = Json(LightBoxResult.GetResult(false, false, false, TextResources.PersonalHomepageMaximumLimitForAwarenessReachedMessage), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else if (!string.IsNullOrWhiteSpace(response) && string.Equals(response, ResponseStatus.NoAccess))
            {
                result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                result = Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return result;
        }

        /// <summary>
        /// Deletes the homepage template awareness.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns deleted awareness status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult DeleteHomepageTemplateAwareness(DeleteHomepageTemplateAwarenessRequest request)
        {
            ActionResult result;
            request.CompanyId = GetCompanyId(request.CompanyId);
            var response = HomepageTemplateAwarenessService.DeleteHomepageTemplateAwareness(request);
            if (string.Equals(response, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
            {
                result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                result = Json(LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return result;
        }

        /// <summary>
        /// Gets the homepage template awareness list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of awareness added on home page template
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetHomepageTemplateAwarenessList(int homepageTemplateId, int? companyId)
        {
            JsonResult awarenessResult;
            var request = new HomepageTemplateAwarenessListRequest { CompanyId = GetCompanyId(companyId), HomepageTemplateId = homepageTemplateId };
            var response = HomepageTemplateAwarenessService.GetHomepageTemplateAwarenessList(request);
            if (response != null && response.Count > 0)
            {
                awarenessResult = Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            else
            {
                awarenessResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return awarenessResult;
        }

        /// <summary>
        /// Gets the homepage template custom filter list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of custom filter added on home page template
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetHomepageTemplateCustomFilterList(int homepageTemplateId, int? companyId)
        {
            JsonResult awarenessResult;
            var request = new AddToHomepageTemplateCustomFilterRequest { CompanyId = GetCompanyId(companyId), HomepageTemplateId = homepageTemplateId };
            var response = HomepageTemplateCustomFilterService.GetHomepageTemplateCustomFilters(request);
            if (response != null && response.Count > 0)
            {
                awarenessResult = Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            else
            {
                awarenessResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return awarenessResult;
        }

        /// <summary>
        /// Deletes the homepage template custom filter.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns deleted custom filter status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult DeleteHomepageTemplateCustomFilter(AddToHomepageTemplateCustomFilterRequest request)
        {
            ActionResult result;
            request.CompanyId = GetCompanyId(request.CompanyId);
            var response = HomepageTemplateCustomFilterService.Delete(request);
            if (string.Equals(response, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
            {
                result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                result = Json(LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return result;
        }

        /// <summary>
        /// Adds the source on homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="titleId">The title identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns added source status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult AddSourceOnHomepageTemplate(int homepageTemplateId, int titleId, int siteId)
        {
            ActionResult result = null;
            var requestData = new AddHomepageTemplateSourceRequest
            {
                TitleId = titleId,
                HomepageTemplateId = homepageTemplateId,
                SiteId = siteId
            };
            var response = HomepageTemplateSourceService.AddHomepageTemplateSource(requestData);
            if (response.IsEqualWithoutCase(ResponseStatus.MaxLimitReached))
            {
                result = GetAddSourceOnPersonalHomepageViewModel(TextResources.HomepageMaximumLimitForSourceReachedMessage, MessageType.Error, false);
            }
            else if (string.Equals(response, ResponseStatus.SourceAlreadyExist))
            {
                result = GetAddSourceOnPersonalHomepageViewModel(TextResources.HomepageSourceAlreadyAddedMessage, MessageType.Error, false);
            }
            else if (string.Equals(response, ResponseStatus.Success))
            {
                result = GetAddSourceOnPersonalHomepageViewModel(TextResources.HomepageSourceSuccessMessage, MessageType.Success, true);
            }
            return result;
        }

        /// <summary>
        /// Deletes the homepage template awareness.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="titleId">The title identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns deleted source status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult DeleteHomepageTemplateSource(int homepageTemplateId, int titleId, int siteId, int? companyId)
        {
            var request = new DeleteHomepageTemplateSourceRequest { HomepageTemplateId = homepageTemplateId, TitleId = titleId, SiteId = siteId, CompanyId = GetCompanyId(companyId) };
            HomepageTemplateSourceService.DeleteHomepageTemplateSource(request);
            return Json(new { success = true });
        }

        /// <summary>
        /// Gets the homepage template source list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of sources
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetHomepageTemplateSourceList(int homepageTemplateId, int? companyId)
        {
            JsonResult result;
            var requestData = new HomepageTemplateSourceRequest
            {
                HomepageTemplateId = homepageTemplateId,
                LoggedInUserId = SessionManager.UserId ?? 0,
                CompanyId = GetCompanyId(companyId)
            };
            var response = HomepageTemplateSourceService.GetHomepageTemplateSourceList(requestData);
            if (response != null && response.Count > 0)
            {
                result = Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            else
            {
                result = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return result;
        }

        /// <summary>
        /// Loads the source on personal homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns source selection view
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadSourceOnPersonalHomepageTemplate(int homepageTemplateId)
        {
            return LoadSourceOnPersonalHomepageTemplateResult(homepageTemplateId);
        }

        /// <summary>
        /// Backs to source on personal homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns source selection view
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult BackToSourceOnPersonalHomepageTemplate(int homepageTemplateId)
        {
            return LoadSourceOnPersonalHomepageTemplateResult(homepageTemplateId);
        }

        /// <summary>
        /// Gets the selected source data by search text.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns source list
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetSelectedSourceDataBySearchText(string searchText, int siteId, int? companyId)
        {
            var request = new SourceDataRequest { SearchText = searchText, CallFrom = CommonConstants.HomepageTemplate, SiteId = siteId, CompanyId = GetCompanyId(companyId) };
            var model = PersonalHomepageHelper.GetSelectedSourceDataBySearchText(request, UiCultureCode);
            return PartialView(PartialViewPath.AddSourceOnPersonalHomepage, model);
        }

        /// <summary>
        /// Gets the selected source type data.
        /// </summary>
        /// <param name="displayMode">The display mode.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns source list
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetSelectedSourceTypeData(string displayMode, int siteId, int? companyId)
        {
            var request = new SourceDataRequest { DisplayMode = displayMode, CallFrom = CommonConstants.HomepageTemplate, SiteId = siteId, CompanyId = GetCompanyId(companyId) };
            var model = PersonalHomepageHelper.GetSelectedSourceTypeData(request, UiCultureCode);
            return PartialView(PartialViewPath.AddSourceOnPersonalHomepage, model);
        }

        /// <summary>
        /// Gets the selected source data by group identifier and display mode.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns source list
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult GetSelectedSourceDataByGroupIdAndDisplayMode(SourceDataRequest request)
        {
            request.CompanyId = GetCompanyId(request.CompanyId);
            request.CallFrom = CommonConstants.HomepageTemplate;
            var sourceResponse = PersonalHomepageHelper.GetSourceData(request, UiCultureCode);
            return Json(LightBoxResult.GetResult(true, false, false, sourceResponse), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the share template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns share template view
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadShareTemplate(int? homepageTemplateId, int? companyId)
        {
            ActionResult result;
            if (homepageTemplateId.HasValue)
            {
                var selectedCompanyId = GetCompanyId(companyId);
                var response = HomepageTemplateService.LoadSharedHomepageTemplate(homepageTemplateId.Value, selectedCompanyId);
                if (response != null && response.Status != ResponseStatus.NoAccess)
                {
                    var model = new ShareTemplateViewModel
                    {
                        Id = response.Id,
                        SharingType = response.SharingType,
                        TemplateName = response.TemplateName,
                        IsShowThreeColumnsOnPhp = response.IsShowThreeColumnsOnPhp,
                        CompanyId = selectedCompanyId
                    };
                    model.SharingList.AddRange(response.SharingList);
                    result = PartialView(PartialViewPath.ShareTemplate, model);
                }
                else
                {
                    result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
            }
            else
            {
                var model = new ShareTemplateViewModel
                {
                    SharingType = SharingTypes.Private
                };
                result = PartialView(PartialViewPath.ShareTemplate, model);
            }
            return result;
        }

        /// <summary>
        /// Saves the share template.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns save share template status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveShareTemplate(ShareTemplateViewModel request)
        {
            ActionResult result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            if (ModelState.IsValid)
            {
                var homepageTemplateRequest = Mapper.Map<ShareTemplateViewModel, HomepageTemplateRequest>(request);
                homepageTemplateRequest.CompanyId = GetCompanyId(request.CompanyId);
                if (homepageTemplateRequest.SharingType == SharingTypes.Group && !(homepageTemplateRequest.SharingList.HasItem()))
                {
                    homepageTemplateRequest.SharingType = SharingTypes.Private;
                }
                var response = HomepageTemplateService.SaveHomepageTemplate(homepageTemplateRequest);
                result = GetSaveShareTemplateResponse(response, request.SharingType);
            }
            return result;
        }

        /// <summary>
        /// Automatics the complete user department list.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return list of User Department
        /// </returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult AutoCompleteUserDepartmentList(string query, int? companyId)
        {
            AutoCompleteResultsAdvance result = null;
            if (SessionManager.UserId.HasValue)
            {
                var suggestionsEmailList = HomepageTemplateService.GetUserAndDepartmentAutoCompleteListForTemplate(query, SessionManager.UserId.Value, GetCompanyId(companyId));
                var autoCompleteSuggestionlist = new List<AutoCompleteSuggestion>();
                if (suggestionsEmailList.HasItem())
                {
                    autoCompleteSuggestionlist.AddRange(suggestionsEmailList.Select(items => new AutoCompleteSuggestion
                    {
                        Value = items.Text,
                        Data = items.Value,
                        ItemType = items.ItemType,
                        UserStatus = items.UserStatus,
                        DisplayText = items.DisplayText
                    }));
                }
                result = new AutoCompleteResultsAdvance
                {
                    Query = query,
                    Suggestions = autoCompleteSuggestionlist
                };
            }
            return new JsonNetActionResult(result);
        }

        /// <summary>
        /// Applies the template.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="templateId">The template identifier.</param>
        /// <param name="applyHomepageTemplateScope">The apply homepage template scope.</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ApplyTemplate(int? companyId, int templateId, int applyHomepageTemplateScope)
        {
            var request = new ApplyTemplateRequest
            {
                CompanyId = GetCompanyId(companyId),
                ApplyHomepageTemplateScope = applyHomepageTemplateScope,
                HomepageTemplateId = templateId
            };
            var status = HomepageTemplateService.ApplyHomepageTemplateChanges(request);
            return Json(LightBoxResult.GetResult(true, true, false, status), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the configuration widgets for template.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns>Return the template widget layout</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadConfigWidgetsForTemplate(int templateId)
        {
            var widgetPositionConfigureViewModel = new WidgetPositionTemplateViewModel
            {
                HomepageLayoutColumns = HomepageWidgetTemplatePositionServiceProxy.GetHomepageLayoutColumnsByTemplateId(templateId),
                TemplateId = templateId
            };
            return PartialView(PartialViewPath.ConfigureWidgetsOnPersonalHomepageTemplate, widgetPositionConfigureViewModel);
        }

        /// <summary>
        /// Gets the homepage widgets position by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns>>Return the template collection of details</returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetHomepageWidgetsPositionByTemplateId(int templateId)
        {
            var homepageWidgetsPosition = HomepageWidgetTemplatePositionServiceProxy.GetHomepageWidgetsPositionByTemplateId(templateId);
            if (homepageWidgetsPosition.HasItem())
            {
                return Json(homepageWidgetsPosition, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Saves the widgets position.
        /// </summary>
        /// <param name="homepageWidgetPositions">The homepage widget positions.</param>
        /// <param name="templateId">The template identifier.</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveWidgetsPosition(ICollection<HomepageTemplateWidgetPosition> homepageWidgetPositions, int templateId)
        {
            if (homepageWidgetPositions.HasItem())
            {
                var configureWidgetsPositionRequest = new ConfigureTemplateWidgetsPositionRequest()
                {
                    TemplateId = templateId
                };
                configureWidgetsPositionRequest.HomepageTemplateWidgetsPosition.AddRange(homepageWidgetPositions);
                HomepageWidgetTemplatePositionServiceProxy.SaveWidgetsPosition(configureWidgetsPositionRequest);
                return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the changes for add RSS feed.
        /// </summary>
        /// <returns>Action Messages respectively.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveAddRssFeedOnPersonalHomepage(AddRssFeedOnPersonalHomepageTemplateViewModel addRssFeedOnPersonalHomepageViewModel)
        {
            ActionResult rssFeedOnActionResult;
            if (ModelState.IsValid && SessionManager.UserId.HasValue && addRssFeedOnPersonalHomepageViewModel != null)
            {
                var feedUrl = addRssFeedOnPersonalHomepageViewModel.FeedUrl.Replace(" ", "+");
                if (Regex.IsMatch(feedUrl, UrlRegex.Rss, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60)))
                {
                    var requestData = new HomepageRssFeedTemplateRequest
                    {
                        HomepageTemplateId = addRssFeedOnPersonalHomepageViewModel.HomepageTemplateId,
                        FeedUrl = feedUrl,
                        MaxFeed = RssFeedCountOptions.Contains(addRssFeedOnPersonalHomepageViewModel.MaxFeed) ? addRssFeedOnPersonalHomepageViewModel.MaxFeed : RssFeedCountOptions.Select(x => x).FirstOrDefault(),
                        Id = addRssFeedOnPersonalHomepageViewModel.Id ?? 0,
                        Name = !string.IsNullOrWhiteSpace(addRssFeedOnPersonalHomepageViewModel.Name) ? addRssFeedOnPersonalHomepageViewModel.Name.Trim() : null
                    };
                    var response = RssService.Save(requestData);
                    if (response.IsEqualWithoutCase(ResponseStatus.RssFeedUrlAlreadyExist))
                    {
                        addRssFeedOnPersonalHomepageViewModel.FrontEndActionMessageViewModel = new ActionMessageViewModel
                        {
                            MessageType = MessageType.Error,
                            Message = TextResources.AddRssFeedUrlAlreadyExistMessage
                        };
                        addRssFeedOnPersonalHomepageViewModel.RssFeedCount = RssFeedCountOptions;
                        rssFeedOnActionResult = Json(LightBoxResult.GetResult(true, false, false, ResponseStatus.RssFeedUrlAlreadyExist));
                    }
                    else if (response.IsEqualWithoutCase(ResponseStatus.InError))
                    {
                        addRssFeedOnPersonalHomepageViewModel.FrontEndActionMessageViewModel = new ActionMessageViewModel
                        {
                            MessageType = MessageType.Error,
                            Message = TextResources.AddRssFeedInvalidUrl
                        };
                        addRssFeedOnPersonalHomepageViewModel.RssFeedCount = RssFeedCountOptions;
                        rssFeedOnActionResult = Json(LightBoxResult.GetResult(true, false, false, ResponseStatus.InError));
                    }
                    else if (response.IsEqualWithoutCase(ResponseStatus.RssMaximumLimitReached))
                    {
                        addRssFeedOnPersonalHomepageViewModel.FrontEndActionMessageViewModel = new ActionMessageViewModel
                        {
                            MessageType = MessageType.Error,
                            Message = TextResources.AddRssFeedMaximumLimitReachedMessage
                        };
                        addRssFeedOnPersonalHomepageViewModel.RssFeedCount = RssFeedCountOptions;
                        rssFeedOnActionResult = Json(LightBoxResult.GetResult(true, false, false, ResponseStatus.RssMaximumLimitReached));
                    }
                    else
                    {
                        rssFeedOnActionResult = Json(LightBoxResult.GetResult(true, false, false, FrontEndHomepageSection.Rss.ToString()), ContentType.ApplicationJson, Encoding.UTF8);
                    }
                }
                else
                {
                    addRssFeedOnPersonalHomepageViewModel.FrontEndActionMessageViewModel = new ActionMessageViewModel
                    {
                        MessageType = MessageType.Error,
                        Message = TextResources.AddRssFeedInvalidUrlMessage
                    };
                    addRssFeedOnPersonalHomepageViewModel.RssFeedCount = RssFeedCountOptions;
                    rssFeedOnActionResult = Json(LightBoxResult.GetResult(true, false, false, "InvalidUrl"));
                }
            }
            else
            {
                rssFeedOnActionResult = Json(LightBoxResult.GetResult(false, false, false));

            }
            return rssFeedOnActionResult;
        }

        /// <summary>
        /// Gets the homepage template Rss list.
        /// </summary>
        /// <param name="homepageTemplateId">The Rss identifier.</param>
        /// <returns>
        /// Returns list of custom filter added on Rss template
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetHomepageTemplateRssList(int homepageTemplateId)
        {
            JsonResult awarenessResult;
            var request = new HomepageRssFeedTemplateRequest { HomepageTemplateId = homepageTemplateId };
            var response = RssService.GetRssFeeds(request);
            if (response != null && response.Count > 0)
            {
                awarenessResult = Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            else
            {
                awarenessResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return awarenessResult;
        }

        /// <summary>
        /// Deletes the homepage template rss filter.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns deleted rss filter status
        /// </returns>
        /// 
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult Delete(HomepageRssFeedTemplateRequest request)
        {
            ActionResult result;
            var response = RssService.Delete(request);
            if (string.Equals(response, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
            {
                result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                result = Json(LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return result;
        }

        /// <summary>
        /// Loads the add custom link lightbox.
        /// </summary>
        /// <returns>Returns partial view for add/edit custom link</returns>
        public ActionResult LoadAddCustomLinkLightBox()
        {
            var customLinkViewModel = new CustomLinkTemplateViewModel();
            return PartialView(PartialViewPath.AddCustomLinkAdminOnPersonalHomepage, customLinkViewModel);
        }

        /// <summary>
        /// Load ApplyTemplate LightBox
        /// </summary>
        /// <returns></returns>
        public ActionResult LoadApplyTemplateLightBox(int homepageTemplateId)
        {
            ViewData["Id"] = homepageTemplateId;
            return PartialView(PartialViewPath.ApplyTemplate);
        }

        /// <summary>
        /// Saves the custom link.
        /// </summary>
        /// <param name="customLinkViewModel">The custom link view model.</param>
        /// <returns>Returns action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveHomepageTemplateCustomLink(CustomLinkTemplateViewModel customLinkViewModel)
        {
            if (customLinkViewModel != null && ModelState.IsValid)
            {
                var customLinkUrl = customLinkViewModel.Url.Replace(" ", "+");
                if (Regex.IsMatch(customLinkUrl, UrlRegex.Url, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60)))
                {
                    var requestData = new CustomLinkTemplateRequest
                    {
                        Id = customLinkViewModel.Id,
                        HomepageTemplateId = customLinkViewModel.HomepageTemplateId,
                        Name = customLinkViewModel.Name.Trim(),
                        Url = customLinkViewModel.Url,
                    };
                    var response = CustomLinkService.Save(requestData);
                    if (response != null && string.Equals(response, ResponseStatus.CustomLinkMaximumLimitReached, StringComparison.OrdinalIgnoreCase))
                    {
                        var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.CustomLinkMaximumLimitReachedMessage };
                        customLinkViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                        return Json(LightBoxResult.GetResult(true, false, false, ResponseStatus.RssMaximumLimitReached));
                    }
                    if (response != null && string.Equals(response, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        return Json(LightBoxResult.GetResult(true, false, false, FrontEndHomepageSection.CustomLink.ToString()), ContentType.ApplicationJson, Encoding.UTF8);
                    }
                }
                else
                {
                    customLinkViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                    {
                        MessageType = MessageType.Error,
                        Message = TextResources.CustomLinkUrlInvalidMessage
                    };
                    return Json(LightBoxResult.GetResult(true, false, false, "InvalidUrl"));
                }
            }
            return Json(LightBoxResult.GetResult(false, false, false));
        }

        /// <summary>
        /// Gets the homepage template CustomLink List.
        /// </summary>
        /// <param name="homepageTemplateId">The Rss identifier.</param>
        /// <returns>
        /// Returns list of custom filter added on CustomLink template
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetHomepageTemplateCustomLinkList(int homepageTemplateId)
        {
            JsonResult awarenessResult;
            var request = new CustomLinkTemplateRequest { HomepageTemplateId = homepageTemplateId };
            var response = CustomLinkService.GetCustomLinks(request);
            if (response != null && response.Count > 0)
            {
                awarenessResult = Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            else
            {
                awarenessResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            }
            return awarenessResult;
        }

        /// <summary>
        /// Deletes the homepage template custom filter.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns deleted custom filter status
        /// </returns>
        /// 
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult DeleteHomepageTemplateCustomLink(CustomLinkTemplateRequest request)
        {
            ActionResult result;
            var response = CustomLinkService.Delete(request);
            if (string.Equals(response, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
            {
                result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                result = Json(LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return result;
        }

        #endregion

        #region Methods
        /// <summary>
        /// Gets the company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns selected company id
        /// </returns>
        private static int GetCompanyId(int? companyId)
        {
            var selectedCompanyId = SessionManager.CompanyId ?? 0;
            if (IsUserAdmin())
            {
                selectedCompanyId = companyId ?? 0;
            }
            return selectedCompanyId;
        }

        /// <summary>
        /// Gets the sub site list.
        /// </summary>
        /// <returns>
        /// Returns Sub Site List
        /// </returns>
        private List<SelectListItem> GetSubSiteList()
        {
            var listItems = new List<SelectListItem>();
            if (SessionManager.UserId.HasValue && SessionManager.UserId.Value > 0)
            {
                var subSites = UserSettingService.GetAccessibleSubSites(SessionManager.UserId.Value);
                if (subSites.HasItem())
                {
                    listItems.AddRange(subSites.Select(subSite => new SelectListItem
                    {
                        Text = subSite.Name,
                        Value = subSite.Id.ToString(CultureInfo.InvariantCulture),
                        Selected = subSite.Code.Equals(SubSiteCode)
                    }));
                }
            }
            return listItems;
        }

        /// <summary>
        /// Determines whether is user admin.
        /// </summary>
        /// <returns>true for admin user else false</returns>
        private static bool IsUserAdmin()
        {
            return UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator });
        }

        /// <summary>
        /// Gets the add dossier on personal homepage view model.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <returns>
        /// Returns add dossier on personal homepage view model
        /// </returns>
        private ActionResult GetAddDossierOnPersonalHomepageViewModel(string message)
        {
            var addDossierOnPersonalHomepageViewModel = new AddDossierOnPersonalHomepageViewModel
            {
                FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Error,
                    Message = message
                }
            };
            return Json(LightBoxResult.GetResult(false, false, false, addDossierOnPersonalHomepageViewModel), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the add awareness on personal homepage template.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns list of awareness items to add on home page template
        /// </returns>
        private ActionResult GetAddAwarenessOnPersonalHomepageTemplate(AddAwarenessToHomepageTemplateResponse response)
        {
            ActionResult result;
            ViewBag.SubSiteList = GetSubSiteList();
            if (response != null && string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                var addAwarenessOnPersonalHomePageViewModel = new List<AddAwarenessOnPersonalHomepageViewModel>();
                if (response.AddToHomepageTemplateAwarenessListResponse.HasItem() && response.AddToHomepageTemplateAwarenessListResponse.Count > 0)
                {
                    addAwarenessOnPersonalHomePageViewModel = response.AddToHomepageTemplateAwarenessListResponse.Select(responseItem => new AddAwarenessOnPersonalHomepageViewModel
                    {
                        Id = responseItem.Id,
                        Name = responseItem.Name,
                        AwarenessType = responseItem.AwarenessType,
                    }).ToList();
                }
                result = PartialView(PartialViewPath.AddAwarenessOnPersonalHomepage, addAwarenessOnPersonalHomePageViewModel);
            }
            else
            {
                var addAwarenessOnPersonalHomePageViewModel = new List<AddAwarenessOnPersonalHomepageViewModel>();
                result = PartialView(PartialViewPath.AddAwarenessOnPersonalHomepage, addAwarenessOnPersonalHomePageViewModel);
            }
            return result;
        }

        /// <summary>
        /// Gets the add awareness on personal homepage template.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns list of awareness items to add on home page template
        /// </returns>
        private ActionResult GetAddCustomFilterOnPersonalHomepageTemplate(AddAwarenessToHomepageTemplateResponse response)
        {
            ActionResult result;
            ViewBag.SubSiteList = GetSubSiteList();
            if (response != null && string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                var addAwarenessOnPersonalHomePageViewModel = new List<AddAwarenessOnPersonalHomepageViewModel>();
                if (response.AddToHomepageTemplateAwarenessListResponse.HasItem() && response.AddToHomepageTemplateAwarenessListResponse.Count > 0)
                {
                    addAwarenessOnPersonalHomePageViewModel = response.AddToHomepageTemplateAwarenessListResponse.Select(responseItem => new AddAwarenessOnPersonalHomepageViewModel
                    {
                        Id = responseItem.Id,
                        Name = responseItem.Name,
                        AwarenessType = responseItem.AwarenessType,
                    }).ToList();
                }
                result = PartialView(PartialViewPath.CustomFilterOnAdminPersonalHomepage, addAwarenessOnPersonalHomePageViewModel);
            }
            else
            {
                var addAwarenessOnPersonalHomePageViewModel = new List<AddAwarenessOnPersonalHomepageViewModel>();
                result = PartialView(PartialViewPath.CustomFilterOnAdminPersonalHomepage, addAwarenessOnPersonalHomePageViewModel);
            }
            return result;
        }

        /// <summary>
        /// Gets the save share template response.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <returns>
        /// Returns save share template response result
        /// </returns>
        private ActionResult GetSaveShareTemplateResponse(SaveHomepageTemplateResponse response, int sharingType)
        {
            ActionResult result = null;
            if (response != null && string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                result = Json(LightBoxResult.GetResult(true, true, false, response.HomepageTemplateId), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else if (response != null && string.Equals(response.Status, ResponseStatus.PersonalHomepageTemplateAlreadyExist, StringComparison.OrdinalIgnoreCase))
            {
                result = Json(LightBoxResult.GetResult(false, false, false, TextResources.HomepageTemplateTemplateNameAlreadyExist), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else if (response != null && string.Equals(response.Status, ResponseStatus.AlreadyExist, StringComparison.OrdinalIgnoreCase))
            {
                var message = string.Empty;
                if (sharingType == SharingTypes.Group)
                {
                    message = TextResources.HomepageTemplateTemplateAlreadyApplied + string.Join(", ", response.AlreadyAddedUserAndDepartmentList);
                }
                else if (sharingType == SharingTypes.Company)
                {
                    message = TextResources.HomepageTemplateCompanyTemplateAlreadyExist;
                }
                result = Json(LightBoxResult.GetResult(false, false, false, message), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else if (response != null && string.Equals(response.Status, ResponseStatus.Invalid, StringComparison.OrdinalIgnoreCase))
            {
                result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return result;
        }

        /// <summary>
        /// Gets the add source on personal homepage view model.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="messageType">Type of the message.</param>
        /// <param name="status">if set to <c>true</c> [status].</param>
        /// <returns>
        /// Returns added source status
        /// </returns>
        private ActionResult GetAddSourceOnPersonalHomepageViewModel(string message, MessageType messageType, bool status)
        {
            var addSourceOnPersonalHomepageViewModel = new AddSourceOnPersonalHomepageViewModel
            {
                FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = messageType,
                    Message = message
                }
            };
            return Json(LightBoxResult.GetResult(status, false, false, addSourceOnPersonalHomepageViewModel), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the source on personal homepage template result.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns source selection view
        /// </returns>
        private ActionResult LoadSourceOnPersonalHomepageTemplateResult(int homepageTemplateId)
        {
            ActionResult result;
            var sourceResponse = new AddSourceOnPersonalHomepageViewModel { SearchText = TextResources.Search, IsAllowSearchText = true };
            var isLimitReached = HomepageTemplateSourceService.CheckMaxLimitReachedToAddSourceOnPersonalHomepageTemplate(homepageTemplateId);
            if (isLimitReached)
            {
                result = PartialView(PartialViewPath.MaxLimitReachOnPersonalHomepage, PersonalHomepageHelper.GetMaximumLimitReachedViewModel(WidgetType.Bronnen));
            }
            else
            {
                ViewBag.SubSiteList = GetSubSiteList();
                result = PartialView(PartialViewPath.AddSourceOnPersonalHomepage, sourceResponse);
            }
            return result;
        }

        /// <summary>
        /// Opens the add RSS Feed lightbox.
        /// </summary>
        /// <returns>add RSS Feed partial view</returns>

        public ActionResult LoadAddRssFeedOnPersonalHomepage(int homepageTemplateId)
        {
            var addRssFeedViewModel = new AddRssFeedOnPersonalHomepageTemplateViewModel
            {
                RssFeedCount = RssFeedCountOptions,
                HomepageTemplateId = homepageTemplateId
            };
            return PartialView(PartialViewPath.AddRssAdminFeedOnPersonalHomepage, addRssFeedViewModel);
        }

        /// <summary>
        /// Determines whether it is company administrator.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if is company administrator; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsCompanyAdministrator()
        {
            return UserRoleManagement.IsAccessible(new List<string> { UserRole.CompanyAdministrator });
        }

        #endregion
    }
}
