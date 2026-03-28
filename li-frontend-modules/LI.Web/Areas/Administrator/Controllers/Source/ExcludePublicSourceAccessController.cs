using AutoMapper;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Source;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Source;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using StructureMap;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Source
{
    /// <summary>
    /// Exclude public source access controller class.
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator})]
    public class ExcludePublicSourceAccessController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The exclude public source access management service
        /// </summary>
        private IExcludePublicSourceAccessManagementServiceProxy _excludePublicSourceAccessManagementService;

        /// <summary>
        /// The company management service
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the exclude public source access management service.
        /// </summary>
        /// <value>
        /// The exclude public source access management service.
        /// </value>
        public IExcludePublicSourceAccessManagementServiceProxy ExcludePublicSourceAccessManagementService
        {
            get
            {
                return _excludePublicSourceAccessManagementService ?? (_excludePublicSourceAccessManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IExcludePublicSourceAccessManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _excludePublicSourceAccessManagementService = value; }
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

        #endregion

        #region Actions

        /// <summary>
        /// Default action method for companysite access list.
        /// </summary>
        /// <returns>
        /// Returns list view
        /// </returns>
        public ActionResult Index(int companyId)
        {
            var subSiteAccesses = ExcludePublicSourceAccessManagementService.GetSubSiteAccessByCompanyId(companyId);
            var excludePublicSourcesAccessDetailsViewModel = new ExcludePublicSourceViewModel
            {
                CompanyId = companyId,
                CompanyName = CompanyManagementService.GetCompanyName(companyId),
                SubSiteAccessViewModels = subSiteAccesses,
                SubSiteId = subSiteAccesses.Where(x => x.IsDefault).Select(y => y.Id).FirstOrDefault()
            };
            return View(excludePublicSourcesAccessDetailsViewModel);
        }

        /// <summary>
        /// Gets the access rights profile for public sources.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>Returns the access rights profile for public sources.</returns>
        [HttpGet]
        public JsonResult GetAccessRightsProfileForPublicSources(int subSiteId)
        {
            var profile = new List<AccessRightProfile> { new AccessRightProfile { Id = 0, Name = TextResources.None } };
            if (subSiteId > 0)
            {
                var profiles = ExcludePublicSourceAccessManagementService.GetAccessRightsProfileForPublicSources(subSiteId);
                if (profiles != null && profiles.Count > 0)
                {
                    profile.AddRange(profiles);
                }
            }
            return Json(profile, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Gets the exclude public sources accesses.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Returns excluded public sources accesses</returns>
        [HttpGet]
        public ActionResult GetExcludePublicSourcesAccesses(int companyId, int subSiteId, int? profileId)
        {
            var response = Mapper.Map<ICollection<ExcludePublicSourceAccess>, ICollection<ExcludePublicSourceAccessViewModel>>(ExcludePublicSourceAccessManagementService.GetExcludePublicSourcesAccesses(companyId, subSiteId, profileId));
            return Json(new { response }, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Saves the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="excludePublicSourceAccessRequest">The exclude public source access request.</param>
        /// <returns>Return response status.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(int companyId, ExcludePublicSourceAccessRequest excludePublicSourceAccessRequest)
        {
            excludePublicSourceAccessRequest.CompanyId = companyId;
            var status = ExcludePublicSourceAccessManagementService.Save(excludePublicSourceAccessRequest);
            return Json(status, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the add access rights profile light box.
        /// </summary>
        /// <param name="accessRightProfileViewModel">The access right profile view model.</param>
        /// <returns>Returns save profile access right partial view.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadAddAccessRightsProfileLightBox(AccessRightProfileViewModel accessRightProfileViewModel)
        {
            if (accessRightProfileViewModel.SubSiteId.HasValue)
            {
                accessRightProfileViewModel.Profiles = GetProfiles(accessRightProfileViewModel.SubSiteId.Value);
                return PartialView(PartialViewPath.AddAccessRightsProfile, accessRightProfileViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Gets the profiles.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>Returns list of profiles.</returns>
        private List<SelectListItem> GetProfiles(int subSiteId)
        {
            var profiles = new List<SelectListItem> { new SelectListItem { Text = TextResources.AdminAccessRightSelectProfile } };
            var accessCodeProfiles = ExcludePublicSourceAccessManagementService.GetAccessRightsProfileForPublicSources(subSiteId);
            if (accessCodeProfiles != null && accessCodeProfiles.Count > 0)
            {
                profiles.AddRange(accessCodeProfiles.Select(accessRightProfile => new SelectListItem
                {
                    Text = accessRightProfile.Name,
                    Value = accessRightProfile.Id.ToString(CultureInfo.InvariantCulture)
                }));
            }
            return profiles;
        }

        #endregion
    }
}