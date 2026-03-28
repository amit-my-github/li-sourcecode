using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Common.Constants.Report;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Reports;
using LI.Web.Areas.Administrator.Models.Report;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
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
using System.Text.RegularExpressions;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Bookshop report controller.
    /// </summary>
    /// <seealso cref="BaseController" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.AcademicEBookshopAdministrator })]
    public class BookshopReportController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The bookshop report service proxy
        /// </summary>
        private IBookshopReportServiceProxy _bookshopReportServiceProxy;

        /// <summary>
        /// The default criteria provider service proxy
        /// </summary>
        private IDefaultCriteriaProviderServiceProxy _defaultCriteriaProviderServiceProxy;

        /// <summary>
        /// The _publisher and publication list provider service proxy
        /// </summary>
        private IPublisherAndPublicationListProviderServiceProxy _publisherAndPublicationListProviderServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the bookshop report service proxy.
        /// </summary>
        /// <value>
        /// The bookshop report service proxy.
        /// </value>
        public IBookshopReportServiceProxy BookshopReportServiceProxy
        {
            get => _bookshopReportServiceProxy ?? (_bookshopReportServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBookshopReportServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _bookshopReportServiceProxy = value;
        }

        /// <summary>
        /// Gets or sets the default criteria provider service.
        /// </summary>
        /// <value>
        /// The default criteria provider service.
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

        #endregion

        #region Actions

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <returns>
        /// Return bookshop report main page
        /// </returns>
        public ActionResult Index()
        {
            return View(GetDefaultBookshopReportModel());
        }

        /// <summary>
        /// Gets the bookshop transaction report data.
        /// </summary>
        /// <param name="academicBookshopReportRequest">The academic bookshop report request.</param>
        /// <returns>
        /// Returns data for shop transaction report
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetBookshopTransactionReportData(BookshopTransactionReportRequest academicBookshopReportRequest)
        {
            var response = new JsonResponse();
            if (academicBookshopReportRequest != null)
            {
                var message = GetValidationMessage(academicBookshopReportRequest);
                if (string.IsNullOrWhiteSpace(message))
                {
                    var bookshopReportRequest = Mapper.Map<BookshopTransactionReportRequest, LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionReportRequest>(academicBookshopReportRequest);
                    var bookshopReportData = BookshopReportServiceProxy.GetReportData(bookshopReportRequest);

                    if (bookshopReportData != null)
                    {
                        var responseData = Mapper.Map<LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopReportData, BookshopTransactionReportResponse>(bookshopReportData);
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
            var publishers = PublisherAndPublicationListProviderServiceProxy.GetPublishersOfCompanies(companyIds.HasItem() ? companyIds : new List<int>());
            return publishers.HasItem() ? Json(publishers, ContentType.ApplicationJson, Encoding.UTF8) : Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the publications.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="publishers">The publishers.</param>
        /// <returns>
        /// Returns publications.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetPublications(ICollection<int> companyIds, ICollection<string> publishers)
        {
            if (publishers.HasItem())
            {
                var publicationRequest = new LI.Model.BusinessModel.Reports.PublicationRequest();
                publicationRequest.CompanyIds.AddRange(companyIds.HasItem() ? companyIds : new List<int>());
                publicationRequest.Publishers.AddRange(publishers);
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
        /// Gets the shop purchases report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetShopPurchasesReportData(BookshopReportDataRequest request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var message = GetDateValidationMessage(request.StartDate, request.EndDate);
                if (string.IsNullOrWhiteSpace(message))
                {
                    var bookshopReportDataRequest = Mapper.Map<BookshopReportDataRequest, LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopReportDataRequest>(request);
                    var responseData = BookshopReportServiceProxy.GetShopPurchasesChart(bookshopReportDataRequest);
                    if (responseData != null)
                    {
                        response.Success = true;
                        response.Data = Mapper.Map<LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopReportResponse, BookshopReportResponse>(responseData);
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
        /// Gets the shop earning report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetShopEarningReportData(BookshopReportDataRequest request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var message = GetDateValidationMessage(request.StartDate, request.EndDate);
                if (string.IsNullOrWhiteSpace(message))
                {
                    var bookshopReportDataRequest = Mapper.Map<BookshopReportDataRequest, LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopReportDataRequest>(request);
                    var responseData = BookshopReportServiceProxy.GetShopEarningChart(bookshopReportDataRequest);
                    if (responseData != null)
                    {
                        response.Success = true;
                        response.Data = Mapper.Map<LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopReportResponse, BookshopReportResponse>(responseData);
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
        public JsonResult SendReportData(BookshopTransactionReportRequest request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var message = GetValidationMessage(request);
                if (string.IsNullOrWhiteSpace(message))
                {
                    var bookshopReportRequest = Mapper.Map<BookshopTransactionReportRequest, LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionReportRequest>(request);
                    bookshopReportRequest.ExportedBy = SessionManager.UserId ?? 0;
                    BookshopReportServiceProxy.SendChartData(bookshopReportRequest);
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
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Sends the bookshop report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="reportCodeHash">The report code hash.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult SendBookshopReportData(BookshopReportDataRequest request, string reportCodeHash)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var message = GetDateValidationMessage(request.StartDate, request.EndDate);
                if (string.IsNullOrWhiteSpace(message))
                {
                    if (!DataValidator.IsValid(request.ReportType, reportCodeHash))
                    {
                        response.Message = TextResources.InvalidRequestMessage;
                        return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
                    }
                    var bookshopReportDataRequest = Mapper.Map<BookshopReportDataRequest, LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopReportDataRequest>(request);
                    bookshopReportDataRequest.ExportedBy = SessionManager.UserId ?? 0;
                    bookshopReportDataRequest.ReportType = request.ReportType;
                    BookshopReportServiceProxy.SendBookshopReportData(bookshopReportDataRequest);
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
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the teacher questionnaire report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetTeacherQuestionnaireReportData(BookshopTeacherQuestionnaireReportRequest request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var message = GetDateValidationMessage(request.StartDate, request.EndDate);
                if (string.IsNullOrWhiteSpace(message))
                {
                    var bookshopReportRequest = Mapper.Map<BookshopTeacherQuestionnaireReportRequest, LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopTeacherQuestionnaireReportRequest>(request);
                    var bookshopReportData = BookshopReportServiceProxy.GetTeacherQuestionnaireReportData(bookshopReportRequest);
                    if (bookshopReportData != null)
                    {
                        response.Success = true;
                        response.Data = bookshopReportData;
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
        /// Sends the teacher questionnaire report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult SendTeacherQuestionnaireReportData(BookshopTeacherQuestionnaireReportRequest request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var message = GetDateValidationMessage(request.StartDate, request.EndDate);
                if (string.IsNullOrWhiteSpace(message))
                {
                    var bookshopReportRequest = Mapper.Map<BookshopTeacherQuestionnaireReportRequest, LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopTeacherQuestionnaireReportRequest>(request);
                    bookshopReportRequest.ExportedBy = SessionManager.UserId ?? 0;
                    BookshopReportServiceProxy.SendTeacherQuestionnaireReportData(bookshopReportRequest);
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
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Saves the transaction report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="reportCodeHash">The report code hash.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SaveTransactionReportExportSchedule(ReportExportScheduleData<BookshopTransactionReportRequest> request, string reportCodeHash)
        {
            var response = new JsonResponse();
            if(request != null)
            {
                if (!DataValidator.IsValid(request.ReportCode, reportCodeHash))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
                }
                if (!CommonFunction.IsValidEmailAddress(request.Email))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.SearchResultsEmailSearchResultsEmailIsValidation), ContentType.ApplicationJson, Encoding.UTF8);
                }
                request.ScheduleType = string.Equals(request.ScheduleType, ReportScheduleType.Monthly, StringComparison.OrdinalIgnoreCase) ? request.ScheduleType : ReportScheduleType.Weekly;
                var scheduledRequest = Mapper.Map<ReportExportScheduleData<BookshopTransactionReportRequest>, LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionReportRequest>>(request);
                scheduledRequest.UserId = SessionManager.UserId ?? 0;
                scheduledRequest.ScheduledFor = GetScheduledFor();
                response.Success = true;
                response.Data = BookshopReportServiceProxy.SaveTransactionReportExportSchedule(scheduledRequest);
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the export schedules.
        /// </summary>
        /// <param name="reportCode">The report code.</param>
        /// <param name="reportCodeHash">The report code hash.</param>
        /// <returns>
        /// Returns export schedules details
        /// </returns>
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetShopTransactionReportExportSchedules(string reportCode, string reportCodeHash)
        {
            var response = new JsonResponse();
            if (!string.IsNullOrWhiteSpace(reportCode))
            {
                if (!DataValidator.IsValid(reportCode, reportCodeHash))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
                }
                var UserRole = GetScheduledFor();
                var data = BookshopReportServiceProxy.GetShopTransactionReportExportSchedules(SessionManager.UserId ?? 0, reportCode, UserRole);
                if (data.HasItem())
                {
                    response.Success = true;
                    response.Data = data;
                }
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Gets the export schedules.
        /// </summary>
        /// <param name="reportCode">The report code.</param>
        /// <param name="reportCodeHash">The report code hash.</param>
        /// <returns>
        /// Returns export schedules details
        /// </returns>
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetExportSchedules(string reportCode, string reportCodeHash)
        {
            var response = new JsonResponse();
            if (!string.IsNullOrWhiteSpace(reportCode))
            {
                if (!DataValidator.IsValid(reportCode, reportCodeHash))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
                }
                var UserRole = GetScheduledFor();
                var data = BookshopReportServiceProxy.GetExportSchedules(SessionManager.UserId ?? 0, reportCode, UserRole);
                if (data.HasItem())
                {
                    response.Success = true;
                    response.Data = data;
                }
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Saves the report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="reportCodeHash">The report code hash.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SaveReportExportSchedule(ReportExportScheduleData<BookshopReportDataRequest> request, string reportCodeHash)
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
                request.ScheduleType = string.Equals(request.ScheduleType, ReportScheduleType.Monthly, StringComparison.OrdinalIgnoreCase) ? request.ScheduleType : ReportScheduleType.Weekly;
                var scheduledRequest = Mapper.Map<ReportExportScheduleData<BookshopReportDataRequest>, LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopReportDataRequest>>(request);
                scheduledRequest.UserId = SessionManager.UserId ?? 0;
                scheduledRequest.ScheduledFor = GetScheduledFor();
                response.Success = true;
                response.Data = BookshopReportServiceProxy.SaveExportSchedule(scheduledRequest);
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Saves the teacher questionnaire report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="reportCodeHash">The report code hash.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SaveBookTeacherQuestionnaireReportExportSchedule(ReportExportScheduleData<BookshopTeacherQuestionnaireReportRequest> request, string reportCodeHash)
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
                request.ScheduleType = string.Equals(request.ScheduleType, ReportScheduleType.Monthly, StringComparison.OrdinalIgnoreCase) ? request.ScheduleType : ReportScheduleType.Weekly;
                var scheduledRequest = Mapper.Map<ReportExportScheduleData<BookshopTeacherQuestionnaireReportRequest>, LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopTeacherQuestionnaireReportRequest>>(request);
                scheduledRequest.UserId = SessionManager.UserId ?? 0;
                scheduledRequest.ScheduledFor = GetScheduledFor();
                response.Success = true;
                response.Data = BookshopReportServiceProxy.SaveBookTeacherQuestionnaireReportExportSchedule(scheduledRequest);
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the teacher questionnaire report export schedules.
        /// </summary>
        /// <param name="reportCode">The report code.</param>
        /// <param name="reportCodeHash">The report code hash.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetTeacherQuestionnaireReportExportSchedules(string reportCode, string reportCodeHash)
        {
            var response = new JsonResponse();
            if (!string.IsNullOrWhiteSpace(reportCode))
            {
                if (!DataValidator.IsValid(reportCode, reportCodeHash))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
                }
                var UserRole = GetScheduledFor();
                var data = BookshopReportServiceProxy.GetTeacherQuestionnaireReportExportSchedules(SessionManager.UserId ?? 0, reportCode, UserRole);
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
        /// Gets the default bookshop report model.
        /// </summary>
        /// <returns>
        /// Returns bookshop report data
        /// </returns>
        private BookshopReportViewModel GetDefaultBookshopReportModel()
        {
            var bookshopReportViewModel = new BookshopReportViewModel();
            var bookshopReportData = DefaultCriteriaProviderService.GetBookshopReportGeneralFilters();
            if (bookshopReportData != null)
            {
                bookshopReportViewModel = Mapper.Map<LI.Model.BusinessModel.Reports.AcademicBookshop.BookshopReportData, BookshopReportViewModel>(bookshopReportData);
                var companies = SetCompanyList(bookshopReportData.Companies);
                bookshopReportViewModel.Companies.AddRange(companies);
                bookshopReportViewModel.ReportPeriods.AddRange(ReportsHelper.GetReportPeriods());
            }
            bookshopReportViewModel.Statuses.AddRange(SetStatusList());
            var currentDate = DateTime.Now;
            bookshopReportViewModel.StartDate = new DateTime(currentDate.Year, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            bookshopReportViewModel.EndDate = currentDate.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            return bookshopReportViewModel;
        }

        /// <summary>
        /// Sets the company list.
        /// </summary>
        /// <param name="companyData">The company data.</param>
        /// <returns>
        /// Returns companies list
        /// </returns>
        private static ICollection<SelectListItem> SetCompanyList(ICollection<LI.Model.BusinessModel.Company.CompanyData> companyData)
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
        /// Gets the validation message.
        /// </summary>
        /// <param name="academicBookshopReportRequest">The academic bookshop report request.</param>
        /// <returns>
        /// Returns validation message string
        /// </returns>
        private static string GetValidationMessage(BookshopTransactionReportRequest academicBookshopReportRequest)
        {
            var message = !string.IsNullOrWhiteSpace(academicBookshopReportRequest.Isbn) && !Regex.IsMatch(academicBookshopReportRequest.Isbn, NumericRegex.IsbnNumber, RegexOptions.None, TimeSpan.FromSeconds(60)) ? TextResources.IsbnLengthValidationMessage : GetDateValidationMessage(academicBookshopReportRequest.StartDate, academicBookshopReportRequest.EndDate);
            return message;
        }

        /// <summary>
        /// Gets the date validation message.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>
        /// Returns validation message string
        /// </returns>
        private static string GetDateValidationMessage(DateTime startDate, DateTime endDate)
        {
            var validationMessage = string.Empty;
            if (startDate == DateTime.MinValue || endDate == DateTime.MinValue)
            {
                validationMessage = TextResources.ReportBlankDateMessage;
            }
            else if (startDate > DateTime.Today.Date || endDate > DateTime.Today.Date)
            {
                validationMessage = TextResources.ReportDateNotValidMessage;
            }
            else if (startDate > endDate)
            {
                validationMessage = TextResources.ReportDateDifferenceMessage;
            }
            else
            {
                const int maxTimePeriodLimit = Core.Configuration.ConfigurationParameter.MaxDaysForReportExport;
                var timeDifference = (endDate - startDate).TotalDays;
                if (timeDifference > maxTimePeriodLimit)
                {
                    validationMessage = TextResources.SearchReportMaximumDateMessage;
                }
            }
            return validationMessage;
        }

        /// <summary>
        /// Sets the status list.
        /// </summary>
        /// <returns>
        /// Returns transaction status list.
        /// </returns>
        private static ICollection<SelectListItem> SetStatusList()
        {
            var statusList = new List<SelectListItem>
            {
                new SelectListItem {Text = TextResources.SuccessPaymentConfirmationPending, Value = BookshopOrderStatus.SuccessWithPaymentConfirmationPending},
                new SelectListItem {Text = TextResources.SuccessPaymentConfirmed, Value = BookshopOrderStatus.SuccessWithPaymentConfirmed},
                new SelectListItem {Text = TextResources.Pending, Value = BookshopOrderStatus.Pending},
                new SelectListItem {Text = TextResources.Canceled, Value = BookshopOrderStatus.Cancel},
                new SelectListItem {Text = TextResources.OrderStatusAccessRevoked, Value = BookshopOrderStatus.AccessRevoked},
                new SelectListItem {Text = TextResources.Failed, Value = BookshopOrderStatus.Fail}
            };

            return statusList;
        }

        /// <summary>
        /// Gets the scheduled for.
        /// </summary>
        /// <returns></returns>
        private static string GetScheduledFor()
        {
            var scheduledFor = UserRole.AcademicEBookshopAdministrator;
            if (SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator, StringComparer.OrdinalIgnoreCase))
            {
                scheduledFor = UserRole.LegalIntelligenceAdministrator;
            }
            return scheduledFor;
        }

        #endregion
    }
}