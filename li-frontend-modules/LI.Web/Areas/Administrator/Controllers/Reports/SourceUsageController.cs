using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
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
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Source usage report controller.
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator })]
    public class SourceUsageController : BaseController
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
        /// The _publisher and publication list provider service proxy
        /// </summary>
        private IPublisherAndPublicationListProviderServiceProxy _publisherAndPublicationListProviderServiceProxy;

        /// <summary>
        /// The company management service proxy
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementServiceProxy;

        /// <summary>
        /// The source usage report service proxy
        /// </summary>
        private ISourceUsageReportServiceProxy _sourceUsageReportServiceProxy;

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
        /// Gets or sets the publisher and publication list provider service proxy.
        /// </summary>
        /// <value>
        /// The publisher and publication list provider service proxy.
        /// </value>
        public IPublisherAndPublicationListProviderServiceProxy PublisherAndPublicationListProviderServiceProxy
        {
            get
            {
                return _publisherAndPublicationListProviderServiceProxy ?? (_publisherAndPublicationListProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherAndPublicationListProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _publisherAndPublicationListProviderServiceProxy = value; }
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
        /// Gets or sets the source usage report service proxy.
        /// </summary>
        /// <value>
        /// The source usage report service proxy.
        /// </value>
        public ISourceUsageReportServiceProxy SourceUsageReportServiceProxy
        {
            get
            {
                return _sourceUsageReportServiceProxy ?? (_sourceUsageReportServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISourceUsageReportServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _sourceUsageReportServiceProxy = value; }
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
        /// Default action method for source usage report page.
        /// </summary>
        /// <returns>Returns Action result</returns>
        public ActionResult Index(string isCalledFromExport)
        {
            if (IsPublisherAdminLogin && !SessionManager.AllowAccessOfSourceUsageReportToPublisherAdmin)
            {
                return new HttpStatusCodeResult(HttpStatusCode.Unauthorized);
            }
            var sourceUsageReportModel = GetSourceUsageReportViewModel();
            if (string.Equals(isCalledFromExport, "true", StringComparison.OrdinalIgnoreCase))
            {
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Error,
                    Message = TextResources.AdminReportTimeoutMessage
                };
                sourceUsageReportModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
            }
            return View(sourceUsageReportModel);
        }

        /// <summary>
        /// Gets the company list based on search query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Returns the company list based on company name.</returns>
        [HttpGet]
        public ActionResult AutoCompleteCompanyList(string query)
        {
            if (IsLiAdmin || IsPublisherAdminLogin)
            {
                var companyData = CompanyManagementServiceProxy.GetCompaniesByName(query, IsPublisherAdminLogin, SessionManager.CompanyId ?? 0, IsLiAdmin);
                var autoCompleteSuggestionlist = new List<AutoCompleteSuggestion>();
                if (companyData != null)
                {
                    var govermentCompaniesData = string.Empty;
                    if (string.IsNullOrWhiteSpace(query))
                    {
                        var autoCompleteSuggestion = new AutoCompleteSuggestion();
                        var govermentCompanies = companyData.Where(item => item.CompanyType == CompanyType.Government);
                        govermentCompaniesData = govermentCompanies.Aggregate(govermentCompaniesData, (current, govermentCompany) => string.IsNullOrWhiteSpace(current) ? Convert.ToString(govermentCompany.CompanyId, CultureInfo.InvariantCulture) : string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", current, ",", Convert.ToString(govermentCompany.CompanyId, CultureInfo.InvariantCulture)));
                        if (!IsPublisherAdminLogin && !string.IsNullOrWhiteSpace(govermentCompaniesData))
                        {
                            autoCompleteSuggestion.Value = TextResources.AdminSourceUsageReportAllGovernmentCompanies;
                            autoCompleteSuggestion.Data = govermentCompaniesData;
                            autoCompleteSuggestionlist.Add(autoCompleteSuggestion);
                        }
                    }
                    autoCompleteSuggestionlist.AddRange(companyData.Select(items => new AutoCompleteSuggestion
                    {
                        Value = items.CompanyName,
                        Data = items.CompanyId.ToString(CultureInfo.InvariantCulture)
                    }));
                }
                var result = new AutoCompleteResultsAdvance
                {
                    Query = query,
                    Suggestions = autoCompleteSuggestionlist
                };
                return new JsonNetActionResult(result);
            }
            return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
        }

        /// <summary>
        /// Gets the publisher list based on search query and company identifier.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="company">The company.</param>
        /// <returns>
        /// Returns publishers
        /// </returns>
        [HttpGet]
        public ActionResult AutoCompletePublishers(string query, string company)
        {
            var result = new AutoCompleteResultsAdvance();
            var autoCompleteSuggestionlist = new List<AutoCompleteSuggestion>();
            var publisherAndPublicationRequest = new PublisherAndPublicationRequest();
            var allCompanyIds = new List<int>();
            if (IsPublisherAdminLogin)
            {
                result.Suggestions = autoCompleteSuggestionlist;
                return new JsonNetActionResult(result);
            }
            if (IsCompanyAdmin)
            {
                allCompanyIds.Add(SessionManager.CompanyId ?? 0);
            }
            else if (!string.IsNullOrWhiteSpace(company))
            {
                var companyIds = company.Split(',');
                if (companyIds.Length > 0)
                {
                    allCompanyIds.AddRange(companyIds.Select(item => Convert.ToInt32(item, CultureInfo.InvariantCulture)));
                }
            }
            publisherAndPublicationRequest.CompanyIds = allCompanyIds;
            publisherAndPublicationRequest.Publisher = query;
            var publisherData = PublisherAndPublicationListProviderServiceProxy.GetPublishers(publisherAndPublicationRequest);

            if (publisherData != null && publisherData.Any())
            {
                publisherData.Insert(0, TextResources.AdminSourceUsageAllPublisher);
                autoCompleteSuggestionlist.AddRange(publisherData.Select(items => new AutoCompleteSuggestion
                {
                    Value = items,
                    Data = items
                }));
            }
            result.Query = query;
            result.Suggestions = autoCompleteSuggestionlist;
            return new JsonNetActionResult(result);
        }

        /// <summary>
        /// Gets the publication titles list based on search query , publication title and company identifier.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="company">The company.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns publication titles
        /// </returns>
        [HttpGet]
        public ActionResult AutoCompletePublicationTitles(string query, string company, string publisher)
        {
            var publisherAndPublicationRequest = new PublisherAndPublicationRequest();
            var allCompanyIds = new List<int>();
            if (IsPublisherAdminLogin)
            {
                publisherAndPublicationRequest.LoggedInUserId = SessionManager.UserId ?? 0;
            }
            else if (IsCompanyAdmin)
            {
                allCompanyIds.Add(SessionManager.CompanyId ?? 0);
            }
            if (!string.IsNullOrWhiteSpace(company) && (IsLiAdmin || IsPublisherAdminLogin))
            {
                var companyIds = company.Split(',');
                if (companyIds.Length > 0)
                {
                    allCompanyIds.AddRange(companyIds.Select(item => Convert.ToInt32(item, CultureInfo.InvariantCulture)));
                }
            }
            publisherAndPublicationRequest.CompanyIds = allCompanyIds;
            publisherAndPublicationRequest.Publisher = publisher;
            publisherAndPublicationRequest.PublicationTitle = query;
            var publisherData = PublisherAndPublicationListProviderServiceProxy.GetPublicationTitles(publisherAndPublicationRequest);
            var autoCompleteSuggestions = new List<AutoCompleteSuggestion>();
            if (publisherData != null && publisherData.Any())
            {
                autoCompleteSuggestions.AddRange(new List<AutoCompleteSuggestion>
                {
                    new AutoCompleteSuggestion {Data = PublicationTitleFilter.All, Value = TextResources.AdminSourceUsageAllPublicationTitles},
                    new AutoCompleteSuggestion {Data = PublicationTitleFilter.Public, Value = TextResources.SourceUsageAllPublicPublicationTitles}
                });
                autoCompleteSuggestions.AddRange(publisherData.Select(items => new AutoCompleteSuggestion
                {
                    Value = items.Value,
                    Data = items.Key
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
            if (departmentRequest != null)
            {
                departmentRequest.CompanyId = IsLiAdmin || IsPublisherAdminLogin ? departmentRequest.CompanyId : SessionManager.CompanyId ?? 0;
                var response = DepartmentAndFunctionListProviderServiceProxy.GetDepartmentData(departmentRequest) as List<string>;
                if (response != null && response.Any())
                {
                    response.Insert(0, TextResources.AdminSourceUsageAllDepartment);
                    response.Insert(1, TextResources.None);
                }
                else
                {
                    var departmentData = new List<string>
                    {
                        TextResources.AdminSourceUsageAllDepartment,
                        TextResources.None
                    };
                    response = departmentData;
                }
                return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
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
                CompanyId = IsLiAdmin || IsPublisherAdminLogin ? companyId : SessionManager.CompanyId ?? 0,
                Department = department
            };
            var response = DepartmentAndFunctionListProviderServiceProxy.GetFunctionData(request);
            if (response.HasItem())
            {
                response.Insert(0, TextResources.AdminSourceUsageAllFunction);
                response.Insert(1, TextResources.None);
            }
            else
            {
                var functionData = new List<string>
                    {
                        TextResources.AdminSourceUsageAllFunction,
                        TextResources.None
                    };
                response = functionData;
            }
            return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the report data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>Returns the report data for display the map</returns>  
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetReportData(SourceUsageReportRequest sourceUsageReportRequest)
        {
            if (sourceUsageReportRequest != null)
            {
                var message = CommonFunction.GetDateValidationMessage(sourceUsageReportRequest.StartDate, sourceUsageReportRequest.EndDate);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                if (IsPublisherAdminLogin)
                {
                    sourceUsageReportRequest.IsPublisher = true;
                    sourceUsageReportRequest.LoggedInUserCompanyId = SessionManager.CompanyId ?? 0;
                }
                else if (IsCompanyAdmin)
                {
                    sourceUsageReportRequest.CompanyIds = new List<int> { SessionManager.CompanyId ?? 0 };
                }
                sourceUsageReportRequest.UserId = SessionManager.UserId ?? 0;
                SetValidDateForReport(sourceUsageReportRequest, true);
                var response = SourceUsageReportServiceProxy.GetChart(sourceUsageReportRequest);
                return Json(new { success = true, response }, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the drill down report data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>Returns the drill down report data for display the map</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetDrilldownReportData(SourceUsageReportRequest sourceUsageReportRequest)
        {
            if (sourceUsageReportRequest != null)
            {
                var message = CommonFunction.GetDateValidationMessage(sourceUsageReportRequest.StartDate, sourceUsageReportRequest.EndDate);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                if (IsPublisherAdminLogin)
                {
                    sourceUsageReportRequest.IsPublisher = true;
                    sourceUsageReportRequest.LoggedInUserCompanyId = SessionManager.CompanyId ?? 0;
                    SetSanitizeRequest(sourceUsageReportRequest);
                }
                else if (IsCompanyAdmin)
                {
                    sourceUsageReportRequest.CompanyIds = new List<int> { SessionManager.CompanyId ?? 0 };
                }
                sourceUsageReportRequest.UserId = SessionManager.UserId ?? 0;
                var response = SourceUsageReportServiceProxy.GetDrilldown(sourceUsageReportRequest);
                return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Sends the source usage report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult SendSourceUsageReport(SourceUsageReportViewModel request)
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
                    var sourceUsageReportRequest = new SourceUsageReportRequest
                    {
                        DepartmentName = request.Department,
                        FunctionName = request.Function,
                        Publisher = request.Publisher,
                        PublicationTitle = request.Publication,
                        StartDate = DateTime.ParseExact(request.StartDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                        EndDate = DateTime.ParseExact(request.EndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                        ApplicationId = request.ApplicationId,
                        ReportPeriod = request.ReportPeriod,
                        LoggedInUserCompanyId = SessionManager.CompanyId ?? 0,
                        SubSiteId = request.SubSiteId,
                        ExportedBy = SessionManager.UserId ?? 0,
                        UserId = SessionManager.UserId ?? 0
                    };
                    if (IsLiAdmin)
                    {
                        if (request.CompanyId != 0)
                        {
                            sourceUsageReportRequest.CompanyIds = new List<int> { request.CompanyId };
                        }
                    }
                    else if (IsPublisherAdminLogin)
                    {
                        sourceUsageReportRequest.IsCompanyAdmin = true;
                        sourceUsageReportRequest.IsPublisher = true;
                        if (request.CompanyId != 0)
                        {
                            sourceUsageReportRequest.CompanyIds = new List<int> { request.CompanyId };
                        }
                    }
                    else
                    {
                        sourceUsageReportRequest.IsCompanyAdmin = true;
                        sourceUsageReportRequest.CompanyIds = new List<int> { SessionManager.CompanyId ?? 0 };
                    }
                    sourceUsageReportRequest.SourceTypes.AddRange(request.SourceTypes);
                    SetValidDateForReport(sourceUsageReportRequest, false);
                    SourceUsageReportServiceProxy.SendSourceUsageReport(sourceUsageReportRequest);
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
        /// Gets a value indicating whether this instance is publisher admin login.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is publisher admin login; otherwise, <c>false</c>.
        /// </value>
        private static bool IsPublisherAdminLogin
        {
            get { return SessionManager.UserRoles.Contains(UserRole.CompanyAdministrator) && SessionManager.IsPublisherLogOn.HasValue && SessionManager.IsPublisherLogOn.Value; }
        }

        /// <summary>
        /// Sets the sanitize request.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        private static void SetSanitizeRequest(SourceUsageReportRequest sourceUsageReportRequest)
        {
            if (string.Equals(sourceUsageReportRequest.ReportPeriod, ReportPeriod.Week, StringComparison.OrdinalIgnoreCase))
            {
                sourceUsageReportRequest.ReportPeriod = ReportPeriod.Year;
            }
            sourceUsageReportRequest.Sites = null;
            sourceUsageReportRequest.DepartmentName = null;
            sourceUsageReportRequest.ApplicationId = 0;
            sourceUsageReportRequest.FunctionName = null;
        }

        /// <summary>
        /// Sets the valid date for report.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <param name="isCallForChartReport">Set true if call is for chart report otherwise false.</param>
        private static void SetValidDateForReport(SourceUsageReportRequest sourceUsageReportRequest, bool isCallForChartReport)
        {
            var maxTimePeriodLimit = isCallForChartReport ? Core.Configuration.ConfigurationParameter.MaxYearForReporting : Core.Configuration.ConfigurationParameter.MaxDaysForReportExport;
            var timeDifference = isCallForChartReport ? sourceUsageReportRequest.EndDate.Year - sourceUsageReportRequest.StartDate.Year : (sourceUsageReportRequest.EndDate - sourceUsageReportRequest.StartDate).TotalDays;
            if (timeDifference > maxTimePeriodLimit && !SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator))
            {
                sourceUsageReportRequest.EndDate = isCallForChartReport ? sourceUsageReportRequest.StartDate.AddYears(maxTimePeriodLimit) : sourceUsageReportRequest.StartDate.AddDays(maxTimePeriodLimit);
                if (sourceUsageReportRequest.EndDate > DateTime.Now)
                {
                    sourceUsageReportRequest.EndDate = DateTime.Now;
                }
            }
        }

        /// <summary>
        /// Gets the source usage report view model.
        /// </summary>
        /// <returns>Returns source usage report view model values</returns>
        private SourceUsageReportViewModel GetSourceUsageReportViewModel()
        {
            SourceUsageReportCriteria sourceUsageReportData;
            var sourceUsageReportViewModel = new SourceUsageReportViewModel();
            if (IsLiAdmin)
            {
                sourceUsageReportData = DefaultCriteriaProviderServiceProxy.GetSourceUsageReportData(null);
                sourceUsageReportViewModel = Mapper.Map<SourceUsageReportCriteria, SourceUsageReportViewModel>(sourceUsageReportData);
                sourceUsageReportViewModel.SourceTypesDisplay.AddRange(CommonFunction.GetSourceTypes(sourceUsageReportData.SourceTypes));
            }
            else if (IsCompanyAdmin)
            {
                var companyId = SessionManager.CompanyId ?? 0;
                sourceUsageReportData = DefaultCriteriaProviderServiceProxy.GetSourceUsageReportData(companyId);
                sourceUsageReportViewModel = Mapper.Map<SourceUsageReportCriteria, SourceUsageReportViewModel>(sourceUsageReportData);
                sourceUsageReportViewModel.SourceTypesDisplay.AddRange(CommonFunction.GetSourceTypes(sourceUsageReportData.SourceTypes));
                if (SessionManager.IsPublisherLogOn.HasValue && SessionManager.IsPublisherLogOn.Value)
                {
                    sourceUsageReportViewModel.IsPublisher = true;
                    sourceUsageReportViewModel.Publisher = sourceUsageReportData.Publisher;
                }
                sourceUsageReportViewModel.CompanyId = companyId;
                sourceUsageReportViewModel.CompanyName = SessionManager.CompanyName;
            }
            if (sourceUsageReportViewModel.Applications != null && sourceUsageReportViewModel.Applications.Count > 0)
            {
                var index = sourceUsageReportViewModel.Applications.ToList().FindIndex(x => string.Equals(x.ApplicationName, LI.Core.Common.Constants.Application.AllApplications, StringComparison.Ordinal));
                if (index >= 0)
                {
                    sourceUsageReportViewModel.Applications.ElementAt(index).ApplicationName = TextResources.AdminReportAllApplication;
                }
            }
            var subSitesValues = sourceUsageReportViewModel.SubSites.ToList();
            subSitesValues.Insert(0, new SubSiteInformation { Name = TextResources.AdminSourceUsageSelectAllSites });
            sourceUsageReportViewModel.SubSites.Clear();
            sourceUsageReportViewModel.SubSites.AddRange(subSitesValues);
            sourceUsageReportViewModel.TotalTimeLimit.AddRange(sourceUsageReportViewModel.IsPublisher ? ReportsHelper.GetReportPeriodsForPublisher() : ReportsHelper.GetReportPeriods());
            sourceUsageReportViewModel.StartDate = DateTime.Now.AddDays(-365).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            sourceUsageReportViewModel.EndDate = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            return sourceUsageReportViewModel;
        }

        #endregion

    }
}