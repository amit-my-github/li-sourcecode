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
using System.Net;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    ///  Visit controller.
    /// </summary>
    /// <seealso cref="Controller" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class VisitController : BaseController
    {

        #region Member variables

        /// <summary>
        /// The default criteria provider service proxy
        /// </summary>
        private IDefaultCriteriaProviderServiceProxy _defaultCriteriaProviderServiceProxy;

        /// <summary>
        /// The department and function list provider service proxy
        /// </summary>
        private IDepartmentAndFunctionAreaListProviderServiceProxy _departmentAndFunctionListProviderServiceProxy;

        /// <summary>
        /// The company management service proxy
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementServiceProxy;

        /// <summary>
        /// The application result service proxy
        /// </summary>
        private IUserVisitReportServiceProxy _userVisitReportServiceProxy;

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
        /// Gets a value indicating whether this instance is LI admin.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is LI admin; otherwise, <c>false</c>.
        /// </value>
        private static bool IsLiAdmin
        {
            get
            {
                return SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator);
            }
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
        /// Gets or sets the application usage report service proxy.
        /// </summary>
        /// <value>
        /// The application usage report service proxy.
        /// </value>
        public IUserVisitReportServiceProxy UserVisitReportServiceProxy
        {
            get
            {
                return _userVisitReportServiceProxy ?? (_userVisitReportServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserVisitReportServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _userVisitReportServiceProxy = value; }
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

        #region Actions

        // GET: Administrator/Visit
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            VisitUsageReportData visitUsageReportData;
            VisitReportViewModel userVisitReportViewModel;
            if (UserRoleManagement.IsAccessible(new List<string> { UserRole.CompanyAdministrator }))
            {
                var companyId = SessionManager.CompanyId ?? 0;
                visitUsageReportData = DefaultCriteriaProviderServiceProxy.GetVisitReportData(companyId);
                userVisitReportViewModel = Mapper.Map<VisitUsageReportData, VisitReportViewModel>(visitUsageReportData);
                userVisitReportViewModel.CompanyId = companyId;
                userVisitReportViewModel.CompanyName = SessionManager.CompanyName;
            }
            else
            {
                visitUsageReportData = DefaultCriteriaProviderServiceProxy.GetVisitReportData(null);
                userVisitReportViewModel = Mapper.Map<VisitUsageReportData, VisitReportViewModel>(visitUsageReportData);
            }
            if (userVisitReportViewModel.Applications != null && userVisitReportViewModel.Applications.Count > 0 && userVisitReportViewModel.Applications.Any())
            {
                var index = userVisitReportViewModel.Applications.ToList().FindIndex(x => x.ApplicationName.Equals(LI.Core.Common.Constants.Application.AllApplications));
                if (index >= 0)
                {
                    userVisitReportViewModel.Applications.ElementAt(index).ApplicationName = TextResources.AdminReportAllApplication;
                }
            }
            var item = new SubSiteInformation { Name = TextResources.SelectAllSites };
            userVisitReportViewModel.SubSites.Insert(0, item);
            userVisitReportViewModel.CustomerSegments.Clear();
            userVisitReportViewModel.CustomerSegments.AddRange(GetCustomerSegments(userVisitReportViewModel.CustomerSegmentName));
            userVisitReportViewModel.TotalTimeLimit.AddRange(GetReportPeriods());
            userVisitReportViewModel.StartDate = DateTime.Now.AddDays(-365).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            userVisitReportViewModel.EndDate = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);

            return View(userVisitReportViewModel);
        }

        /// <summary>
        /// Gets the customer segment.
        /// </summary>
        /// <param name="customerSegmentsGroup">The customer segments group.</param>
        /// <returns>Returns customer segments data</returns>
        private static ICollection<SelectListItem> GetCustomerSegments(ICollection<CustomerSegment> customerSegmentsGroup)
        {
            List<SelectListItem> selectedListitems = null;
            if (customerSegmentsGroup.HasItem())
            {
                selectedListitems = new List<SelectListItem>();
                foreach (var segmentGroup in customerSegmentsGroup.Select(x => x.CustomerSegmentUnitName).Distinct())
                {
                    var group = new SelectListGroup { Name = segmentGroup };
                    selectedListitems.AddRange(customerSegmentsGroup.Where(x => string.Equals(x.CustomerSegmentUnitName, segmentGroup, StringComparison.OrdinalIgnoreCase)).Select(x => new SelectListItem
                    {
                        Text = x.Name,
                        Value = x.Id.ToString(CultureInfo.InvariantCulture),
                        Group = group
                    }).ToList());
                }
            }
            return selectedListitems;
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
            var autoCompleteList = new List<AutoCompleteSuggestion>();
            if (companyData != null)
            {
                var governmentCompaniesData = string.Empty;
                if (string.IsNullOrWhiteSpace(query))
                {
                    var autoCompleteSuggestion = new AutoCompleteSuggestion();
                    var governmentCompanies = companyData.Where(item => item.CompanyType == CompanyType.Government);
                    governmentCompaniesData = governmentCompanies.Aggregate(governmentCompaniesData, (current, governmentCompany) => string.IsNullOrWhiteSpace(current) ? Convert.ToString(governmentCompany.CompanyId, CultureInfo.InvariantCulture) : string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", current, ",", Convert.ToString(governmentCompany.CompanyId, CultureInfo.InvariantCulture)));
                    autoCompleteSuggestion.Value = TextResources.AdminApplicationUsageReportAllGovernmentCompanies;
                    autoCompleteSuggestion.Data = governmentCompaniesData;
                    autoCompleteList.Add(autoCompleteSuggestion);
                }
                autoCompleteList.AddRange(companyData.Select(items => new AutoCompleteSuggestion
                {
                    Value = items.CompanyName,
                    Data = items.CompanyId.ToString(CultureInfo.InvariantCulture)
                }));
            }
            var result = new AutoCompleteResultsAdvance
            {
                Query = query,
                Suggestions = autoCompleteList
            };
            return new JsonNetActionResult(result);
        }

        /// <summary>
        /// Gets the report data.
        /// </summary>
        /// <param name="userVisitUsageReportRequest">The application usage report request.</param>
        /// <returns>Returns the report data for display the map</returns>  
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetReportData(UserVisitReportRequest userVisitUsageReportRequest)
        {
            if (userVisitUsageReportRequest != null)
            {
                var message = CommonFunction.GetDateValidationMessage(userVisitUsageReportRequest.StartDate, userVisitUsageReportRequest.EndDate);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                userVisitUsageReportRequest.CompanyIds = IsLiAdmin ? userVisitUsageReportRequest.CompanyIds : new List<int> { SessionManager.CompanyId ?? 0 };
                userVisitUsageReportRequest.UserId = SessionManager.UserId ?? 0;
                SetValidDateForReport(userVisitUsageReportRequest, true);
                var response = UserVisitReportServiceProxy.GetChart(userVisitUsageReportRequest);
                return Json(new { success = true, response }, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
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
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetDepartment(DepartmentRequest departmentRequest)
        {
            departmentRequest.CompanyId = IsLiAdmin ? departmentRequest.CompanyId : SessionManager.CompanyId ?? 0;
            var response = DepartmentAndFunctionListProviderServiceProxy.GetDepartmentData(departmentRequest) as List<string>;
            if (response != null && response.Any())
            {

                response.Insert(0, TextResources.AdminUserVisitAllDepartment);
                response.Insert(1, TextResources.None);
            }
            else
            {
                var departmentData = new List<string>
                    {
                        TextResources.AdminUserVisitAllDepartment,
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
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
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
                response.Insert(0, TextResources.AdminUserVisitAllFunction);
                response.Insert(1, TextResources.None);
            }
            else
            {
                var functionData = new List<string>
                    {
                        TextResources.AdminUserVisitAllFunction,
                        TextResources.None
                    };
                response = functionData;
            }
            return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Get the report periods.
        /// </summary>
        /// <returns>The list of report periods.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static ICollection<SelectListItem> GetReportPeriods()
        {
            return new List<SelectListItem>
                {
                    new SelectListItem
                        {
                            Text = TextResources.AdminReportTotalPerWeek,
                            Value = ReportPeriod.Week
                        },
                    new SelectListItem
                        {
                            Text = TextResources.AdminReportTotalPerMonth,
                            Value = ReportPeriod.Month
                        },
                        new SelectListItem
                        {
                           Text = TextResources.AdminReportTotalPerQuarter,
                            Value = ReportPeriod.Quarter
                        },
                        new SelectListItem
                        {
                           Text = TextResources.AdminReportTotalPerYear,
                            Value = ReportPeriod.Year
                        }
                };
        }

        /// <summary>
        /// Gets the drilldown report data.
        /// </summary>
        /// <param name="userVisitUsageReportRequest">The user visit report request.</param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetDrilldownReportData(UserVisitReportRequest userVisitUsageReportRequest)
        {
            if (userVisitUsageReportRequest != null)
            {
                var message = CommonFunction.GetDateValidationMessage(userVisitUsageReportRequest.StartDate, userVisitUsageReportRequest.EndDate);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                userVisitUsageReportRequest.CompanyIds = IsLiAdmin ? userVisitUsageReportRequest.CompanyIds : new List<int> { SessionManager.CompanyId ?? 0 };
                userVisitUsageReportRequest.UserId = SessionManager.UserId ?? 0;
                var response = UserVisitReportServiceProxy.GetDrilldown(userVisitUsageReportRequest);
                return Json(new { success = true, response }, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Exports the specified user visits report view model.
        /// </summary>
        /// <param name="userVisitReportViewModel">The source report view model.</param>
        /// <returns>Returns report list in format of excel</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult Export(VisitReportViewModel userVisitReportViewModel)
        {
            if (userVisitReportViewModel != null)
            {
                var userVisitReportRequest = new UserVisitReportRequest
                {
                    DepartmentName = userVisitReportViewModel.Department,
                    FunctionName = userVisitReportViewModel.Function,
                    StartDate = DateTime.ParseExact(userVisitReportViewModel.StartDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                    EndDate = DateTime.ParseExact(userVisitReportViewModel.EndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                    ApplicationId = userVisitReportViewModel.ApplicationId,
                    ReportPeriod = userVisitReportViewModel.ReportPeriod,
                    SegmentName = userVisitReportViewModel.Segment,
                    SubSiteId = userVisitReportViewModel.SubSiteId,
                    UserId = SessionManager.UserId ?? 0
                };
                if (IsLiAdmin && userVisitReportViewModel.CompanyId != 0)
                {
                    userVisitReportRequest.CompanyIds = new List<int> { userVisitReportViewModel.CompanyId };
                }
                SetValidDateForReport(userVisitReportRequest, false);
                var response = UserVisitReportServiceProxy.Export(userVisitReportRequest);
                return File(response, Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), string.Format(CultureInfo.InvariantCulture, "{0}{1}", TextResources.AdminUserVisitHeader, ".xlsx"));
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Sets the valid date for report.
        /// </summary>
        /// <param name="userVisitReportRequest">The application usage report request.</param>
        /// <param name="isCallForChartReport">Set true if call is for chart report otherwise false.</param>
        private static void SetValidDateForReport(UserVisitReportRequest userVisitReportRequest, bool isCallForChartReport)
        {
            var maxTimePeriodLimit = isCallForChartReport ? Core.Configuration.ConfigurationParameter.MaxYearForReporting : Core.Configuration.ConfigurationParameter.MaxDaysForReportExport;
            var timeDifference = isCallForChartReport ? userVisitReportRequest.EndDate.Year - userVisitReportRequest.StartDate.Year : (userVisitReportRequest.EndDate - userVisitReportRequest.StartDate).TotalDays;
            if (timeDifference > maxTimePeriodLimit && !SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator))
            {
                userVisitReportRequest.EndDate = isCallForChartReport ? userVisitReportRequest.StartDate.AddYears(maxTimePeriodLimit) : userVisitReportRequest.StartDate.AddDays(maxTimePeriodLimit);
                if (userVisitReportRequest.EndDate > DateTime.Now)
                {
                    userVisitReportRequest.EndDate = DateTime.Now;
                }
            }
        }

        #endregion
    }
}