using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Common.RegularExpressions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports.AuditTrail;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Reports;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using SearchTextValidator = LI.Core.Search.SearchTextValidator;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Audit trail controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class AuditTrailController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The audit trail report service 
        /// </summary>
        private IAuditTrailReportServiceProxy _auditTrailReportService;

        /// <summary>
        /// The company management service 
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the invoice overview service.
        /// </summary>
        /// <value>
        /// The invoice overview service.
        /// </value>
        public IAuditTrailReportServiceProxy AuditTrailReportService
        {
            get
            {
                return _auditTrailReportService ?? (_auditTrailReportService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAuditTrailReportServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _auditTrailReportService = value; }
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

        #region Methods

        /// <summary>
        /// Default action method for Audit trail list page.
        /// </summary>
        /// <returns>Returns report types</returns>
        public ActionResult Index()
        {
            var model = new AuditTrailReportViewModel
            {
                ReportType = GetReportTypes(),
                SelectedReportType = AuditTrailReportType.AdministrationLog,
                StartDate = DateTime.Now.AddDays(-365).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                EndDate = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture)
            };
            return View(model);
        }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <param name="showDeleted"> the show deleted</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetCompanies(bool showDeleted)
        {
            var companyData = CompanyManagementService.GetCompanies(showDeleted) as List<CompanyData>;
            if (showDeleted && companyData != null)
            {
                foreach (var company in companyData.Where(company => company.MarkDeleted == "Y"))
                {
                    company.CompanyName = company.DeletedOn.HasValue ? company.CompanyName + " " + "(X " + CultureManager.GetShortDate(company.DeletedOn.Value) + ")" : company.CompanyName + " (X)";
                }
            }
            var response = Mapper.Map<List<CompanyData>, List<CompanyDetailsViewModel>>(companyData);
            return Json(new { response });
        }

        /// <summary>
        /// Gets the audit trail report.
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult GetAuditTrailReport(AuditTrailReportViewModel auditTrailReportViewModel)
        {
            var auditTrailReportActionResult = new JsonResult();
            if (auditTrailReportViewModel != null)
            {
                if (auditTrailReportViewModel.SelectedReportType.Equals(AuditTrailReportType.AdministrationLog))
                {
                    var request = Mapper.Map<AuditTrailReportViewModel, AuditTrailRequest>(auditTrailReportViewModel);
                    auditTrailReportActionResult = GetReportDataForAuditTrails(request, auditTrailReportViewModel);
                }
                else if (auditTrailReportViewModel.SelectedReportType.Equals(AuditTrailReportType.ContractOverview))
                {
                    var contractData = AuditTrailReportService.GetChartData(auditTrailReportViewModel.CompanyId);
                    if (contractData != null)
                    {
                        auditTrailReportActionResult = Json(
                        new
                        {
                            success = true,
                            response = contractData
                        }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                    }
                }
            }
            return auditTrailReportActionResult;
        }

        /// <summary>
        /// Exports the specified audit trail overview report view model.
        /// </summary>
        /// <returns>Returns report list in format of excel</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public FileResult Export(AuditTrailReportViewModel auditTrailReportViewModel)
        {
            var request = Mapper.Map<AuditTrailReportViewModel, AuditTrailRequest>(auditTrailReportViewModel);
            request.StartDate = DateTime.ParseExact(auditTrailReportViewModel.StartDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            if (string.IsNullOrWhiteSpace(auditTrailReportViewModel.EndDate))
            {
                auditTrailReportViewModel.EndDate = DateTime.Now.Date.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            }
            request.EndDate = DateTime.ParseExact(auditTrailReportViewModel.EndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            request.UserId = SessionManager.UserId ?? 0;
            var response = AuditTrailReportService.Export(request);
            auditTrailReportViewModel.CompanyName = CompanyManagementService.GetCompanyNameById(request.CompanyId);
            var companyName = auditTrailReportViewModel.CompanyName.Replace(" ", "_");
            return File(response, Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), TextResources.AdministrationExportFilePrefix + "_" + companyName + ".xlsx");
        }

        /// <summary>
        /// Gets the company contract detail.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company contract start date and end date as response.
        /// </returns>
        [HttpGet]
        public ActionResult GetCompanyContractDetail(int companyId)
        {
            var response = new CompanyContractDataViewModel();
            var contractData = CompanyManagementService.GetCompanyContractDetails(companyId);
            response.ContractStartDate = contractData.StartDate.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            response.ContractStartDateLabel = CultureManager.GetShortDate(contractData.StartDate);
            response.ContractEndDate = contractData.EndDate.HasValue ? contractData.EndDate.Value.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture) : string.Empty;
            response.ContractEndDateLabel = contractData.EndDate.HasValue ? CultureManager.GetShortDate(contractData.EndDate.Value) : string.Empty;
            return Json(new { response }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Gets the report types.
        /// </summary>
        /// <returns>
        /// Returns Report types.
        /// </returns>
        private static List<SelectListItem> GetReportTypes()
        {
            return new List<SelectListItem>
                {
                    new SelectListItem
                        {
                            Text = TextResources.AdminReportsAuditTrailTypeAdministrationLog,
                            Value = AuditTrailReportType.AdministrationLog
                        },
                    new SelectListItem
                        {
                            Text = TextResources.AdminReportsAuditTrailTypeContractOverview,
                            Value = AuditTrailReportType.ContractOverview
                        },
                };
        }

        /// <summary>
        /// Validates the search text.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>Return validation message</returns>
        private static string ValidateSearchText(string searchText)
        {
            var validationResult = SearchTextValidator.ValidateSearchText(searchText);
            var validationMessage = string.Empty;
            switch (validationResult)
            {
                case SearchTextValidationStatus.Success:
                    break;
                case SearchTextValidationStatus.BlankPhrase:
                    validationMessage = TextResources.SearchResultBlankPhrase;
                    break;
                case SearchTextValidationStatus.InvalidWordCluster:
                    validationMessage = TextResources.SearchResultInvalidWordClusters;
                    break;
                case SearchTextValidationStatus.InvalidSearchText:
                    validationMessage = TextResources.SearchResultInvalidSearchText;
                    break;
                case SearchTextValidationStatus.InvalidNotText:
                    validationMessage = TextResources.SearchResultInvalidNotText;
                    break;
            }
            return validationMessage;
        }

        /// <summary>
        /// Validates the date.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string ValidateDate(string startDate, string endDate)
        {
            var startDateValue = new DateTime();
            var endDateValue = new DateTime();
            var validationMessage = string.Empty;
            var regDate = new Regex(DateRegex.Date, RegexOptions.None, TimeSpan.FromSeconds(60));

            if (string.IsNullOrWhiteSpace(startDate) || !IsValidDate(startDate))
            {
                validationMessage = TextResources.AdminReportsAuditTrailInvalidStartDateMessage;
            }
            if (startDate != null && string.IsNullOrWhiteSpace(validationMessage) && regDate.IsMatch(startDate))
            {
                startDateValue = DateTime.ParseExact(startDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            }
            if (string.IsNullOrWhiteSpace(endDate) || !IsValidDate(endDate))
            {
                validationMessage = TextResources.AdminReportsAuditTrailInvalidEndDateMessage;
            }
            if (!string.IsNullOrWhiteSpace(endDate) && regDate.IsMatch(endDate))
            {
                endDateValue = DateTime.ParseExact(endDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                if (endDateValue.Equals(DateTime.Now.Date))
                {
                    endDateValue = DateTime.Now.Date;
                }
            }
            if (startDateValue > DateTime.Now.Date)
            {
                validationMessage = TextResources.AdminReportsAuditTrailInvalidStartDateMessage;
            }
            if (endDateValue > DateTime.Now.Date)
            {
                validationMessage = TextResources.AdminReportsAuditTrailInvalidEndDateMessage;
            }
            if (string.IsNullOrWhiteSpace(validationMessage) && startDateValue > endDateValue)
            {
                validationMessage = TextResources.AdminReportsAuditTrailInvalidDateRange;
            }
            if (string.IsNullOrWhiteSpace(validationMessage) && endDateValue > startDateValue)
            {
                var yearDifference = endDateValue.Date.Year - startDateValue.Date.Year;
                if (yearDifference > ConfigurationParameter.MaxYearForReporting)
                {
                    validationMessage = TextResources.AdminReportsAuditTrailInvalidYearDateRange;
                }
            }
            return validationMessage;
        }

        /// <summary>
        /// Gets the report data for audit trails.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="auditTrailReportViewModel">The audit trail report view model.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        private JsonResult GetReportDataForAuditTrails(AuditTrailRequest request, AuditTrailReportViewModel auditTrailReportViewModel)
        {
            string validationMessage;
            JsonResult auditTrailReportActionResult;
            if (!string.IsNullOrWhiteSpace(auditTrailReportViewModel.SearchText))
            {
                validationMessage = ValidateSearchText(auditTrailReportViewModel.SearchText);
                if (!string.IsNullOrWhiteSpace(validationMessage))
                {
                    return Json(new
                    {
                        success = false,
                        valmessage = validationMessage,
                    }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
                }
            }
            if (string.IsNullOrWhiteSpace(auditTrailReportViewModel.EndDate))
            {
                auditTrailReportViewModel.EndDate = DateTime.Now.Date.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            }
            validationMessage = ValidateDate(auditTrailReportViewModel.StartDate, auditTrailReportViewModel.EndDate);
            if (string.IsNullOrWhiteSpace(validationMessage))
            {
                request.StartDate = DateTime.ParseExact(auditTrailReportViewModel.StartDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                request.EndDate = DateTime.ParseExact(auditTrailReportViewModel.EndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            }
            request.UserId = SessionManager.UserId ?? 0;
            var auditTrailListResponse = AuditTrailReportService.GetReport(request);
            if (string.IsNullOrWhiteSpace(validationMessage))
            {
                auditTrailReportActionResult = Json(
                   new
                   {
                       success = auditTrailListResponse != null && auditTrailListResponse.Status == ResponseStatus.Success,
                       response = auditTrailListResponse
                   }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            else
            {
                auditTrailReportActionResult = Json(
                   new
                   {
                       success = false,
                       valmessage = validationMessage,
                       response = auditTrailListResponse
                   }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            return auditTrailReportActionResult;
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

        #endregion
    }
}