using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.SubSite;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Reports;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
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
    /// Application usage controller.
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator }, RestrictPublisherAdmin = true)]
    public class ApplicationUsageController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The default criteria provider service proxy
        /// </summary>
        private IDefaultCriteriaProviderServiceProxy _defaultCriteriaProviderServiceProxy;

        /// <summary>
        /// The application result service proxy
        /// </summary>
        private IApplicationUsageReportServiceProxy _applicationUsageReportServiceProxy;

        /// <summary>
        /// The department and function list provider service proxy
        /// </summary>
        private IDepartmentAndFunctionAreaListProviderServiceProxy _departmentAndFunctionListProviderServiceProxy;

        /// <summary>
        /// The company management service proxy
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementServiceProxy;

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
        public IDefaultCriteriaProviderServiceProxy DefaultCriteriaProviderServiceProxy
        {
            get
            {
                return _defaultCriteriaProviderServiceProxy ?? (_defaultCriteriaProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _defaultCriteriaProviderServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the application usage report service proxy.
        /// </summary>
        /// <value>
        /// The application usage report service proxy.
        /// </value>
        public IApplicationUsageReportServiceProxy ApplicationUsageReportServiceProxy
        {
            get
            {
                return _applicationUsageReportServiceProxy ?? (_applicationUsageReportServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IApplicationUsageReportServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _applicationUsageReportServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the department and function list provider service proxy.
        /// </summary>
        /// <value>
        /// The department and function provider service proxy.
        /// </value>
        public IDepartmentAndFunctionAreaListProviderServiceProxy DepartmentAndFunctionListProviderServiceProxy
        {
            get
            {
                return _departmentAndFunctionListProviderServiceProxy ?? (_departmentAndFunctionListProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDepartmentAndFunctionAreaListProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _departmentAndFunctionListProviderServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the company management service proxy.
        /// </summary>
        /// <value>
        /// The company management service proxy.
        /// </value>
        public ICompanyManagementServiceProxy CompanyManagementServiceProxy
        {
            get
            {
                return _companyManagementServiceProxy ?? (_companyManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _companyManagementServiceProxy = value; }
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

        #endregion

        #region Action

        /// <summary>
        /// Default action method for application usage report page.
        /// </summary>
        /// <returns>Returns Action result</returns>
        public ActionResult Index()
        {
            ApplicationUsageReportData applicationUsageReportData;
            ApplicationUsageReportViewModel applicationUsageReportViewModel;
            var searchType = new Dictionary<string, string>();
            if (UserRoleManagement.IsAccessible(new List<string> { UserRole.CompanyAdministrator }))
            {
                var companyId = SessionManager.CompanyId ?? 0;
                applicationUsageReportData = DefaultCriteriaProviderServiceProxy.GetApplicationReportData(companyId);
                applicationUsageReportViewModel = Mapper.Map<ApplicationUsageReportData, ApplicationUsageReportViewModel>(applicationUsageReportData);
                applicationUsageReportViewModel.CompanyId = companyId;
                applicationUsageReportViewModel.CompanyName = SessionManager.CompanyName;
            }
            else
            {
                applicationUsageReportData = DefaultCriteriaProviderServiceProxy.GetApplicationReportData(null);
                applicationUsageReportViewModel = Mapper.Map<ApplicationUsageReportData, ApplicationUsageReportViewModel>(applicationUsageReportData);
            }
            searchType.Add(TextResources.AdminApplicationUsageReportSearchTypeTextSearchType, ReportSearchType.TextSearchType);
            searchType.Add(TextResources.References, ReportSearchType.CrossReferenceType);
            applicationUsageReportViewModel.SearchType = searchType;
            if (applicationUsageReportViewModel.Applications != null && applicationUsageReportViewModel.Applications.Count > 0 && applicationUsageReportViewModel.Applications.Any())
            {
                var index = applicationUsageReportViewModel.Applications.ToList().FindIndex(x => x.ApplicationName.Equals(LI.Core.Common.Constants.Application.AllApplications));
                if (index >= 0)
                {
                    applicationUsageReportViewModel.Applications.ElementAt(index).ApplicationName = TextResources.AdminReportAllApplication;
                }
            }
            var item = new SubSiteInformation { Name = TextResources.SelectAllSites };
            applicationUsageReportViewModel.SubSites.Insert(0, item);
            applicationUsageReportViewModel.TotalTimeLimit.AddRange(ReportsHelper.GetReportPeriods());
            applicationUsageReportViewModel.StartDate = DateTime.Now.AddDays(-365).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            applicationUsageReportViewModel.EndDate = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            return View(applicationUsageReportViewModel);
        }

        /// <summary>
        /// Gets the company list based on search query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Returns th company list.</returns>
        [HttpGet]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public ActionResult AutoCompleteCompanyList(string query)
        {
            var companyData = CompanyManagementServiceProxy.GetCompaniesByName(query, false, SessionManager.CompanyId ?? 0, true);
            var autoCompleteSuggestions = new List<AutoCompleteSuggestion>();
            if (companyData != null)
            {
                if (string.IsNullOrWhiteSpace(query))
                {
                    var governmentCompaniesData = string.Empty;
                    var autoCompleteSuggestion = new AutoCompleteSuggestion();
                    var governmentCompanies = companyData.Where(item => item.CompanyType == CompanyType.Government);
                    governmentCompaniesData = governmentCompanies.Aggregate(governmentCompaniesData, (current, governmentCompany) => string.IsNullOrWhiteSpace(current) ? Convert.ToString(governmentCompany.CompanyId, CultureInfo.InvariantCulture) : string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", current, ",", Convert.ToString(governmentCompany.CompanyId, CultureInfo.InvariantCulture)));
                    autoCompleteSuggestion.Value = TextResources.AdminApplicationUsageReportAllGovernmentCompanies;
                    autoCompleteSuggestion.Data = governmentCompaniesData;
                    autoCompleteSuggestions.Add(autoCompleteSuggestion);
                }
                autoCompleteSuggestions.AddRange(companyData.Select(items => new AutoCompleteSuggestion
                {
                    Value = items.CompanyName,
                    Data = items.CompanyId.ToString(CultureInfo.InvariantCulture)
                }));
            }
            var result = new AutoCompleteResultsAdvance
            {
                Query = query,
                Suggestions = autoCompleteSuggestions
            };
            return new JsonNetActionResult(result);
        }

        /// <summary>
        /// Gets the department.
        /// </summary>
        /// <param name="departmentRequest">The department request.</param>
        /// <returns>
        /// Returns the list of department.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetDepartment(DepartmentRequest departmentRequest)
        {
            departmentRequest.CompanyId = IsLiAdmin ? departmentRequest.CompanyId : SessionManager.CompanyId ?? 0;
            var response = DepartmentAndFunctionListProviderServiceProxy.GetDepartmentData(departmentRequest) as List<string>;
            if (response != null && response.Count > 0)
            {

                response.Insert(0, TextResources.AdminApplicationUsageAllDepartment);
                response.Insert(1, TextResources.None);
            }
            else
            {
                var departmentData = new List<string>
                    {
                        TextResources.AdminApplicationUsageAllDepartment,
                        TextResources.None
                    };
                response = departmentData;
            }
            return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the function.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// /// <param name="department">The department.</param>
        /// <returns>Returns the list of function.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetFunction(int companyId, string department)
        {
            var request = new FunctionRequest
            {
                CompanyId = IsLiAdmin ? companyId : SessionManager.CompanyId ?? 0,
                Department = department
            };
            var response = DepartmentAndFunctionListProviderServiceProxy.GetFunctionData(request);
            if (response.HasItem())
            {
                response.Insert(0, TextResources.AdminApplicationUsageAllFunction);
                response.Insert(1, TextResources.None);
            }
            else
            {
                var functionData = new List<string>
                    {
                        TextResources.AdminApplicationUsageAllFunction,
                        TextResources.None
                    };
                response = functionData;
            }
            return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the report data.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <returns>Returns the report data for display the map</returns>  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetReportData(ApplicationUsageReportRequest applicationUsageReportRequest)
        {
            if (applicationUsageReportRequest != null)
            {
                try
                {
                    var message = CommonFunction.GetDateValidationMessage(applicationUsageReportRequest.StartDate, applicationUsageReportRequest.EndDate);
                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                    }
                    applicationUsageReportRequest.CompanyIds = IsLiAdmin ? applicationUsageReportRequest.CompanyIds : new List<int> { SessionManager.CompanyId ?? 0 };
                    applicationUsageReportRequest.UserId = SessionManager.UserId ?? 0;
                    SetValidDateForReport(applicationUsageReportRequest, true);
                    var response = ApplicationUsageReportServiceProxy.GetChart(applicationUsageReportRequest);
                    return Json(new { success = true, response }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                catch (HttpException ex)
                {
                    return Json(new { success = false, errorMessage = GetErrorMessage(ex) }, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the drill down report data.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <returns>Returns the drill down report data for display the map</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetDrilldownReportData(ApplicationUsageReportRequest applicationUsageReportRequest)
        {
            if (applicationUsageReportRequest != null)
            {
                try
                {
                    var message = CommonFunction.GetDateValidationMessage(applicationUsageReportRequest.StartDate, applicationUsageReportRequest.EndDate);
                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                    }
                    applicationUsageReportRequest.CompanyIds = IsLiAdmin ? applicationUsageReportRequest.CompanyIds : new List<int> { SessionManager.CompanyId ?? 0 };
                    applicationUsageReportRequest.UserId = SessionManager.UserId ?? 0;
                    var response = ApplicationUsageReportServiceProxy.GetDrilldown(applicationUsageReportRequest);
                    return Json(new { success = true, response }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                catch (HttpException ex)
                {
                    return Json(new { success = false, errorMessage = GetErrorMessage(ex) }, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Sends the application usage report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult SendApplicationUsageReport(ApplicationUsageReportViewModel request)
        {
            if (request != null)
            {
                try
                {
                    var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                    }
                    var applicationUsageReportRequest = new ApplicationUsageReportRequest
                    {
                        DepartmentName = request.Department,
                        FunctionName = request.Function,
                        StartDate = DateTime.ParseExact(request.StartDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                        EndDate = DateTime.ParseExact(request.EndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                        ApplicationId = request.ApplicationId,
                        SearchTypeName = request.SearchTypeName,
                        SubSiteId = request.SubSiteId,
                        UserId = SessionManager.UserId ?? 0
                    };
                    if (UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator }))
                    {
                        if (request.CompanyId != 0)
                        {
                            applicationUsageReportRequest.CompanyIds = new List<int> { request.CompanyId };
                        }
                    }
                    else
                    {
                        applicationUsageReportRequest.CompanyIds = new List<int> { SessionManager.CompanyId ?? 0 };
                    }
                    SetValidDateForReport(applicationUsageReportRequest, false);
                    ApplicationUsageReportServiceProxy.SendApplicationUsageReport(applicationUsageReportRequest);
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
        /// Gets a value indicating whether this instance is LI admin.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is LI admin; otherwise, <c>false</c>.
        /// </value>
        private static bool IsLiAdmin
        {
            get
            {
                return
                    SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator);
            }
        }

        /// <summary>
        /// Sets the valid date for report.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <param name="isCallForChartReport">Set true if call is for chart report otherwise false.</param>
        private static void SetValidDateForReport(ApplicationUsageReportRequest applicationUsageReportRequest, bool isCallForChartReport)
        {
            var maxTimePeriodLimit = isCallForChartReport ? Core.Configuration.ConfigurationParameter.MaxYearForReporting : Core.Configuration.ConfigurationParameter.MaxDaysForReportExport;
            var timeDifference = isCallForChartReport ? applicationUsageReportRequest.EndDate.Year - applicationUsageReportRequest.StartDate.Year : (applicationUsageReportRequest.EndDate - applicationUsageReportRequest.StartDate).TotalDays;
            if (timeDifference > maxTimePeriodLimit && !SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator))
            {
                applicationUsageReportRequest.EndDate = isCallForChartReport ? applicationUsageReportRequest.StartDate.AddYears(maxTimePeriodLimit) : applicationUsageReportRequest.StartDate.AddDays(maxTimePeriodLimit);
                if (applicationUsageReportRequest.EndDate > DateTime.Now)
                {
                    applicationUsageReportRequest.EndDate = DateTime.Now;
                }
            }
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
            return string.Format(CultureInfo.InvariantCulture, @"{0}[{1}]: {2} [{3}]: {4}", TextResources.ClientSideApplicationErrorMessage, TextResources.ErrorId, errorId, TextResources.Timestamp, CultureManager.GetLongDateTime(DateTime.Now));
        }

        #endregion
    }
}
