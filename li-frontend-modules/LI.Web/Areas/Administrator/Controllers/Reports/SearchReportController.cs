using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Model.BusinessModel.SubSite;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Reports;
using LI.Web.Areas.Administrator.Models.Report;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Search report controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.SalesAdministrator, UserRole.CompanyAdministrator }, RestrictSalesAdmin = true)]
    public class SearchReportController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The default criteria provider service proxy
        /// </summary>
        private IDefaultCriteriaProviderServiceProxy _defaultCriteriaProviderServiceProxy;

        /// <summary>
        /// The search report service proxy
        /// </summary>
        private ISearchReportServiceProxy _searchReportServiceProxy;

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the content management service.
        /// </summary>
        /// <value>
        /// The content management service.
        /// </value>
        public IDefaultCriteriaProviderServiceProxy DefaultCriteriaProviderService
        {
            get => _defaultCriteriaProviderServiceProxy ?? (_defaultCriteriaProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _defaultCriteriaProviderServiceProxy = value;
        }

        /// <summary>
        /// Gets or sets the content management service.
        /// </summary>
        /// <value>
        /// The content management service.
        /// </value>
        public ISearchReportServiceProxy SearchReportService
        {
            get => _searchReportServiceProxy ?? (_searchReportServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISearchReportServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _searchReportServiceProxy = value;
        }

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILoggingManager LogManager
        {
            get => _logManager ?? (_logManager = new LoggingManager());
            set => _logManager = value;
        }

        #endregion

        #region Actions

        /// <summary>
        /// Entry point for this controller.
        /// </summary>
        /// <param name="fromSalesReportPage">From sales report page.</param>
        /// <returns>
        /// Returns view
        /// </returns>
        public ActionResult Index(bool fromSalesReportPage)
        {
            if (Request.Url != null)
            {
                var currentRequestUrl = Request.Url.ToString();
                if (!string.IsNullOrWhiteSpace(currentRequestUrl) && ((currentRequestUrl.IndexOf("/salesreport", StringComparison.OrdinalIgnoreCase) != -1 && !SessionManager.UserRoles.Contains(UserRole.SalesAdministrator)) || (currentRequestUrl.IndexOf("/liadminreport", StringComparison.OrdinalIgnoreCase) != -1 && !IsLIAdmin)))
                {
                    return Redirect(string.Format(CultureInfo.InvariantCulture, "~/{0}?{1}=F", "usermenu/logoff/", GeneralQueryStringKey.HomeLogOff));
                }
            }
            var searchReportData = DefaultCriteriaProviderService.GetSearchReportGeneralFilters(IsCompanyAdmin ? SessionManager.CompanyId : null);
            var searchReportViewModel = Mapper.Map<LI.Model.BusinessModel.Reports.Search.SearchReportData, SearchReportViewModel>(searchReportData);
            searchReportViewModel.ReportPeriods.AddRange(ReportsHelper.GetReportPeriods());
            if (searchReportViewModel.Applications.Count > 0)
            {
                var index = searchReportViewModel.Applications.ToList().FindIndex(x => string.Equals(x.ApplicationName, Application.AllApplications, StringComparison.Ordinal));
                if (index >= 0)
                {
                    searchReportViewModel.Applications.ElementAt(index).ApplicationName = TextResources.AdminReportAllApplication;
                }
            }
            var subSites = searchReportViewModel.SubSites.ToList();
            subSites.Insert(0, new SubSiteInformation { Name = TextResources.SelectAllSites });
            searchReportViewModel.SubSites.Clear();
            searchReportViewModel.SubSites.AddRange(subSites);
            var firstDayOfYear = new DateTime(DateTime.Now.Year, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
            searchReportViewModel.StartDate = firstDayOfYear.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            searchReportViewModel.EndDate = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            searchReportViewModel.IsFromSalesReportPage = fromSalesReportPage;
            if (IsLIAdmin || fromSalesReportPage)
            {
                searchReportViewModel.DisplayLimit.AddRange(GetFrequentSearchesDataLimit());
                searchReportViewModel.CustomerSegments.Clear();
                searchReportViewModel.CustomerSegments.AddRange(CommonFunction.GetCustomerSegments(searchReportData.CustomerSegmentItems));
                searchReportViewModel.CustomerSegmentUnits.Clear();
                searchReportViewModel.CustomerSegmentUnits.AddRange(CommonFunction.GetCustomerSegmentUnits(searchReportData.CustomerSegmentUnitItems));
                searchReportViewModel.Companies.Clear();
                searchReportViewModel.Companies.AddRange(CommonFunction.GetCompanies());
                if (SessionManager.UserRoles.Contains(UserRole.SalesAdministrator) && fromSalesReportPage)
                {
                    searchReportViewModel.AccountManagers.Clear();
                    searchReportViewModel.AccountManagers.AddRange(CommonFunction.GetAccountManagers(DefaultCriteriaProviderService.GetAccountManagers()));
                }
            }
            return View(searchReportViewModel);
        }

        /// <summary>
        /// Gets the total search filter report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="fromSalesReportPage">From sales report page.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetTotalSearchesReport(SearchReportRequest request, bool fromSalesReportPage)
        {
            if (request != null)
            {
                if (!DataValidator.IsValid(fromSalesReportPage.ToString(), request.SalesReportPageHashCode))
                {
                    return Json(new { success = false, errorMessage = TextResources.InvalidRequestMessage }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                try
                {
                    SetFilters(request, fromSalesReportPage);
                    SetEmailDomains(request);
                    var searchReportRequest = Mapper.Map<SearchReportRequest, LI.Model.BusinessModel.Reports.Search.SearchReportRequest>(request);
                    searchReportRequest.UserId = SessionManager.UserId ?? 0;
                    var response = SearchReportService.GetTotalSearchesReport(searchReportRequest);
                    return Json(new { success = response.ChartData.Count > 0, response, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                catch (HttpException ex)
                {
                    return Json(new { success = false, errorMessage = GetErrorMessage(ex) }, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the total searches per segment report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetTotalSearchesPerSegmentReport(SearchReportRequest request)
        {
            if (request != null)
            {
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                try
                {
                    SetEmailDomains(request);
                    var searchReportRequest = Mapper.Map<SearchReportRequest, LI.Model.BusinessModel.Reports.Search.SearchReportRequest>(request);
                    searchReportRequest.UserId = SessionManager.UserId ?? 0;
                    var response = SearchReportService.GetTotalSearchesPerSegmentReport(searchReportRequest);
                    return Json(new { success = response.Count > 0, response, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                catch (HttpException ex)
                {
                    return Json(new { success = false, errorMessage = GetErrorMessage(ex) }, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the frequent searches report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetFrequentSearchesReport(SearchReportRequest request)
        {
            if (request != null)
            {
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                try
                {
                    SetEmailDomains(request);
                    var searchReportRequest = Mapper.Map<SearchReportRequest, LI.Model.BusinessModel.Reports.Search.SearchReportRequest>(request);
                    searchReportRequest.UserId = SessionManager.UserId ?? 0;
                    var response = SearchReportService.GetFrequentSearchesReport(searchReportRequest);
                    var isSuccess = response.SearchData.Count > 0 || response.ChartData.Count > 0;
                    return Json(new { success = isSuccess, response, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                catch (HttpException ex)
                {
                    return Json(new { success = false, errorMessage = GetErrorMessage(ex) }, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the search performance report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns action result</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetSearchPerformanceReport(SearchReportRequest request)
        {
            if (request != null)
            {
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                try
                {
                    var searchReportRequest = Mapper.Map<SearchReportRequest, LI.Model.BusinessModel.Reports.Search.SearchReportRequest>(request);
                    searchReportRequest.UserId = SessionManager.UserId ?? 0;
                    var response = SearchReportService.GetSearchPerformanceReport(searchReportRequest);
                    return Json(new { success = response.ChartData.Count > 0, response, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                catch (HttpException ex)
                {
                    return Json(new { success = false, errorMessage = GetErrorMessage(ex) }, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the total search filter report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="reportType">Type of the report.</param>
        /// <param name="fromSalesReportPage">From sales report page.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SearchReportExport(SearchReportRequest request, string reportType, bool fromSalesReportPage)
        {
            if (request != null)
            {
                if ((string.Equals(reportType, SearchReportType.TotalSearches, StringComparison.OrdinalIgnoreCase) || string.Equals(reportType, SearchReportType.UniqueUsers, StringComparison.OrdinalIgnoreCase)) && !DataValidator.IsValid(fromSalesReportPage.ToString(), request.SalesReportPageHashCode))
                {
                    return Json(new { success = false, errorMessage = TextResources.InvalidRequestMessage }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                try
                {
                    SetFilters(request, fromSalesReportPage);
                    SetEmailDomains(request);
                    var searchReportRequest = Mapper.Map<SearchReportRequest, LI.Model.BusinessModel.Reports.Search.SearchReportRequest>(request);
                    searchReportRequest.UserId = SessionManager.UserId ?? 0;
                    searchReportRequest.ReportType = reportType;
                    SearchReportService.SendSearchReport(searchReportRequest);
                    return Json(new { success = true }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                catch (HttpException ex)
                {
                    return Json(new { success = false, errorMessage = GetErrorMessage(ex) }, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Saves the report export schedule.
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SaveReportExportSchedule(ReportExportScheduleData<SearchReportRequest> request, bool fromSalesReportPage, string reportCodeHash)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                if (!DataValidator.IsValid(request.ReportCode, reportCodeHash) || !DataValidator.IsValid(request.ReportExportScheduleFiltersData.ReportType, reportCodeHash) || !DataValidator.IsValid(fromSalesReportPage.ToString(), request.ReportExportScheduleFiltersData.SalesReportPageHashCode))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
                }
                if (!CommonFunction.IsValidEmailAddress(request.Email))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.SearchResultsEmailSearchResultsEmailIsValidation), ContentType.ApplicationJson, Encoding.UTF8);
                }
                SetFilters(request.ReportExportScheduleFiltersData, fromSalesReportPage);
                SetEmailDomains(request.ReportExportScheduleFiltersData);
                request.ScheduleType = string.Equals(request.ScheduleType, ReportScheduleType.Monthly, StringComparison.OrdinalIgnoreCase) ? request.ScheduleType : ReportScheduleType.Weekly;
                var scheduledRequest = Mapper.Map<ReportExportScheduleData<SearchReportRequest>, LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.Search.SearchReportRequest>>(request);
                scheduledRequest.UserId = SessionManager.UserId ?? 0;
                scheduledRequest.ScheduledFor = ReportsHelper.GetScheduledFor(fromSalesReportPage);
                response.Success = true;
                response.Data = SearchReportService.SaveExportSchedule(scheduledRequest);
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the export schedules.
        /// </summary>
        /// <param name="reportCode">The report code.</param>
        /// <param name="reportCodeHash">The report code hash.</param>
        /// <param name="isFromSalesReportPage">Set to true, if it is from sales report page.</param>
        /// <param name="salesReportPageHashCode">The sales report page hash code.</param>
        /// <returns>
        /// Returns export schedule data
        /// </returns>
        public JsonResult GetExportSchedules(string reportCode, string reportCodeHash, bool isFromSalesReportPage, string salesReportPageHashCode)
        {
            var response = new JsonResponse();
            if (!string.IsNullOrWhiteSpace(reportCode))
            {
                if (!DataValidator.IsValid(reportCode, reportCodeHash) || !DataValidator.IsValid(isFromSalesReportPage.ToString(), salesReportPageHashCode))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
                }
                var data = SearchReportService.GetExportSchedules(SessionManager.UserId ?? 0, reportCode, ReportsHelper.GetScheduledFor(isFromSalesReportPage));
                if (data.HasItem())
                {
                    response.Success = true;
                    response.Data = data;
                }
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Sets the email domains.
        /// </summary>
        /// <param name="searchReportRequest">The search report request.</param>
        private static void SetEmailDomains(SearchReportRequest searchReportRequest)
        {
            if (searchReportRequest.EmailDomains.HasItem() && IsLIAdmin)
            {
                var emailDomains = new List<string>();
                foreach (var item in searchReportRequest.EmailDomains)
                {
                    if (!item.Contains("@"))
                    {
                        emailDomains.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}", "@", item));
                    }
                    else
                    {
                        emailDomains.Add(item);
                    }
                }
                searchReportRequest.EmailDomains.Clear();
                searchReportRequest.EmailDomains.AddRange(emailDomains);
            }
            else
            {
                searchReportRequest.EmailDomains.Clear();
            }
        }

        /// <summary>
        /// Gets the frequent searches data limit.
        /// </summary>
        /// <returns>
        /// Returns the frequent searches data limit.
        /// </returns>
        private static ICollection<SelectListItem> GetFrequentSearchesDataLimit()
        {
            var frequentSearchesDataLimits = new[] { 20, 50, 100, 150 };
            var frequentSearchesDataLimitList = new List<SelectListItem>();
            frequentSearchesDataLimitList.AddRange(frequentSearchesDataLimits.Select(x => new SelectListItem { Text = x.ToString(CultureInfo.InvariantCulture), Value = x.ToString(CultureInfo.InvariantCulture) }).ToList());
            return frequentSearchesDataLimitList;
        }

        /// <summary>
        /// Gets the error message.
        /// </summary>
        /// <param name="ex">The ex.</param>
        /// <returns>Returns error message</returns>
        private string GetErrorMessage(HttpException ex)
        {
            var errorId = LoggingManager.AddErrorId(ex);
            LogManager.LogException(ex, ControllerContext.HttpContext);
            return ex.ToString().Contains("org.apache.solr.common.SolrException") || ex.ToString().Contains("org.apache.solr.search.SyntaxError")
                ? string.Format(CultureInfo.InvariantCulture, @"{0}[{1}]: {2} [{3}]: {4}", TextResources.SolrSearchSyntaxErrorMessage, TextResources.ErrorId, errorId, TextResources.Timestamp, CultureManager.GetLongDateTime(DateTime.Now))
                : string.Format(CultureInfo.InvariantCulture, @"{0}[{1}]: {2} [{3}]: {4}", TextResources.ClientSideApplicationErrorMessage, TextResources.ErrorId, errorId, TextResources.Timestamp, CultureManager.GetLongDateTime(DateTime.Now));
        }

        /// <summary>
        /// Gets indicating whether this instance is company admin with enable new company admin reports.
        /// </summary>
        /// <value>
        /// <c>true</c> if current user is company admin with enable new company admin reports; otherwise, <c>false</c>.
        /// </value>
        private static bool IsCompanyAdmin => SessionManager.UserRoles.Contains(UserRole.CompanyAdministrator);

        /// <summary>
        /// Gets a value indicating whether this instance is li admin.
        /// </summary>
        /// <value>
        /// if current user is li admin then <c>true</c> otherwise <c>false</c>.
        /// </value>
        private static bool IsLIAdmin => SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator);

        /// <summary>
        /// Sets the filters.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="fromSalesReportPage">From sales report page then set to true.</param>
        private static void SetFilters(SearchReportRequest request, bool fromSalesReportPage)
        {
            if (SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator, StringComparer.OrdinalIgnoreCase) && !fromSalesReportPage)
            {
                request.AccountManagers.Clear();
            }
            else if (SessionManager.UserRoles.Contains(UserRole.SalesAdministrator, StringComparer.OrdinalIgnoreCase) && fromSalesReportPage)
            {
                request.SearchQuery = null;
            }
            else
            {
                request.SearchQuery = null;
                request.CustomerSegmentNames.Clear();
                request.CustomerSegmentUnitNames.Clear();
                request.CompanyIds.Clear();
                request.AccountManagers.Clear();
                request.CompanyIds.AddRange(new List<int> { SessionManager.CompanyId ?? 0 });
            }
        }

        #endregion
    }
}