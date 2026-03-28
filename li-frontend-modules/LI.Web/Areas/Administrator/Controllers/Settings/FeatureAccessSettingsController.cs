using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Settings;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Settings;
using LI.ServiceProxy.User;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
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
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Areas.Administrator.Controllers.Settings
{
    /// <summary>
    /// Feature Access Setting Controller
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class FeatureAccessSettingsController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The feature setting service
        /// </summary>
        private IFeatureAccessSettingsServiceProxy _featuresSettingService;

        /// <summary>
        /// The company management service
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        /// <summary>
        /// The user management service proxy
        /// </summary>
        private IUserManagementServiceProxy _userManagementServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the features setting service.
        /// </summary>
        /// <value>
        /// The features setting service.
        /// </value>
        public IFeatureAccessSettingsServiceProxy FeaturesSettingService
        {
            get
            {
                return _featuresSettingService ?? (_featuresSettingService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IFeatureAccessSettingsServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _featuresSettingService = value; }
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
                return _companyManagementService ?? (_companyManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _companyManagementService = value; }
        }

        /// <summary>
        /// Gets or sets the user management service proxy.
        /// </summary>
        /// <value>
        /// The user management service proxy.
        /// </value>
        public IUserManagementServiceProxy UserManagementServiceProxy
        {
            get
            {
                return _userManagementServiceProxy ?? (_userManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _userManagementServiceProxy = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <returns>Returns View</returns>
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Gets the features.
        /// </summary>
        /// <returns>Returns the list of Features</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetFeatures()
        {
            var response = FeaturesSettingService.GetFeatures();
            return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the edit feature access light box.
        /// </summary>
        /// <param name="featureAccessSettingViewModel">The feature access setting view model.</param>
        /// <returns>Returns the partial view EditFeatureAccess</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadEditFeatureAccessLightBox(FeatureAccessSettingViewModel featureAccessSettingViewModel)
        {
            if (featureAccessSettingViewModel != null)
            {
                return PartialView(PartialViewPath.EditFeatureAccess, featureAccessSettingViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the feature access.
        /// </summary>
        /// <param name="featureAccessSettingViewModel">The feature access setting view model.</param>
        /// <returns>Returns to Index view is status Success</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult SaveFeatureAccess(FeatureAccessSettingViewModel featureAccessSettingViewModel)
        {
            if (featureAccessSettingViewModel != null)
            {
                var featureAccessSettingsContent = new FeatureAccessSettingData
                {
                    Id = featureAccessSettingViewModel.Id,
                    Feature = featureAccessSettingViewModel.Name,
                    FeatureCode = featureAccessSettingViewModel.Code,
                    Remarks = featureAccessSettingViewModel.Remarks,
                    IsEnabled = featureAccessSettingViewModel.Enabled,
                    ModifiedOn = DateTime.Now,
                    ModifiedBy = SessionManager.UserId,
                    ActivateForAllUsers = featureAccessSettingViewModel.ActivateForAllUsers
                };
                var status = FeaturesSettingService.SaveFeatureAccess(featureAccessSettingsContent);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Redirect("~/Administrator/FeatureAccessSettings");
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Gets the companies by feature identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of companies accessing the given feature</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetCompaniesByFeatureId(long featureId)
        {
            if (featureId > 0)
            {
                var response = FeaturesSettingService.GetCompaniesByFeatureId(featureId);
                if (response != null && response.Count > 0)
                {
                    return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
                }
            }
            return Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Gets the users by feature identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of users accessing the given feature</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetUsersByFeatureId(long featureId)
        {
            if (featureId > 0)
            {
                var response = FeaturesSettingService.GetUsersByFeatureId(featureId);
                if (response != null && response.Count > 0)
                {
                    return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
                }
            }
            return Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Gets the roles by feature identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of roles accessing the given feature</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetRolesByFeatureId(long featureId)
        {
            if (featureId > 0)
            {
                var response = FeaturesSettingService.GetRolesByFeatureId(featureId);
                if (response != null && response.Count > 0)
                {
                    return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
                }
            }
            return Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Loads the add feature company access light box.
        /// </summary>
        /// <param name="featureCompanyAccessViewModel">The feature company access view model.</param>
        /// <returns>Returns the partial view for add company for the given feature i.e _AddFeatureCompanyAccess</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadAddFeatureCompanyAccessLightBox(FeatureCompanyAccessViewModel featureCompanyAccessViewModel)
        {
            if (featureCompanyAccessViewModel != null)
            {
                var companyData = CompanyManagementService.GetActiveCompaniesForFeatureAccess(featureCompanyAccessViewModel.FeatureId);
                featureCompanyAccessViewModel.CompaniesData = companyData;
                return PartialView(PartialViewPath.AddFeatureCompanyAccess, featureCompanyAccessViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the feature access delete light box.
        /// </summary>
        /// <param name="featureAccessDeleteViewModel">The feature access delete view model.</param>
        /// <returns>Returns the partial view for delete the feature access i.e _DeleteFeatureAccess</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadFeatureAccessDeleteLightBox(FeatureAccessDeleteViewModel featureAccessDeleteViewModel)
        {
            if (featureAccessDeleteViewModel != null)
            {
                return PartialView(PartialViewPath.DeleteFeatureAccess, featureAccessDeleteViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the feature company access.
        /// </summary>
        /// <param name="featureCompanyAccessViewModel">The feature company access view model.</param>
        /// <returns>Returns the status weather the given data saved successfully</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult SaveFeatureCompanyAccess(FeatureCompanyAccessViewModel featureCompanyAccessViewModel)
        {
            if (featureCompanyAccessViewModel != null)
            {
                var featureCompanyAccessData = new FeatureCompanyAccessData
                {
                    CompanyId = featureCompanyAccessViewModel.CompanyId,
                    Id = featureCompanyAccessViewModel.FeatureId,
                    LogOnUserId = SessionManager.UserId.HasValue ? SessionManager.UserId.Value : 0
                };
                var status = FeaturesSettingService.SaveFeatureCompanyAccess(featureCompanyAccessData);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
                }
                return Json(LightBoxResult.GetResult(false, false, false, new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = status }), ContentType.ApplicationJson, Encoding.UTF8);

            }
            return Json(LightBoxResult.GetResult(false, false, false, new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidData }), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Deletes the feature access.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="type">The type.</param>
        /// <returns>Returns the status weather the given feature id w.r.t its type deleted successfully.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteFeatureAccess(long id, string type)
        {
            if (id > 0 && !string.IsNullOrWhiteSpace(type))
            {
                var status = FeaturesSettingService.DeleteFeatureAccess(id, type);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the add feature role access light box.
        /// </summary>
        /// <param name="featureRoleAccessViewModel">The feature role access view model.</param>
        /// <returns>Returns the partial view for adding roles i.e AddFeatureRoleAccess</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadAddFeatureRoleAccessLightBox(FeatureRoleAccessViewModel featureRoleAccessViewModel)
        {
            if (featureRoleAccessViewModel != null)
            {
                featureRoleAccessViewModel.CompaniesData = CompanyManagementService.GetActiveCompaniesForFeatureRoleAccess();
                featureRoleAccessViewModel.Roles = UserManagementServiceProxy.GetAllRoles();
                return PartialView(PartialViewPath.AddFeatureRoleAccess, featureRoleAccessViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the feature role access.
        /// </summary>
        /// <param name="featureRoleAccessViewModel">The feature role access view model.</param>
        /// <returns>Returns the status weather given data saved successfully or not</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult SaveFeatureRoleAccess(FeatureRoleAccessViewModel featureRoleAccessViewModel)
        {
            if (featureRoleAccessViewModel != null)
            {
                if (string.IsNullOrWhiteSpace(featureRoleAccessViewModel.Role))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminFeatureAccessRoleRequired }), ContentType.ApplicationJson, Encoding.UTF8);
                }
                var featureRoleAccessData = new FeatureRoleAccessData
                {
                    Id = featureRoleAccessViewModel.FeatureId,
                    Role = featureRoleAccessViewModel.Role,
                    CompanyId = featureRoleAccessViewModel.CompanyId,
                    LogOnUserId = SessionManager.UserId.HasValue ? SessionManager.UserId.Value : 0,
                    CreatedDate = DateTime.Now
                };
                var status = FeaturesSettingService.SaveFeatureRoleAccess(featureRoleAccessData);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
                }
                return Json(LightBoxResult.GetResult(false, false, false, new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = status }), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(LightBoxResult.GetResult(false, false, false, new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidData }), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the add feature user access light box.
        /// </summary>
        /// <param name="featureUserAccessViewModel">The feature user access view model.</param>
        /// <returns>Returns the partial view for adding user i.e _AddFeatureUserAccess</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadAddFeatureUserAccessLightBox(FeatureUserAccessViewModel featureUserAccessViewModel)
        {
            if (featureUserAccessViewModel != null)
            {
                var companyData = CompanyManagementService.GetActiveCompaniesForFeatureAccess(featureUserAccessViewModel.FeatureId);
                featureUserAccessViewModel.CompaniesData = companyData;
                return PartialView(PartialViewPath.AddFeatureUserAccess, featureUserAccessViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the feature user access.
        /// </summary>
        /// <param name="featureUserAccessViewModel">The feature user access view model.</param>
        /// <returns>Returns the status weather the given data saved successfully</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult SaveFeatureUserAccess(FeatureUserAccessViewModel featureUserAccessViewModel)
        {
            if (featureUserAccessViewModel != null && featureUserAccessViewModel.UserId > 0)
            {
                var featureCompanyAccessData = new FeatureUserAccessData
                {
                    CompanyId = featureUserAccessViewModel.CompanyId,
                    Id = featureUserAccessViewModel.FeatureId,
                    UserId = featureUserAccessViewModel.UserId,
                    LogOnUserId = SessionManager.UserId.HasValue ? SessionManager.UserId.Value : 0
                };
                var status = FeaturesSettingService.SaveFeatureUserAccess(featureCompanyAccessData);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
                }
                return Json(LightBoxResult.GetResult(false, false, false, new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = status }), ContentType.ApplicationJson, Encoding.UTF8);

            }
            return Json(LightBoxResult.GetResult(false, false, false, new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidData }), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Automatics the complete user department list.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns list of Users</returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult AutoCompleteUserList(string query, int companyId, int featureId)
        {
            AutoCompleteResultsAdvance result = null;
            if (companyId > 0 && featureId > 0)
            {
                var suggestionsEmailList = UserManagementServiceProxy.GetUserAutoCompleteListForFeatureAccess(query, companyId, featureId);
                var autoCompleteSuggestionlist = new List<AutoCompleteSuggestion>();
                if (suggestionsEmailList != null)
                {
                    autoCompleteSuggestionlist.AddRange(suggestionsEmailList.Select(items => new AutoCompleteSuggestion
                    {
                        Value = items.FullName,
                        Data = items.UserId.ToString(CultureInfo.InvariantCulture)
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

        #endregion
    }
}