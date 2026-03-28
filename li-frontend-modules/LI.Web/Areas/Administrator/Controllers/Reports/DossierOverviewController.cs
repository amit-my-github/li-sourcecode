using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Reports.Dossier;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Dossier;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Reports;
using LI.ServiceProxy.User;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Attributes;
using LI.Web.ViewModel;
using StructureMap;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Dossier overview controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator }, RestrictPublisherAdmin = true)]
    public class DossierOverviewController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The dossier management service proxy 
        /// </summary>
        private IDossierManagementServiceProxy _dossierManagementService;

        /// <summary>
        /// The dossier overview report service
        /// </summary>
        private IDossierOverviewProxy _dossierOverviewReportService;

        /// <summary>
        /// The user management service
        /// </summary>
        private IUserManagementServiceProxy _userManagementService;

        /// <summary>
        /// The company management service
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the dossier management service.
        /// </summary>
        /// <value>
        /// The dossier management service.
        /// </value>
        public IDossierManagementServiceProxy DossierManagementService
        {
            get
            {
                return _dossierManagementService ?? (_dossierManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _dossierManagementService = value; }
        }

        /// <summary>
        /// Gets or sets the dossier report service.
        /// </summary>
        /// <value>
        /// The dossier report service.
        /// </value>
        public IDossierOverviewProxy DossierReportService
        {
            get
            {
                return _dossierOverviewReportService ?? (_dossierOverviewReportService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierOverviewProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _dossierOverviewReportService = value; }
        }

        /// <summary>
        /// Gets or sets the user management service.
        /// </summary>
        /// <value>
        /// The user management service.
        /// </value>
        public IUserManagementServiceProxy UserManagementService
        {
            get
            {
                return _userManagementService ?? (_userManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _userManagementService = value; }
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

        /// <summary>
        /// Gets a value indicating whether this instance is company admin.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is company admin; otherwise, <c>false</c>.
        /// </value>
        private static bool IsCompanyAdmin
        {
            get { return SessionManager.UserRoles.Contains(UserRole.CompanyAdministrator); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether show dossier identifier or not.
        /// </summary>
        /// <value>
        /// Returns true if show dossier identifier value is true otherwise false.
        /// </value>
        private static bool ShowDossierId
        {
            get { return SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator); }
        }

        /// <summary>
        /// Gets the dossier report sort options.
        /// </summary>
        /// <value>
        /// The dossier report sort options.
        /// </value>
        public static Dictionary<string, string> SortOptions
        {
            get
            {
                return new Dictionary<string, string>
                    {
                        {DossierReportSortOptions.Name, TextResources.DossierOverviewReportDossierName},
                        {DossierReportSortOptions.DocumentCount, TextResources.DossierOverviewReportDocumentCount},
                        {DossierReportSortOptions.Owner, TextResources.DossierOverviewReportOwner},
                        {DossierReportSortOptions.SharingType, TextResources.DossierOverviewReportSharingType},
                        {DossierReportSortOptions.SharedWith, TextResources.SharedWith},
                        {DossierReportSortOptions.LastUpdated, TextResources.DossierOverviewReportLastUpdated}
                    };
            }
        }

        /// <summary>
        /// Gets the search options.
        /// </summary>
        /// <value>
        /// The search options.
        /// </value>
        public static Dictionary<string, string> SearchOptions
        {
            get
            {
                return new Dictionary<string, string>
                    {
                        {DossierReportSearchByOptions.DossierName, TextResources.DossierOverviewReportDossierName},
                        {DossierReportSearchByOptions.OwnerName, TextResources.DossierOverviewReportOwnerName}
                    };
            }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Dossiers the overview.
        /// </summary>
        /// <returns>
        /// Returns Dossier overview report page
        /// </returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult Index()
        {
            var companyData = new List<CompanyData>();
            if (!IsCompanyAdmin)
            {
                companyData = CompanyManagementService.GetCompanies() as List<CompanyData>;
            }
            else
            {
                var companyId = SessionManager.CompanyId ?? 0;
                var companyName = CompanyManagementService.GetCompanyNameById(companyId);
                companyData.Add(new CompanyData { CompanyId = companyId, CompanyName = companyName });
            }
            var dossierOverviewReportViewModel = new DossierOverviewReportViewModel();
            dossierOverviewReportViewModel.CompaniesData.AddRange(companyData);
            dossierOverviewReportViewModel.SortOptions.AddRange(SortOptions);
            dossierOverviewReportViewModel.SearchOptions.AddRange(SearchOptions);
            return View(dossierOverviewReportViewModel);
        }

        /// <summary>
        /// Gets the departments by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of departments of selected company
        /// </returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetDepartmentsByCompanyId(int companyId)
        {
            var departments = UserManagementService.GetDepartmentsByCompanyId(IsCompanyAdmin ? (SessionManager.CompanyId ?? 0) : companyId);
            var departmentDetail = new List<string> { TextResources.DossierOverviewReportAllDepartments };
            if (departments != null)
            {
                departmentDetail.AddRange(departments.Select(department => string.IsNullOrWhiteSpace(department) ? TextResources.NoDepartment : department).Distinct());
            }
            departmentDetail = departmentDetail.ToList();
            return Json(departmentDetail, JsonRequestBehavior.AllowGet);
        }


        /// <summary>
        /// open change dossier owner light box.
        /// </summary>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <returns>change dossier owner partial view</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadChangeDossierOwner(long dossierIds)
        {
            var changeDossierOwnerViewModel = new ChangeDossierOwnerViewModel { DossierOwnerResponses = new List<DossierOwnerResponse>() };
            if (dossierIds > 0 && SessionManager.UserId.HasValue)
            {
                var requestData = new DossierOwnerRequest
                {
                    UserId = SessionManager.UserId.Value,
                    CompanyId = SessionManager.CompanyId ?? 0
                };
                requestData.DossierIds.Add(dossierIds);
                changeDossierOwnerViewModel.DossierOwnerResponses = DossierManagementService.GetDossierOwnerInformation(requestData);
            }
            return PartialView(PartialViewPath.ChangeDossierOwner, changeDossierOwnerViewModel);
        }

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="dossierOverviewReportRequest">The dossier overview report request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetDossiers(DossierOverviewReportRequestViewModel dossierOverviewReportRequest)
        {
            var response = new ReportResponse();
            if (ModelState.IsValid)
            {
                var reportRequest = Mapper.Map<DossierOverviewReportRequestViewModel, ReportRequest>(dossierOverviewReportRequest);
                if (reportRequest.Department != null)
                {
                    reportRequest.Department = reportRequest.Department.Equals(TextResources.NoDepartment) ? string.Empty : reportRequest.Department;
                    if (reportRequest.Department.Equals(TextResources.DossierOverviewReportAllDepartments))
                    {
                        reportRequest.Department = null;
                    }
                }
                reportRequest.CompanyId = IsCompanyAdmin ? (SessionManager.CompanyId ?? 0) : reportRequest.CompanyId;
                reportRequest.ShowDossierId = ShowDossierId;
                response = DossierReportService.GetDossiers(reportRequest);
                response.ShowDossierId = ShowDossierId;
            }
            else
            {
                response.ErrorMessage = TextResources.InvalidData;
            }
            return Json(response);
        }

        /// <summary>
        /// Exports the specified dossier overview report view model.
        /// </summary>
        /// <param name="dossierOverviewReportViewModel">The dossier overview report view model.</param>
        /// <returns>Returns report list in format of excel</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public FileResult Export(DossierOverviewReportViewModel dossierOverviewReportViewModel)
        {
            byte[] response = null;
            if(dossierOverviewReportViewModel != null)
            {
                var reportRequest = new ReportRequest
                {
                    CompanyId = IsCompanyAdmin ? SessionManager.CompanyId ?? 0 : dossierOverviewReportViewModel.CompanyId,
                    SearchText = dossierOverviewReportViewModel.SearchText,
                    Sort = dossierOverviewReportViewModel.Sort,
                    SearchBy = dossierOverviewReportViewModel.SearchBy
                };
                if (dossierOverviewReportViewModel.Department != null)
                {
                    reportRequest.Department = dossierOverviewReportViewModel.Department.Equals(TextResources.NoDepartment) ? string.Empty : dossierOverviewReportViewModel.Department;
                    if (dossierOverviewReportViewModel.Department.Equals(TextResources.DossierOverviewReportAllDepartments))
                    {
                        reportRequest.Department = null;
                    }
                }
                response = DossierReportService.Export(reportRequest);
            }
            return File(response, Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), TextResources.DossiersExportFilePrefix + ".xlsx");
        }

        /// <summary>
        /// Save changes for the change dossier owner.
        /// </summary>
        /// <param name="dossierOwners">The dossier owners.</param>
        /// Returns json updated dossier detail messages respectively
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult SaveChangeDossierOwner(ICollection<DossierOwner> dossierOwners)
        {
            if (SessionManager.UserId.HasValue && dossierOwners.Any(x => x.NewOwnerId > 0))
            {
                var requestData = new ChangeDossierOwnerRequest
                {
                    UserId = SessionManager.UserId.Value,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    IsAdminRequest = true
                };
                foreach (var item in dossierOwners.Where(item => item.NewOwnerId > 0))
                {
                    requestData.DossierOwners.Add(item);
                }
                var response = DossierManagementService.ChangeDossierOwnerByAdmin(requestData);
                return Json(response);
            }
            return Json(Core.Results.LightBoxResult.GetResult(false, false, false, TextResources.ChangeOwnerSelectOwnerForAtleastOneDossier), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
        }

        #endregion
    }
}