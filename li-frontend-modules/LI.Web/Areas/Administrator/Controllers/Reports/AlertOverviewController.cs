using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports.Alert;
using LI.ServiceProxy.Awareness;
using LI.ServiceProxy.Company;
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
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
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
using AlertSearchInformation = LI.Core.Common.Constants.AlertSearchInformation;
using ContentResult = LI.Web.Infrastructure.Results.ContentResult;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Alert overview controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator }, RestrictPublisherAdmin = true)]
    public class AlertOverviewController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The alert overview report service
        /// </summary>
        private IAlertOverviewProxy _alertOverviewReportService;

        /// <summary>
        /// The user management service
        /// </summary>
        private IUserManagementServiceProxy _userManagementService;

        /// <summary>
        /// The company management service
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        /// <summary>
        /// The alert service
        /// </summary>
        private IAlertServiceProxy _alertService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the alert overview report service.
        /// </summary>
        /// <value>
        /// The alert overview report service.
        /// </value>
        public IAlertOverviewProxy AlertOverviewReportService
        {
            get
            {
                return _alertOverviewReportService ?? (_alertOverviewReportService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAlertOverviewProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _alertOverviewReportService = value; }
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
        /// Gets or sets the alert service.
        /// </summary>
        /// <value>
        /// The alert service.
        /// </value>
        public IAlertServiceProxy AlertService
        {
            get
            {
                return _alertService ?? (_alertService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAlertServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _alertService = value; }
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
        /// Gets a value indicating whether to show alert identifier or not.
        /// </summary>
        /// <value>
        ///  Returns true if show alert identifier is true otherwise returns false.
        /// </value>
        private static bool ShowAlertId
        {
            get { return SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator); }
        }

        /// <summary>
        /// Indicates whether logged in user is LIAdmin.
        /// </summary>
        /// <value>
        /// The LIAdmin Indicator.
        /// </value>
        private static bool IsLIAdmin
        {
            get { return SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator); }
        }

        /// <summary>
        /// Gets the alert report sort options.
        /// </summary>
        /// <value>
        /// The alert report sort options.
        /// </value>
        public static Dictionary<string, string> SortOptions
        {
            get
            {
                return new Dictionary<string, string>
                    {
                        {AlertReportSortOptions.Name, TextResources.AlertName},
                        {AlertReportSortOptions.Owner, TextResources.AlertOverviewReportOwner},
                        {AlertReportSortOptions.Status, TextResources.AlertOverviewReportAlertStatus},
                        {AlertReportSortOptions.SharingType, TextResources.AlertOverviewReportSharingType}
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
                var searchOptions = new Dictionary<string, string>
                {
                    {AlertReportSearchByOptions.AlertName, TextResources.AlertName},
                    {AlertReportSearchByOptions.OwnerName, TextResources.AlertOverviewReportOwnerName}
                };
                if (SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator))
                {
                    searchOptions.Add(AlertReportSearchByOptions.UserName, TextResources.UserName);
                }
                return searchOptions;
            }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Gets the alert overview page.
        /// </summary>
        /// <returns>
        /// Returns Alert overview report page
        /// </returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult Index(int? userId)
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
            var dossierOverviewReportViewModel = new AlertOverviewReportViewModel
            {
                CompaniesData = companyData,
                SortOptions = SortOptions,
                SearchOptions = SearchOptions,
                IsLIAdmin = IsLIAdmin
            };
            if (userId.HasValue && userId.Value > 0)
            {
                var userdetail = UserManagementService.UserDetails(userId.Value);
                dossierOverviewReportViewModel.CompanyId = userdetail.CompanyId;
                dossierOverviewReportViewModel.UserId = userdetail.UserId;
                dossierOverviewReportViewModel.SearchBy = AlertReportSearchByOptions.UserName;
                dossierOverviewReportViewModel.SearchText = userdetail.FullName;
            }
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
            var departmentList = new List<string> { TextResources.DossierOverviewReportAllDepartments };
            if (departments != null)
            {
                departmentList.AddRange(departments.Select(department => string.IsNullOrEmpty(department) ? TextResources.NoDepartment : department).Distinct());
            }
            return Json(departmentList, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <param name="alertOverviewReportRequestViewModel">The alert overview report request view model.</param>
        /// <returns>
        /// Returns alerts
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetAlerts(AlertOverviewReportRequestViewModel alertOverviewReportRequestViewModel)
        {
            var response = new ReportResponse();
            if (ModelState.IsValid)
            {
                var reportRequest = Mapper.Map<AlertOverviewReportRequestViewModel, ReportRequest>(alertOverviewReportRequestViewModel);
                if (reportRequest.Department != null)
                {
                    reportRequest.Department = string.Equals(reportRequest.Department, TextResources.NoDepartment, StringComparison.OrdinalIgnoreCase) ? string.Empty : reportRequest.Department;
                    if (string.Equals(reportRequest.Department, TextResources.DossierOverviewReportAllDepartments, StringComparison.OrdinalIgnoreCase))
                    {
                        reportRequest.Department = null;
                    }
                }
                reportRequest.CompanyId = IsCompanyAdmin ? (SessionManager.CompanyId ?? 0) : reportRequest.CompanyId;
                response = AlertOverviewReportService.GetAlerts(reportRequest);
            }
            else
            {
                response.ErrorMessage = TextResources.InvalidData;
            }
            return Json(response);
        }

        /// <summary>
        /// Exports the specified alert overview report view model.
        /// </summary>
        /// <param name="alertOverviewReportViewModel">The alert overview report view model.</param>
        /// <returns>Returns report list in format of excel</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public FileResult Export(AlertOverviewReportViewModel alertOverviewReportViewModel)
        {
            byte[] response = null;
            if (alertOverviewReportViewModel != null)
            {
                var reportRequest = new ReportRequest
                {
                    CompanyId = IsCompanyAdmin ? (SessionManager.CompanyId ?? 0) : alertOverviewReportViewModel.CompanyId,
                    Sort = alertOverviewReportViewModel.Sort,
                    SearchBy = alertOverviewReportViewModel.SearchBy,
                    SearchText = alertOverviewReportViewModel.SearchText
                };

                if (alertOverviewReportViewModel.Department != null)
                {
                    reportRequest.Department = null;
                    if (!alertOverviewReportViewModel.Department.Equals(TextResources.DossierOverviewReportAllDepartments))
                    {
                        reportRequest.Department = alertOverviewReportViewModel.Department.Equals(TextResources.NoDepartment) ? string.Empty : alertOverviewReportViewModel.Department;
                    }
                }
                response = AlertOverviewReportService.Export(reportRequest);
            }
            return File(response, ContentResult.GetContentType("EXCEL2007"), TextResources.AlertsExportFilePrefix + ".xlsx");
        }

        /// <summary>
        /// Gets the alert preview.
        /// </summary>
        /// <param name="selectedAlertId">The selected alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alert preview
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetAlertPreview(int selectedAlertId, int userId)
        {
            var request = new AlertPreviewRequest
            {
                UserId = userId,
                CompanyId = SessionManager.CompanyId ?? 0,
                AlertId = selectedAlertId,
                IsReportPreview = true,
                PageSize = 10,
                PreviewRequestedBy = SessionManager.UserId
            };
            var alertPreview = AlertService.GetAlertPreview(request);

            alertPreview.Id = selectedAlertId;
            if (string.Equals(alertPreview.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                var alertReportPreviewViewModel = GetAlertReportPreviewViewModel(alertPreview);
                return PartialView(PartialViewPath.AdministratorAlertReportPreview, alertReportPreviewViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// open the change alert owner light box.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>Returns change alert owner partial view</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadChangeAlertOwner(ICollection<int> alertIds)
        {
            ActionResult alertOwnerActionResult;
            var changeAlertOwnerViewModel = new ChangeAlertOwnerViewModel
            {
                AlertOwnerResponses = new List<AlertOwnerResponse>()
            };
            if (alertIds != null && SessionManager.UserId.HasValue)
            {
                var requestData = new AlertOwnerRequest
                {
                    UserId = (int)SessionManager.UserId,
                    AlertIds = alertIds,
                    CompanyId = SessionManager.CompanyId ?? 0
                };
                var responseData = AlertService.GetAlertOwnerInformation(requestData);
                if (string.Equals(responseData.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                {
                    alertOwnerActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
                else
                {
                    changeAlertOwnerViewModel.AlertOwnerResponses = responseData.AlertOwners;
                    alertOwnerActionResult = PartialView(PartialViewPath.ChangeAlertOwner, changeAlertOwnerViewModel);
                }
            }
            else
            {
                alertOwnerActionResult = PartialView(PartialViewPath.ChangeAlertOwner, changeAlertOwnerViewModel);
            }
            return alertOwnerActionResult;

        }

        /// <summary>
        /// Saves the changes for  alert owner.
        /// </summary>
        /// <param name="alertOwners">The list of new owner for alert</param>
        /// <returns>Returns JSON result with validation or success status</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveChangeAlertOwner(ICollection<AlertOwner> alertOwners)
        {
            ActionResult alertOwnerActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            if (SessionManager.UserId.HasValue && alertOwners.Any(x => x.NewOwnerId > 0))
            {
                var requestData = new ChangeAlertOwnerRequest
                {
                    UserId = (int)SessionManager.UserId,
                    IsRequestFromAdmin = true
                };
                foreach (var item in alertOwners.Where(item => item.NewOwnerId > 0))
                {
                    requestData.AlertOwners.Add(item);
                }
                var response = AlertService.ChangeAlertOwner(requestData);
                if (!string.IsNullOrWhiteSpace(response.Status) && string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    alertOwnerActionResult = Json(response);
                }
            }
            else
            {
                alertOwnerActionResult = Json(LightBoxResult.GetResult(false, false, false, TextResources.ChangeOwnerSelectOwnerForAtleastOneAlert), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return alertOwnerActionResult;
        }

        /// <summary>
        /// Gets the alert report preview view model.
        /// </summary>
        /// <param name="alertPreview">The alert preview.</param>
        /// <returns>
        /// Returns Alert report preview view model
        /// </returns>
        [NonAction]
        private static AlertReportPreviewViewModel GetAlertReportPreviewViewModel(AlertPreviewResponse alertPreview)
        {
            var alertReportPreviewViewModel = new AlertReportPreviewViewModel
            {
                Id = ShowAlertId ? alertPreview.Id : 0,
                AlertName = alertPreview.AlertName,
                Owner = alertPreview.Owner,
                LastEmail = alertPreview.LastAlertSendDate.HasValue ? CultureManager.GetShortDate(alertPreview.LastAlertSendDate.Value) : null,
                Frequency = GetFrequency(alertPreview.Frequency),
                SharingType = alertPreview.SharingType,
                SharingTypeId = int.Parse(alertPreview.SharingTypeId, CultureInfo.InvariantCulture),
                Total = alertPreview.TotalMailSent.ToString(CultureInfo.InvariantCulture),
                SearchType = GetSearchType(alertPreview.SearchType),
                Site = alertPreview.SiteName,
                SharedWith = alertPreview.SharedUsers,
                Date = CultureManager.GetShortDate(alertPreview.DateCreated),
                DateModified = alertPreview.DateModified.HasValue ? CultureManager.GetShortDate(alertPreview.DateModified.Value) : "",
                MainNotes = alertPreview.Remarks,
                SearchFilters = alertPreview.AlertInfo != null && alertPreview.AlertInfo.ContainsKey(AlertSearchInformation.Filters) ? alertPreview.AlertInfo[AlertSearchInformation.Filters].ToList() : null,
                ShowAlertId = ShowAlertId,
                Tags = alertPreview.Tags,
                NoAlertToOwner = alertPreview.NoAlertToOwner,
                TotalMailSent = alertPreview.TotalMailSent,
                IsLIAdmin = IsLIAdmin,
                SentAlertsInfo = alertPreview.SentAlertsInfo,
                Days = CultureManager.GetAbbreviatedDayNames()
            };
            alertReportPreviewViewModel.AlertInfo.AddRange(alertPreview.AlertInfo);
            if (alertPreview.AdvanceFilters.HasItem())
            {
                alertReportPreviewViewModel.AdvanceFilters.AddRange(alertPreview.AdvanceFilters);
            }
            if (!alertPreview.IsSendAlertEmail)
            {
                alertReportPreviewViewModel.Frequency = TextResources.AlertOverviewReportPreviewDoesNotApplyText;
                alertReportPreviewViewModel.LastEmail = TextResources.AlertOverviewReportPreviewDoesNotApplyText;
                alertReportPreviewViewModel.Total = TextResources.AlertOverviewReportPreviewDoesNotApplyText;
            }
            else
            {
                alertReportPreviewViewModel.LastEmail = alertReportPreviewViewModel.SearchType != null && alertReportPreviewViewModel.SearchType.Equals(TextResources.References) && alertReportPreviewViewModel.Total == "0" ? TextResources.AlertOverviewReportPreviewDoesNotApplyText : alertReportPreviewViewModel.LastEmail;
                if (alertPreview.ShowSeparateCcMessage.HasValue)
                {
                    alertReportPreviewViewModel.Frequency += Environment.NewLine + (alertPreview.ShowSeparateCcMessage.Value ? TextResources.AlertPreviewSeparateEachIssue : TextResources.AlertPreviewCombinedAllExpenditure);
                }
                else
                {
                    alertReportPreviewViewModel.Frequency += string.Empty;
                }
            }
            return alertReportPreviewViewModel;
        }

        /// <summary>
        /// Gets the frequency.
        /// </summary>
        /// <param name="frequency">The frequency.</param>
        /// <returns>
        /// Returns frequency type
        /// </returns>
        [NonAction]
        private static string GetFrequency(string frequency)
        {
            var frequencyTypeText = string.Empty;
            switch (frequency)
            {
                case AlertFrequency.Intraday:
                    frequencyTypeText = TextResources.AlertPreviewByTheDay;
                    break;
                case AlertFrequency.Daily:
                    frequencyTypeText = TextResources.AlertPreviewDaily;
                    break;
                case AlertFrequency.Weekly:
                    frequencyTypeText = TextResources.AlertPreviewWeekly;
                    break;
            }
            return frequencyTypeText;
        }

        /// <summary>
        /// Gets the type of the search.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        /// Search type
        /// </returns>
        [NonAction]
        private static string GetSearchType(string searchType)
        {
            var searchTypeText = string.Empty;
            switch (searchType)
            {
                case LI.Core.Common.Constants.SearchType.Comprehensive:
                    searchTypeText = TextResources.SearchTypeComprehensiveSearch;
                    break;
                case LI.Core.Common.Constants.SearchType.CurrentContent:
                    searchTypeText = TextResources.RecentlyAppeared;
                    break;
                case LI.Core.Common.Constants.SearchType.Basic:
                    searchTypeText = TextResources.SearchTypeBasicSearch;
                    break;
                case LI.Core.Common.Constants.SearchType.Dossier:
                    searchTypeText = TextResources.Dossier;
                    break;
                case LI.Core.Common.Constants.SearchType.ParliamentHistory:
                    searchTypeText = TextResources.References;
                    break;
                case LI.Core.Common.Constants.SearchType.DocumentBrowserWithBron:
                    searchTypeText = TextResources.SearchTypeDocumentBrowserWithBron;
                    break;
                case LI.Core.Common.Constants.SearchType.SourceAndCatalog:
                    searchTypeText = TextResources.SearchTypeSourceAndCatalog;
                    break;
                case LI.Core.Common.Constants.SearchType.Library:
                    searchTypeText = TextResources.SearchTypeLibrary;
                    break;
            }
            return searchTypeText;
        }

        #endregion
    }
}