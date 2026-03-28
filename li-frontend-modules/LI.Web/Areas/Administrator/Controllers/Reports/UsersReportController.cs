using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Model.BusinessModel.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Reports;
using LI.Web.Areas.Administrator.Models.Report;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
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
    /// Users controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class UsersReportController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The default criteria provider service proxy
        /// </summary>
        private IDefaultCriteriaProviderServiceProxy _defaultCriteriaProviderServiceProxy;

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        /// <summary>
        /// The users report service proxy
        /// </summary>
        private IUsersReportServiceProxy _usersReportServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the users report service proxy.
        /// </summary>
        /// <value>
        /// The users report service proxy.
        /// </value>
        public IUsersReportServiceProxy UsersReportServiceProxy
        {
            get => _usersReportServiceProxy ?? (_usersReportServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUsersReportServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _usersReportServiceProxy = value;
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

        /// <summary>
        /// Gets or sets the default criteria provider service proxy.
        /// </summary>
        /// <value>
        /// The default criteria provider service proxy.
        /// </value>
        public IDefaultCriteriaProviderServiceProxy DefaultCriteriaProviderServiceProxy
        {
            get => _defaultCriteriaProviderServiceProxy ?? (_defaultCriteriaProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _defaultCriteriaProviderServiceProxy = value;
        }

        #endregion

        #region Actions

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <returns>
        /// Return users report main page
        /// </returns>
        public ActionResult Index()
        {
            var usersReportViewModel = new UsersReportViewModel();
            var usersReportData = DefaultCriteriaProviderServiceProxy.GetUsersReportGeneralFilters();
            if (usersReportData != null)
            {
                usersReportViewModel = Mapper.Map<LI.Model.BusinessModel.Reports.Users.UsersReportData, UsersReportViewModel>(usersReportData);
                usersReportViewModel.CustomerSegments.Clear();
                usersReportViewModel.CustomerSegments.AddRange(CommonFunction.GetCustomerSegments(usersReportData.CustomerSegmentItems));
                usersReportViewModel.CustomerSegmentUnits.Clear();
                usersReportViewModel.CustomerSegmentUnits.AddRange(CommonFunction.GetCustomerSegmentUnits(usersReportData.CustomerSegmentUnitItems));
                usersReportViewModel.Companies.Clear();
                usersReportViewModel.Companies.AddRange(GetCompanies(usersReportData.Companies));
                if (usersReportViewModel.SubSites.Count > 0)
                {
                    usersReportViewModel.SubSites.Insert(0, new SubSiteInformationViewModel { Name = TextResources.SelectAllSites });
                }
                usersReportViewModel.ReportPeriods.AddRange(ReportsHelper.GetReportPeriods());
            }
            var currentDate = DateTime.Now;
            usersReportViewModel.StartDate = new DateTime(currentDate.Year, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            usersReportViewModel.EndDate = currentDate.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            return View(usersReportViewModel);
        }

        /// <summary>
        /// Gets the report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetReportData(UsersReportRequest request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (string.IsNullOrWhiteSpace(message))
                {
                    if (request.SubSiteId == 0)
                    {
                        request.ReportOption = SearchReportGroup.CurrentPeriod;
                    }
                    var userReportRequest = Mapper.Map<UsersReportRequest, LI.Model.BusinessModel.Reports.Users.UsersReportRequest>(request);
                    userReportRequest.UserId = SessionManager.UserId ?? 0;
                    var responseData = UsersReportServiceProxy.GetChartData(userReportRequest);
                    if (responseData != null)
                    {
                        response.Success = true;
                        response.Data = Mapper.Map<LI.Model.BusinessModel.Reports.Users.UsersReportResponse, UsersReportResponse>(responseData);
                    }
                }
                else
                {
                    response.Message = message;
                }
            }
            else
            {
                response.Message = TextResources.AdminReportNotFoundMessage;
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Sends the report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult SendReportData(UsersReportRequest request)
        {
            var response = new JsonResponse();
            try
            {
                if (request != null)
                {
                    var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                    if (string.IsNullOrWhiteSpace(message))
                    {
                        if (request.SubSiteId == 0)
                        {
                            request.ReportOption = SearchReportGroup.CurrentPeriod;
                        }
                        var userReportRequest = Mapper.Map<UsersReportRequest, LI.Model.BusinessModel.Reports.Users.UsersReportRequest>(request);
                        userReportRequest.UserId = SessionManager.UserId ?? 0;
                        UsersReportServiceProxy.SendChartData(userReportRequest);
                        response.Success = true;
                    }
                    else
                    {
                        response.Message = message;
                    }
                }
                else
                {
                    response.Message = TextResources.AdminReportNotFoundMessage;
                }
            }
            catch (HttpException ex)
            {
                response.Message = GetErrorMessage(ex);
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Sends the user activity metrics.
        /// </summary>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult SendUserActivityMetrics()
        {
            UsersReportServiceProxy.SendUserActivityMetrics(SessionManager.UserId ?? 0);
            return Json(true, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Saves the user activity metrics export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="reportCodeHash">The report code hash.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SaveUserActivityMetricsExportSchedule(ReportExportScheduleData<UserActivityReportRequest> request, string reportCodeHash)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                if (!DataValidator.IsValid(request.ReportCode, reportCodeHash))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
                }
                if (!CommonFunction.IsValidEmailAddress(request.Email))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.SearchResultsEmailSearchResultsEmailIsValidation), ContentType.ApplicationJson, Encoding.UTF8);
                }
                request.ReportExportScheduleFiltersData.ReportRequestedBy = SessionManager.UserId ?? 0;
                request.ScheduleType = string.Equals(request.ScheduleType, ReportScheduleType.Monthly, StringComparison.OrdinalIgnoreCase) ? request.ScheduleType : ReportScheduleType.Weekly;
                var scheduledRequest = Mapper.Map<ReportExportScheduleData<UserActivityReportRequest>, LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.Users.UserActivityReportRequest>>(request);
                scheduledRequest.UserId = SessionManager.UserId ?? 0;
                scheduledRequest.ScheduledFor = UserRole.LegalIntelligenceAdministrator;
                response.Success = true;
                response.Data = UsersReportServiceProxy.SaveUserActivityMetricsExportSchedule(scheduledRequest);
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Getes the user activity metrics export schedule.
        /// </summary>
        /// <param name="reportCode">The report code.</param>
        /// <param name="reportCodeHash">The report code hash.</param>
        /// <returns></returns>
        public JsonResult GetUserActivityMetricsExportSchedule(string reportCode, string reportCodeHash)
        {
            var response = new JsonResponse();
            if (!string.IsNullOrWhiteSpace(reportCode))
            {
                if (!DataValidator.IsValid(reportCode, reportCodeHash))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
                }
                var userRole = UserRole.LegalIntelligenceAdministrator;
                var data = UsersReportServiceProxy.GetUserActivityMetricsExportSchedule(SessionManager.UserId ?? 0, reportCode, userRole);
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
        /// Gets the companies.
        /// </summary>
        /// <param name="companyData">The company data.</param>
        /// <returns>
        /// Returns list of companies.
        /// </returns>
        private static ICollection<SelectListItem> GetCompanies(ICollection<CompanyData> companyData)
        {
            var companies = new List<SelectListItem>();
            if (companyData.HasItem())
            {
                companies.AddRange(companyData.Select(item => new SelectListItem
                {
                    Text = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", item.CompanyName, item.CompanyType),
                    Value = item.CompanyId.ToString(CultureInfo.InvariantCulture)
                }));
            }
            return companies;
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
