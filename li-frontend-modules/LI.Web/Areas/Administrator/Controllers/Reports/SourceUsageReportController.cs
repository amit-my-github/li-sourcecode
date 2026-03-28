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
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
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
using SourceUsageReportViewModel = LI.Web.Areas.Administrator.ViewModel.Reports.SourceUsageReportViewModel;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Source usage report controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.SalesAdministrator, UserRole.CompanyAdministrator }, RestrictSalesAdmin = true)]
    public class SourceUsageReportController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The default criteria provider service proxy
        /// </summary>
        private IDefaultCriteriaProviderServiceProxy _defaultCriteriaProviderServiceProxy;

        /// <summary>
        /// The _publisher and publication list provider service proxy
        /// </summary>
        private IPublisherAndPublicationListProviderServiceProxy _publisherAndPublicationListProviderServiceProxy;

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
        public IDefaultCriteriaProviderServiceProxy DefaultCriteriaProviderService
        {
            get => _defaultCriteriaProviderServiceProxy ?? (_defaultCriteriaProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _defaultCriteriaProviderServiceProxy = value;
        }

        /// <summary>
        /// Gets or sets the publisher and publication list provider service proxy.
        /// </summary>
        /// <value>
        /// The publisher and publication list provider service proxy.
        /// </value>
        public IPublisherAndPublicationListProviderServiceProxy PublisherAndPublicationListProviderServiceProxy
        {
            get => _publisherAndPublicationListProviderServiceProxy ?? (_publisherAndPublicationListProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherAndPublicationListProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _publisherAndPublicationListProviderServiceProxy = value;
        }

        /// <summary>
        /// Gets or sets the source usage report service proxy.
        /// </summary>
        /// <value>
        /// The source usage report service proxy.
        /// </value>
        public ISourceUsageReportServiceProxy SourceUsageReportServiceProxy
        {
            get => _sourceUsageReportServiceProxy ?? (_sourceUsageReportServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISourceUsageReportServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _sourceUsageReportServiceProxy = value;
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

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <param name="fromSalesReportPage">From sales report page.</param>
        /// <returns>
        /// Return source usage report main page
        /// </returns>
        public ActionResult Index(bool? fromSalesReportPage)
        {
            if (Request.Url != null)
            {
                var currentRequestUrl = Request.Url.ToString();
                if (!string.IsNullOrWhiteSpace(currentRequestUrl) && ((currentRequestUrl.IndexOf("/salesreport", StringComparison.OrdinalIgnoreCase) != -1 && !SessionManager.UserRoles.Contains(UserRole.SalesAdministrator)) || (currentRequestUrl.IndexOf("/liadminreport", StringComparison.OrdinalIgnoreCase) != -1 && !IsLIAdmin) || (currentRequestUrl.IndexOf("/adminreport", StringComparison.OrdinalIgnoreCase) != -1 && !IsCompanyAdmin)))
                {
                    return Redirect(string.Format(CultureInfo.InvariantCulture, "~/{0}?{1}=F", "usermenu/logoff/", GeneralQueryStringKey.HomeLogOff));
                }
            }
            return View(GetDefaultSourceUsageReportModel(fromSalesReportPage));
        }

        /// <summary>
        /// Gets the publications.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>
        /// Returns Publishers.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetPublishers(ICollection<int> companyIds)
        {
            if (IsLIAdmin)
            {
                var publishers = PublisherAndPublicationListProviderServiceProxy.GetPublishersOfCompanies(companyIds.HasItem() ? companyIds : new List<int>());
                return publishers.HasItem() ? Json(publishers, ContentType.ApplicationJson, Encoding.UTF8) : Json(false, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the publications.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="isFromSalesReportPage">The is from sales report page.</param>
        /// <returns>
        /// Returns publications.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetPublications(ICollection<int> companyIds, ICollection<string> publishers, bool? isFromSalesReportPage)
        {
            if (publishers.HasItem())
            {
                var publicationRequest = new LI.Model.BusinessModel.Reports.PublicationRequest();
                if ((SessionManager.UserRoles.Contains(UserRole.SalesAdministrator) && isFromSalesReportPage.HasValue && isFromSalesReportPage.Value) || IsLIAdmin)
                {
                    publicationRequest.CompanyIds.AddRange(companyIds.HasItem() ? companyIds : new List<int>());
                }
                else
                {
                    publicationRequest.CompanyIds.Clear();
                    publicationRequest.CompanyIds.AddRange(new List<int> { SessionManager.CompanyId ?? 0 });
                }
                if (SessionManager.UserRoles.Contains(UserRole.SalesAdministrator) && isFromSalesReportPage.HasValue && isFromSalesReportPage.Value)
                {
                    publicationRequest.Publishers.AddRange(PublisherName.GetKluwerPublisherNames());
                }
                else
                {
                    publicationRequest.Publishers.AddRange(publishers);
                }
                var publicationTitles = PublisherAndPublicationListProviderServiceProxy.GetPublicationTitlesOfPublishers(publicationRequest);
                if (publicationTitles.HasItem())
                {
                    var publicationTitleCollection = publicationTitles.Select(x => new AutoCompleteSuggestion { Value = x.Key, Data = x.Value });
                    return Json(publicationTitleCollection, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return Json(false, ContentType.ApplicationJson, Encoding.UTF8);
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
        public JsonResult GetReportData(SourceUsageReportRequest request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                if (!DataValidator.IsValid(request.IsFromSalesReportPage.ToString(), request.SalesReportPageHashCode))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
                }
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (string.IsNullOrWhiteSpace(message))
                {
                    SetFilters(request);
                    SetEmailDomains(request);
                    var sourceUsageReportRequest = Mapper.Map<SourceUsageReportRequest, LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>(request);
                    sourceUsageReportRequest.UserId = SessionManager.UserId ?? 0;
                    var responseData = SourceUsageReportServiceProxy.GetChartData(sourceUsageReportRequest);
                    if (responseData != null)
                    {
                        response.Success = true;
                        response.Data = Mapper.Map<LI.Model.BusinessModel.Reports.SourceUsageReportData, SourceUsageReportResponse>(responseData);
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
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator })]
        public JsonResult SendReportData(SourceUsageReportRequest request)
        {
            var response = new JsonResponse();
            try
            {
                if (request != null)
                {
                    if (!DataValidator.IsValid(request.IsFromSalesReportPage.ToString(), request.SalesReportPageHashCode))
                    {
                        response.Message = TextResources.InvalidRequestMessage;
                        return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
                    }
                    var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                    if (string.IsNullOrWhiteSpace(message))
                    {
                        if (!IsLIAdmin)
                        {
                            if (SessionManager.UserRoles.Contains(UserRole.SalesAdministrator) && request.IsFromSalesReportPage.HasValue && request.IsFromSalesReportPage.Value)
                            {
                                request.Publishers.Clear();
                                request.Publishers.AddRange(PublisherName.GetKluwerPublisherNames());
                            }
                            else
                            {
                                request.CompanyIds.Clear();
                                request.CustomerSegmentIds.Clear();
                                request.CustomerSegmentUnitIds.Clear();
                                request.CompanyIds.AddRange(new List<int> { SessionManager.CompanyId ?? 0 });
                            }
                        }
                        if (request.EmailDomains.HasItem() && IsLIAdmin && !(request.IsFromSalesReportPage.HasValue && request.IsFromSalesReportPage.Value))
                        {
                            var emailDomains = request.EmailDomains.Select(item => !item.Contains("@") ? string.Format(CultureInfo.InvariantCulture, "{0}{1}", "@", item) : item).ToList();
                            request.EmailDomains.Clear();
                            request.EmailDomains.AddRange(emailDomains);
                        }
                        else
                        {
                            request.EmailDomains.Clear();
                        }
                        var sourceUsageReportRequest = Mapper.Map<SourceUsageReportRequest, LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>(request);
                        sourceUsageReportRequest.UserId = SessionManager.UserId ?? 0;
                        SourceUsageReportServiceProxy.SendChartData(sourceUsageReportRequest);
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
        /// Gets the total usages per segment report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetTotalUsagesPerSegmentReport(SourceUsageReportRequest request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (string.IsNullOrWhiteSpace(message) && SessionManager.UserRoles.Contains(UserRole.SalesAdministrator) && request.IsFromSalesReportPage.HasValue && request.IsFromSalesReportPage.Value)
                {
                    if (string.Equals(request.Publisher, PublisherName.GetKluwerPublisherNames().ElementAt(1), StringComparison.OrdinalIgnoreCase))
                    {
                        request.Publishers.Clear();
                        request.Publishers.AddRange(PublisherName.GetKluwerPublisherNames());
                    }
                    else
                    {
                        var publishers = PublisherAndPublicationListProviderServiceProxy.GetPublishersOfCompanies(request.CompanyIds);
                        foreach (var item in PublisherName.GetKluwerPublisherNames())
                        {
                            publishers.Remove(item);
                        }
                        request.Publishers.Clear();
                        request.Publishers.AddRange(publishers);
                    }
                    var sourceUsageReportRequest = Mapper.Map<SourceUsageReportRequest, LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>(request);
                    sourceUsageReportRequest.UserId = SessionManager.UserId ?? 0;
                    var responseData = SourceUsageReportServiceProxy.GetTotalUsagesPerSegmentReport(sourceUsageReportRequest);
                    if (responseData.Count > 0)
                    {
                        response.Success = true;
                        response.Data = responseData;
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
        /// Saves the report export schedule.
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SaveReportExportSchedule(ReportExportScheduleData<SourceUsageReportRequest> request, string reportCodeHash)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                if (!DataValidator.IsValid(request.ReportCode, reportCodeHash) || !DataValidator.IsValid(request.ReportExportScheduleFiltersData.IsFromSalesReportPage.ToString(), request.ReportExportScheduleFiltersData.SalesReportPageHashCode))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
                }
                if (!CommonFunction.IsValidEmailAddress(request.Email))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.SearchResultsEmailSearchResultsEmailIsValidation), ContentType.ApplicationJson, Encoding.UTF8);
                }
                SetFilters(request.ReportExportScheduleFiltersData);
                SetEmailDomains(request.ReportExportScheduleFiltersData);
                request.ScheduleType = string.Equals(request.ScheduleType, ReportScheduleType.Monthly, StringComparison.OrdinalIgnoreCase) ? request.ScheduleType : ReportScheduleType.Weekly;
                var scheduledRequest = Mapper.Map<ReportExportScheduleData<SourceUsageReportRequest>, LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>>(request);
                scheduledRequest.UserId = SessionManager.UserId ?? 0;
                scheduledRequest.ScheduledFor = ReportsHelper.GetScheduledFor(request.ReportExportScheduleFiltersData.IsFromSalesReportPage.Value);
                response.Success = true;
                response.Data = SourceUsageReportServiceProxy.SaveExportSchedule(scheduledRequest);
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
        /// Returns Json result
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
                var data = SourceUsageReportServiceProxy.GetExportSchedules(SessionManager.UserId ?? 0, reportCode, ReportsHelper.GetScheduledFor(isFromSalesReportPage));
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
        /// Gets the default source usage report model.
        /// </summary>
        /// <param name="fromSalesReportPage">From sales report page.</param>
        /// <returns>
        /// Returns Source usage report view model
        /// </returns>
        private SourceUsageReportViewModel GetDefaultSourceUsageReportModel(bool? fromSalesReportPage)
        {
            var sourceUsageReportViewModel = new SourceUsageReportViewModel();
            var sourceUsageReportData = DefaultCriteriaProviderService.GetSourceUsageReportGeneralFilters(IsCompanyAdmin ? SessionManager.CompanyId : null, fromSalesReportPage);
            if (sourceUsageReportData != null)
            {
                sourceUsageReportViewModel = Mapper.Map<LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportData, SourceUsageReportViewModel>(sourceUsageReportData);
                if (IsCompanyAdmin)
                {
                    sourceUsageReportViewModel.CompanyId = SessionManager.CompanyId ?? 0;
                    sourceUsageReportViewModel.CompanyName = SessionManager.CompanyName;
                }
                if (IsLIAdmin || (SessionManager.UserRoles.Contains(UserRole.SalesAdministrator) && fromSalesReportPage.HasValue && fromSalesReportPage.Value))
                {
                    sourceUsageReportViewModel.CustomerSegments.Clear();
                    sourceUsageReportViewModel.CustomerSegments.AddRange(CommonFunction.GetCustomerSegments(sourceUsageReportData.CustomerSegmentItems));
                    sourceUsageReportViewModel.CustomerSegmentUnits.Clear();
                    sourceUsageReportViewModel.CustomerSegmentUnits.AddRange(CommonFunction.GetCustomerSegmentUnits(sourceUsageReportData.CustomerSegmentUnitItems));
                    sourceUsageReportViewModel.Companies.Clear();
                    sourceUsageReportViewModel.Companies.AddRange(GetCompanies(sourceUsageReportData.Companies));
                }
                sourceUsageReportViewModel.SourceTypesDisplay.Clear();
                sourceUsageReportViewModel.SourceTypesDisplay.AddRange(CommonFunction.GetSourceTypes(sourceUsageReportData.SourceTypes));
                sourceUsageReportViewModel.ReportPeriods.AddRange(ReportsHelper.GetReportPeriods());
                if (sourceUsageReportViewModel.Applications.Count > 0)
                {
                    var index = sourceUsageReportViewModel.Applications.ToList().FindIndex(x => string.Equals(x.ApplicationName, Application.AllApplications, StringComparison.Ordinal));
                    if (index >= 0)
                    {
                        sourceUsageReportViewModel.Applications.ElementAt(index).ApplicationName = TextResources.AdminReportAllApplication;
                    }
                }
                if (sourceUsageReportViewModel.SubSites.Count > 0)
                {
                    sourceUsageReportViewModel.SubSites.Insert(0, new SubSiteInformationViewModel { Name = TextResources.SelectAllSites });
                }
            }
            if (SessionManager.UserRoles.Contains(UserRole.SalesAdministrator) && fromSalesReportPage.HasValue && fromSalesReportPage.Value)
            {
                sourceUsageReportViewModel.AccountManagers.Clear();
                sourceUsageReportViewModel.AccountManagers.AddRange(CommonFunction.GetAccountManagers(DefaultCriteriaProviderService.GetAccountManagers()));
            }
            var currentDate = DateTime.Now;
            sourceUsageReportViewModel.StartDate = new DateTime(currentDate.Year, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            sourceUsageReportViewModel.EndDate = currentDate.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            sourceUsageReportViewModel.IsFromSalesReportPage = fromSalesReportPage;
            sourceUsageReportViewModel.OtherFilters.AddRange(ReportsHelper.GetPublicSources);
            return sourceUsageReportViewModel;
        }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <param name="companyData">The company data.</param>
        /// <returns>
        /// Returns companies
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
        /// Gets indicating whether this instance is company admin with enable new company admin reports.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is company admin with enable new company admin reports; otherwise, <c>false</c>.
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
        /// Sets the email domain.
        /// </summary>
        /// <param name="request">The request.</param>
        private static void SetEmailDomains(SourceUsageReportRequest request)
        {
            if (request.EmailDomains.HasItem() && IsLIAdmin && !(request.IsFromSalesReportPage.HasValue && request.IsFromSalesReportPage.Value))
            {
                var emailDomains = request.EmailDomains.Select(item => !item.Contains("@") ? string.Format(CultureInfo.InvariantCulture, "{0}{1}", "@", item) : item).ToList();
                request.EmailDomains.Clear();
                request.EmailDomains.AddRange(emailDomains);
            }
            else
            {
                request.EmailDomains.Clear();
            }
        }

        /// <summary>
        /// Sets the filters.
        /// </summary>
        /// <param name="request">The request.</param>
        private static void SetFilters(SourceUsageReportRequest request)
        {
            if (!IsLIAdmin)
            {
                if (SessionManager.UserRoles.Contains(UserRole.SalesAdministrator) && request.IsFromSalesReportPage.HasValue && request.IsFromSalesReportPage.Value)
                {
                    request.Publishers.Clear();
                    request.Publishers.AddRange(PublisherName.GetKluwerPublisherNames());
                }
                else
                {
                    request.CompanyIds.Clear();
                    request.CustomerSegmentIds.Clear();
                    request.CustomerSegmentUnitIds.Clear();
                    request.CompanyIds.AddRange(new List<int> { SessionManager.CompanyId ?? 0 });
                }
            }
        }

        #endregion
    }
}