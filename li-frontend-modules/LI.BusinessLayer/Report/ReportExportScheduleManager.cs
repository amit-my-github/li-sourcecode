using AutoMapper;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Messaging.Models;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Source;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Report;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using LI.Model.BusinessModel.Reports.Nps;
using LI.Model.BusinessModel.Reports.ProductOverview;
using LI.Model.BusinessModel.Reports.Search;
using LI.Model.BusinessModel.Reports.Users;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
using LI.Resources.Localization;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// Report export schedule manager class
    /// </summary>
    public class ReportExportScheduleManager : BusinessBase, IReportExportScheduleManager
    {
        #region Member variables

        /// <summary>
        /// The report unit of work
        /// </summary>
        private readonly IReportUnitOfWork _reportUnitOfWork;

        /// <summary>
        /// The scheduled report repository
        /// </summary>
        private readonly IScheduledReportRepository _scheduledReportRepository;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportExportScheduleManager"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="scheduledReportRepository">The scheduled report repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="reportUnitOfWork">The report unit of work.</param>
        /// <param name="logger">The logger.</param>
        public ReportExportScheduleManager(string subSiteCode, IScheduledReportRepository scheduledReportRepository, ISubSiteInformation subSiteInformation, IReportUnitOfWork reportUnitOfWork, ILogger logger)
        {
            _scheduledReportRepository = scheduledReportRepository;
            _subSiteInformation = subSiteInformation;
            _logger = logger;
            _reportUnitOfWork = reportUnitOfWork;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the export schedules.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns>
        /// Returns export schedule data
        /// </returns>
        public ICollection<ReportExportScheduleData<IScheduleCriteriaData>> GetExportSchedules<T>(int userId, string reportCode, string scheduledFor) where T : IScheduleCriteriaData
        {
            var scheduledReportDetails = new List<ReportExportScheduleData<IScheduleCriteriaData>>();
            if (userId > 0 && !string.IsNullOrWhiteSpace(reportCode))
            {
                var code = GetReportCode(reportCode);
                var exportSchedules = _scheduledReportRepository.GetExportSchedules(userId, code, scheduledFor);
                if (exportSchedules.HasItem())
                {
                    foreach (var schedule in exportSchedules)
                    {
                        var scheduledReportDetail = new ReportExportScheduleData<IScheduleCriteriaData>
                        {
                            DateAdded = schedule.DateAdded,
                            DeletedOn = schedule.DeletedOn,
                            Email = schedule.Email,
                            Id = schedule.Id,
                            IsActive = schedule.IsActive,
                            LastExecutedOn = schedule.LastExecutedOn,
                            Name = schedule.Name,
                            ReportCode = schedule.ReportCode,
                            ScheduleType = string.Equals(schedule.ScheduleType, ReportScheduleType.Weekly, StringComparison.OrdinalIgnoreCase) ? TextResourceManager.GetResource(TextResourceKeys.ReportExportScheduleOptionWeekly, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.ReportExportScheduleOptionMonthly, UiCultureCode)
                        };
                        if (string.Equals(reportCode, SearchReportType.TotalSearches, StringComparison.OrdinalIgnoreCase) || string.Equals(reportCode, SearchReportType.UniqueUsers, StringComparison.OrdinalIgnoreCase))
                        {
                            SetScheduleCriteriaForSearchReport(schedule.Criteria, scheduledReportDetail);
                        }
                        else if (string.Equals(reportCode, SourceUsageReportType.TotalUsage, StringComparison.OrdinalIgnoreCase) || string.Equals(reportCode, SourceUsageReportType.SourceUsageUniqueUsers, StringComparison.OrdinalIgnoreCase))
                        {
                            SetScheduleCriteriaForSourceUsageReport(schedule.Criteria, scheduledReportDetail);
                        }
                        else if (string.Equals(reportCode, ReportType.ProductOverview, StringComparison.OrdinalIgnoreCase))
                        {
                            SetScheduleCriteriaForProductOverviewReport(schedule.Criteria, scheduledReportDetail);
                        }
                        else if (string.Equals(reportCode, ReportType.WoltersKluwerCollections, StringComparison.OrdinalIgnoreCase))
                        {
                            SetScheduleCriteriaForWoltersKluwerCollectionsReport(schedule.Criteria, scheduledReportDetail);
                        }
                        else if (string.Equals(reportCode, BookshopReportType.ShopTransaction, StringComparison.OrdinalIgnoreCase))
                        {
                            SetScheduleCriteriaForBookshopTransactionReport(schedule.Criteria, scheduledReportDetail);
                        }
                        else if (string.Equals(reportCode, BookshopReportType.ShopPurchase, StringComparison.OrdinalIgnoreCase))
                        {
                            SetScheduleCriteriaForBookshopReport(schedule.Criteria, scheduledReportDetail);
                        }
                        else if (string.Equals(reportCode, NpsReportType.NpsScore, StringComparison.OrdinalIgnoreCase) || string.Equals(reportCode, NpsReportType.NpsMonthlyData, StringComparison.OrdinalIgnoreCase))
                        {
                            SetScheduleCriteriaForNpsReport(schedule.Criteria, scheduledReportDetail);
                        }
                        scheduledReportDetails.Add(scheduledReportDetail);
                    }
                }
            }
            return scheduledReportDetails;
        }

        /// <summary>
        /// Gets the report schedule details by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Report export schedule data
        /// </returns>
        public ReportExportScheduleDetails GetReportScheduleDetailsById(long id, int userId)
        {
            var scheduleReportDetails = new ReportExportScheduleDetails();
            if (id > 0)
            {
                var data = _scheduledReportRepository.GetReportScheduleDetailsById(id, userId);
                if (data != null)
                {
                    scheduleReportDetails = Mapper.Map<ReportExportScheduleDto, ReportExportScheduleDetails>(data);
                }
            }
            return scheduleReportDetails;
        }

        /// <summary>
        /// Updates the report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        public void UpdateReportExportSchedule(ReportExportScheduleDetails request)
        {
            if (request != null)
            {
                request.Email = RemoveDuplicateEmailAddress(request.Email);
                var isActiveSchedule = _scheduledReportRepository.IsActiveSchedule(request.Id, request.UserId);
                LogReportExportScheduleModified(request.Id, request.Name, request.ScheduleType, request.Email, isActiveSchedule, request.UserId);
                var data = Mapper.Map<ReportExportScheduleDetails, ReportExportSchedule>(request);
                _scheduledReportRepository.UpdateReportExportSchedule(data);
            }
        }

        /// <summary>
        /// Deletes the report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        public void DeleteReportExportSchedule(ReportExportScheduleDetails request)
        {
            if (request.Id > 0)
            {
                _scheduledReportRepository.DeleteReportExportSchedule(request.Id, request.UserId, request.ScheduledFor);
            }
        }

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="request">The request.</param>
        public void ChangeStatus(ReportExportScheduleDetails request)
        {
            if (request?.Id > 0)
            {
                var data = _scheduledReportRepository.GetReportScheduleDetailsById((int)request.Id, request.UserId);
                LogReportExportScheduleModified(request.Id, data.Name, data.ScheduleType, data.Email, request.IsActive, request.UserId);
                _scheduledReportRepository.ChangeStatus(request.Id, request.IsActive, request.UserId);
            }
        }

        /// <summary>
        /// Saves the export schedule.
        /// </summary>
        /// <param name="request">The search report request.</param>
        /// <returns>
        /// Returns schedule id
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        public long SaveExportSchedule<T>(ReportExportScheduleData<T> request) where T : IScheduleCriteriaData
        {
            long scheduleId = 0;
            if (request != null && !string.IsNullOrWhiteSpace(request.ReportCode))
            {
                request.Email = RemoveDuplicateEmailAddress(request.Email);
                string serializedData = null;
                string reportCode = null;
                switch (request.ReportCode)
                {
                    case SearchReportType.TotalSearches:
                    case SearchReportType.UniqueUsers:
                        var searchReportData = Mapper.Map<SearchReportRequest, ExportSearchReportEvent>(request.ReportExportScheduleFiltersData as SearchReportRequest);
                        serializedData = GetSerializedData(searchReportData, ExportReportName.SearchReport);
                        reportCode = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", ExportReportName.SearchReport, request.ReportCode);
                        break;
                    case SourceUsageReportType.TotalUsage:
                    case SourceUsageReportType.SourceUsageUniqueUsers:
                        var sourceUsageReportData = Mapper.Map<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest, ExportSourceUsageReportEvent>(request.ReportExportScheduleFiltersData as Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest);
                        serializedData = GetSerializedData(sourceUsageReportData, ExportReportName.SourceUsageReport);
                        reportCode = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", ExportReportName.SourceUsageReport, request.ReportCode);
                        break;
                    case ReportType.ProductOverview:
                        var productOverviewReportData = Mapper.Map<ProductOverviewReportRequest, ExportProductOverviewReportEvent>(request.ReportExportScheduleFiltersData as ProductOverviewReportRequest);
                        serializedData = GetSerializedData(productOverviewReportData, ExportReportName.ProductOverviewReport);
                        reportCode = ExportReportName.ProductOverviewReport;
                        break;
                    case ReportType.WoltersKluwerCollections:
                        var woltersKluwerCollectionsReportData = Mapper.Map<WoltersKluwerCollectionsReportRequest, ExportWoltersKluwerCollectionsReportEvent>(request.ReportExportScheduleFiltersData as WoltersKluwerCollectionsReportRequest);
                        serializedData = GetSerializedData(woltersKluwerCollectionsReportData, ExportReportName.WoltersKluwerCollectionsReport);
                        reportCode = ExportReportName.WoltersKluwerCollectionsReport;
                        break;
                    case BookshopReportType.ShopTransaction:
                        var shopTransactionReportData = Mapper.Map<BookshopTransactionReportRequest, ExportBookshopTransactionReportEvent>(request.ReportExportScheduleFiltersData as BookshopTransactionReportRequest);
                        serializedData = GetSerializedData(shopTransactionReportData, ExportReportName.BookshopTransactionReport);
                        reportCode = ExportReportName.BookshopTransactionReport;
                        break;
                    case BookshopReportType.ShopPurchase:
                        var shopPurchaseReportData = Mapper.Map<BookshopReportDataRequest, ExportBookshopReportEvent>(request.ReportExportScheduleFiltersData as BookshopReportDataRequest);
                        serializedData = GetSerializedData(shopPurchaseReportData, ExportReportName.BookshopReport);
                        reportCode = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", ExportReportName.BookshopReport, request.ReportCode);
                        break;
                    case NpsReportType.NpsScore:
                    case NpsReportType.NpsMonthlyData:
                        var npsReportData = Mapper.Map<NpsReportRequest, ExportNpsReportEvent>(request.ReportExportScheduleFiltersData as NpsReportRequest);
                        serializedData = GetSerializedData(npsReportData, ExportReportName.NpsReport);
                        reportCode = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", ExportReportName.NpsReport, request.ReportCode);
                        break;
                    case BookshopReportType.TeacherQuestionnaire:
                        var teacherQuestionnaireData = Mapper.Map<BookshopTeacherQuestionnaireReportRequest, ExportBookshopTeacherQuestionnaireReportEvent>(request.ReportExportScheduleFiltersData as BookshopTeacherQuestionnaireReportRequest);
                        serializedData = GetSerializedData(teacherQuestionnaireData, ExportReportName.BookshopTeacherQuestionnaireReport);
                        reportCode = ExportReportName.BookshopTeacherQuestionnaireReport;
                        break;
                    case UsersReportType.UserActivityMetrics:
                        var userActivityMetricsData = Mapper.Map<UserActivityReportRequest, UserActivityReportRequest>(request.ReportExportScheduleFiltersData as UserActivityReportRequest);
                        serializedData = GetSerializedData(userActivityMetricsData, UsersReportType.UserActivityMetrics);
                        reportCode = ExportReportName.UserActivityMetricsReport;
                        break;
                }
                var reportExportSchedule = new ReportExportSchedule
                {
                    DateAdded = DateTime.Now,
                    Email = request.Email,
                    IsActive = true,
                    Name = request.Name,
                    ReportCode = reportCode,
                    ScheduleType = request.ScheduleType,
                    UserId = request.UserId,
                    MarkDeleted = false,
                    Criteria = serializedData,
                    ScheduledFor = request.ScheduledFor
                };
                scheduleId = _scheduledReportRepository.SaveExportSchedule(reportExportSchedule);
            }
            return scheduleId;
        }

        /// <summary>
        /// Gets the serialized data.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data">The data.</param>
        /// <param name="reportName">Name of the report.</param>
        /// <returns>
        /// Returns Serialized Data
        /// </returns>
        private string GetSerializedData<T>(T data, string reportName)
        {
            var message = new Message<T>()
            {
                Id = Guid.NewGuid().ToString(),
                SubSiteCode = SubSiteCode,
                UiCultureCode = UiCultureCode,
                Name = reportName,
                Data = data
            };
            return JsonConvert.SerializeObject(message);
        }

        /// <summary>
        /// Sets the schedule criteria for search report.
        /// </summary>
        /// <param name="scheduleCriteria">The schedule criteria.</param>
        /// <param name="scheduledReportDetail">The scheduled report detail.</param>
        private void SetScheduleCriteriaForSearchReport(string scheduleCriteria, ReportExportScheduleData<IScheduleCriteriaData> scheduledReportDetail)
        {
            var criteria = JsonConvert.DeserializeObject<Message<ExportSearchReportEvent>>(scheduleCriteria);
            if (criteria.Data != null)
            {
                if (criteria.Data.SubSiteId > 0 || criteria.Data.ApplicationId > 0 || !string.IsNullOrWhiteSpace(criteria.Data.ReportPeriod) || !string.IsNullOrWhiteSpace(criteria.Data.ReportOption) || !string.IsNullOrWhiteSpace(criteria.Data.SearchQuery) || criteria.Data.CustomerSegmentNames.HasItem() || criteria.Data.CustomerSegmentUnitNames.HasItem() || criteria.Data.AccountManagers.HasItem() || criteria.Data.EmailDomains.HasItem())
                {
                    scheduledReportDetail.IsScheduleCriteriaAvailable = true;
                }
                var data = Mapper.Map<ExportSearchReportEvent, SearchReportResponse>(criteria.Data);
                data.ReportPeriod = GetReportPeriod(criteria.Data.ReportPeriod);
                data.ReportOption = GetReportOption(criteria.Data.ReportOption);
                data.ApplicationType = criteria.Data.ApplicationId != null && criteria.Data.ApplicationId > 0 ? _reportUnitOfWork.ApplicationRepository.GetApplicationTypeById(criteria.Data.ApplicationId.Value) : null;
                data.SubSite = criteria.Data.SubSiteId != null && criteria.Data.SubSiteId > 0 ? _subSiteInformation.GetSiteById(criteria.Data.SubSiteId.Value).Name : null;
                data.Customers.AddRange(_reportUnitOfWork.CompanyRepository.GetCompaniesById(criteria.Data.CompanyIds));
                scheduledReportDetail.ReportExportScheduleFiltersData = data;
            }
        }

        /// <summary>
        /// Sets the schedule criteria for source usage report.
        /// </summary>
        /// <param name="scheduleCriteria">The schedule criteria.</param>
        /// <param name="scheduledReportDetail">The scheduled report detail.</param>
        private void SetScheduleCriteriaForSourceUsageReport(string scheduleCriteria, ReportExportScheduleData<IScheduleCriteriaData> scheduledReportDetail)
        {
            var sourceUsageReportCriteria = JsonConvert.DeserializeObject<Message<ExportSourceUsageReportEvent>>(scheduleCriteria);
            if (sourceUsageReportCriteria.Data != null)
            {
                if (sourceUsageReportCriteria.Data.SourceTypes.HasItem() || sourceUsageReportCriteria.Data.AccountManagers.HasItem() || !string.IsNullOrWhiteSpace(sourceUsageReportCriteria.Data.ReportPeriod) || sourceUsageReportCriteria.Data.Publishers.HasItem() || sourceUsageReportCriteria.Data.PublicationTitles.HasItem() || !string.IsNullOrWhiteSpace(sourceUsageReportCriteria.Data.ReportOption) || sourceUsageReportCriteria.Data.OtherFilters.HasItem() || sourceUsageReportCriteria.Data.EmailDomains.HasItem() || sourceUsageReportCriteria.Data.SourceTypes.HasItem() || sourceUsageReportCriteria.Data.CustomerSegmentIds.Count > 0 || sourceUsageReportCriteria.Data.CustomerSegmentUnitIds.Count > 0 || sourceUsageReportCriteria.Data.ApplicationId > 0)
                {
                    scheduledReportDetail.IsScheduleCriteriaAvailable = true;
                }
                var data = Mapper.Map<ExportSourceUsageReportEvent, Model.BusinessModel.Reports.SourceUsage.SourceUsageReportResponse>(sourceUsageReportCriteria.Data);
                data.ReportPeriod = GetReportPeriod(sourceUsageReportCriteria.Data.ReportPeriod);
                data.ReportOption = GetReportOption(sourceUsageReportCriteria.Data.ReportOption);
                data.ApplicationType = sourceUsageReportCriteria.Data.ApplicationId != null && sourceUsageReportCriteria.Data.ApplicationId > 0 ? _reportUnitOfWork.ApplicationRepository.GetApplicationTypeById(sourceUsageReportCriteria.Data.ApplicationId.Value) : null;
                data.SubSite = sourceUsageReportCriteria.Data.SubSiteId != null && sourceUsageReportCriteria.Data.SubSiteId > 0 ? _subSiteInformation.GetSiteById(sourceUsageReportCriteria.Data.SubSiteId.Value).Name : null;
                data.Customers.AddRange(_reportUnitOfWork.CompanyRepository.GetCompaniesById(sourceUsageReportCriteria.Data.CompanyIds));
                data.CustomerSegmentNames.AddRange(_reportUnitOfWork.CustomerSegmentRepository.GetCustomerSegmentNames(sourceUsageReportCriteria.Data.CustomerSegmentIds));
                data.CustomerSegmentUnitNames.AddRange(_reportUnitOfWork.CustomerSegmentUnitRepository.GetCustomerSegmentUnitNames(sourceUsageReportCriteria.Data.CustomerSegmentUnitIds));
                scheduledReportDetail.ReportExportScheduleFiltersData = data;
            }
        }

        /// <summary>
        /// Gets the report period.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private string GetReportPeriod(string reportPeriod)
        {
            switch (reportPeriod)
            {
                case ReportPeriod.Week:
                    reportPeriod = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodWeek, UiCultureCode);
                    break;
                case ReportPeriod.Month:
                    reportPeriod = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodMonth, UiCultureCode);
                    break;
                case ReportPeriod.Quarter:
                    reportPeriod = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodQuarter, UiCultureCode);
                    break;
                case ReportPeriod.Year:
                    reportPeriod = TextResourceManager.GetResource(TextResourceKeys.ReportPeriodYear, UiCultureCode);
                    break;
            }
            return reportPeriod;
        }

        /// <summary>
        /// Gets the report option.
        /// </summary>
        /// <param name="reportOption">The report option.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private string GetReportOption(string reportOption)
        {
            switch (reportOption)
            {
                case SearchReportGroup.CurrentPeriod:
                    reportOption = TextResourceManager.GetResource(TextResourceKeys.SearchTextFilterCurrentPeriodOption, UiCultureCode);
                    break;
                case SearchReportGroup.PreviousYear:
                    reportOption = TextResourceManager.GetResource(TextResourceKeys.SearchTextFilterPreviousYearOption, UiCultureCode);
                    break;
            }
            return reportOption;
        }

        /// <summary>
        /// Logs the report export schedule modified.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="scheduleName">Name of the schedule.</param>
        /// <param name="scheduleType">Type of the schedule.</param>
        /// <param name="emails">The emails.</param>
        /// <param name="isActiveSchedule">Set to true, if schedule is active.</param>
        /// <param name="userId">The user identifier.</param>
        private void LogReportExportScheduleModified(long id, string scheduleName, string scheduleType, string emails, bool isActiveSchedule, int userId)
        {
            var changeMade = new StringBuilder();
            changeMade.Append(ReportExportScheduleLoggingInfo.ScheduleId + id.ToString(CultureInfo.InvariantCulture));
            changeMade.Append(", " + ReportExportScheduleLoggingInfo.ScheduleName + scheduleName);
            changeMade.Append(", " + ReportExportScheduleLoggingInfo.ScheduleType + scheduleType);
            changeMade.Append(", " + ReportExportScheduleLoggingInfo.Emails + emails);
            changeMade.Append(", " + ReportExportScheduleLoggingInfo.IsActive + isActiveSchedule);
            var logRequestData = new AppUsageLogRequest
            {
                EventId = EventType.ReportScheduleModified,
                UserId = userId,
                ChangesMade = changeMade.ToString(),
                LanguageCode = UiCultureCode
            };
            _logger.LogApplicationUsage(logRequestData);
        }

        /// <summary>
        /// Removes the duplicate email address.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns emails
        /// </returns>
        private static string RemoveDuplicateEmailAddress(string email)
        {
            var splittedArray = email.Split(";".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            return string.Join(";", splittedArray.Distinct().ToArray());
        }

        /// <summary>
        /// Sets the schedule criteria for product overview report.
        /// </summary>
        /// <param name="scheduleCriteria">The schedule criteria.</param>
        /// <param name="scheduledReportDetail">The scheduled report detail.</param>
        private void SetScheduleCriteriaForProductOverviewReport(string scheduleCriteria, ReportExportScheduleData<IScheduleCriteriaData> scheduledReportDetail)
        {
            var productOverviewReportCriteria = JsonConvert.DeserializeObject<Message<ExportProductOverviewReportEvent>>(scheduleCriteria);
            if (productOverviewReportCriteria.Data != null)
            {
                if (!string.IsNullOrWhiteSpace(productOverviewReportCriteria.Data.LawArea) || !string.IsNullOrWhiteSpace(productOverviewReportCriteria.Data.SourceType) || !string.IsNullOrWhiteSpace(productOverviewReportCriteria.Data.AccessType) || productOverviewReportCriteria.Data.SubSiteId > 0 || (productOverviewReportCriteria.Data.CompanyId > 0 && !productOverviewReportCriteria.Data.IsCompanyAdmin))
                {
                    scheduledReportDetail.IsScheduleCriteriaAvailable = true;
                }
                var data = Mapper.Map<ExportProductOverviewReportEvent, ProductOverviewReportData>(productOverviewReportCriteria.Data);
                data.SubSite = productOverviewReportCriteria.Data.SubSiteId != null && productOverviewReportCriteria.Data.SubSiteId > 0 ? _subSiteInformation.GetSiteById(productOverviewReportCriteria.Data.SubSiteId.Value).Name : null;
                data.Customer = productOverviewReportCriteria.Data.IsCompanyAdmin ? "" : _reportUnitOfWork.CompanyRepository.GetCompanyNameById(productOverviewReportCriteria.Data.CompanyId);
                if (!string.IsNullOrWhiteSpace(productOverviewReportCriteria.Data.SourceType))
                {
                    data.SourceType = SourceUtility.GetSourceTypesText(UiCultureCode)[productOverviewReportCriteria.Data.SourceType];
                }
                scheduledReportDetail.ReportExportScheduleFiltersData = data;
            }
        }

        /// <summary>
        /// Sets the schedule criteria for wolters kluwer collections report.
        /// </summary>
        /// <param name="scheduleCriteria">The schedule criteria.</param>
        /// <param name="scheduledReportDetail">The scheduled report detail.</param>
        private void SetScheduleCriteriaForWoltersKluwerCollectionsReport(string scheduleCriteria, ReportExportScheduleData<IScheduleCriteriaData> scheduledReportDetail)
        {
            var woltersKluwerCollectionsReportCriteria = JsonConvert.DeserializeObject<Message<ExportWoltersKluwerCollectionsReportEvent>>(scheduleCriteria);
            if (woltersKluwerCollectionsReportCriteria.Data != null)
            {
                if (!string.IsNullOrWhiteSpace(woltersKluwerCollectionsReportCriteria.Data.LawArea) || !string.IsNullOrWhiteSpace(woltersKluwerCollectionsReportCriteria.Data.SourceType) || woltersKluwerCollectionsReportCriteria.Data.PublicationTitleId > 0 || woltersKluwerCollectionsReportCriteria.Data.SubSiteId > 0 || (woltersKluwerCollectionsReportCriteria.Data.CompanyId > 0 && !woltersKluwerCollectionsReportCriteria.Data.IsCompanyAdministrator))
                {
                    scheduledReportDetail.IsScheduleCriteriaAvailable = true;
                }
                var data = Mapper.Map<ExportWoltersKluwerCollectionsReportEvent, WoltersKluwerCollectionsReportData>(woltersKluwerCollectionsReportCriteria.Data);
                data.SubSite = woltersKluwerCollectionsReportCriteria.Data.SubSiteId != null && woltersKluwerCollectionsReportCriteria.Data.SubSiteId > 0 ? _subSiteInformation.GetSiteById(woltersKluwerCollectionsReportCriteria.Data.SubSiteId.Value).Name : null;
                data.Customer = woltersKluwerCollectionsReportCriteria.Data.IsCompanyAdministrator ? "" : _reportUnitOfWork.CompanyRepository.GetCompanyNameById(woltersKluwerCollectionsReportCriteria.Data.CompanyId);
                data.CollectionName = _reportUnitOfWork.PublicationTitlesRepository.GetPublicationName(woltersKluwerCollectionsReportCriteria.Data.PublicationTitleId);
                if (!string.IsNullOrWhiteSpace(woltersKluwerCollectionsReportCriteria.Data.SourceType))
                {
                    data.SourceType = SourceUtility.GetSourceTypesText(UiCultureCode)[woltersKluwerCollectionsReportCriteria.Data.SourceType];
                }
                scheduledReportDetail.ReportExportScheduleFiltersData = data;
            }
        }

        /// <summary>
        /// Sets the schedule criteria for bookshop transaction report.
        /// </summary>
        /// <param name="scheduleCriteria">The schedule criteria.</param>
        /// <param name="scheduledReportDetail">The scheduled report detail.</param>
        private void SetScheduleCriteriaForBookshopTransactionReport(string scheduleCriteria, ReportExportScheduleData<IScheduleCriteriaData> scheduledReportDetail)
        {
            var bookshopReportCriteria = JsonConvert.DeserializeObject<Message<ExportBookshopTransactionReportEvent>>(scheduleCriteria);
            if (bookshopReportCriteria.Data != null)
            {
                if (!string.IsNullOrWhiteSpace(bookshopReportCriteria.Data.TransactionId) || !string.IsNullOrWhiteSpace(bookshopReportCriteria.Data.BookTitle) || bookshopReportCriteria.Data.UserId > 0 || bookshopReportCriteria.Data.Statuses.Count > 0 || !string.IsNullOrWhiteSpace(bookshopReportCriteria.Data.Isbn))
                {
                    scheduledReportDetail.IsScheduleCriteriaAvailable = true;
                }
                var data = Mapper.Map<ExportBookshopTransactionReportEvent, BookshopTransactionReportResponse>(bookshopReportCriteria.Data);
                var orderStatus = string.Empty;
                data.Statuses.Clear();
                foreach (var status in bookshopReportCriteria.Data.Statuses)
                {
                    switch (status)
                    {
                        case BookshopOrderStatus.SuccessWithPaymentConfirmationPending:
                            orderStatus = TextResourceManager.GetResource(TextResourceKeys.SuccessPaymentConfirmationPending, UiCultureCode);
                            break;
                        case BookshopOrderStatus.SuccessWithPaymentConfirmed:
                            orderStatus = TextResourceManager.GetResource(TextResourceKeys.SuccessPaymentConfirmed, UiCultureCode);
                            break;
                        case BookshopOrderStatus.Pending:
                            orderStatus = TextResourceManager.GetResource(TextResourceKeys.Pending, UiCultureCode);
                            break;
                        case BookshopOrderStatus.Cancel:
                            orderStatus = TextResourceManager.GetResource(TextResourceKeys.Canceled, UiCultureCode);
                            break;
                        case BookshopOrderStatus.AccessRevoked:
                            orderStatus = TextResourceManager.GetResource(TextResourceKeys.OrderStatusAccessRevoked, UiCultureCode);
                            break;
                        case BookshopOrderStatus.Fail:
                            orderStatus = TextResourceManager.GetResource(TextResourceKeys.Failed, UiCultureCode);
                            break;
                    }
                    data.Statuses.Add(orderStatus);
                }
                scheduledReportDetail.ReportExportScheduleFiltersData = data;
            }
        }

        /// <summary>
        /// Sets the schedule criteria for bookshop report.
        /// </summary>
        /// <param name="scheduleCriteria">The schedule criteria.</param>
        /// <param name="scheduledReportDetail">The scheduled report detail.</param>
        private void SetScheduleCriteriaForBookshopReport(string scheduleCriteria, ReportExportScheduleData<IScheduleCriteriaData> scheduledReportDetail)
        {
            var bookshopTransactionReportCriteria = JsonConvert.DeserializeObject<Message<ExportBookshopReportEvent>>(scheduleCriteria);
            if (bookshopTransactionReportCriteria.Data != null)
            {
                if (!string.IsNullOrWhiteSpace(bookshopTransactionReportCriteria.Data.ReportPeriod) || !string.IsNullOrWhiteSpace(bookshopTransactionReportCriteria.Data.ReportOption) || bookshopTransactionReportCriteria.Data.BookTitles.Count > 0 || bookshopTransactionReportCriteria.Data.Publishers.Count > 0 || bookshopTransactionReportCriteria.Data.CompanyIds.Count > 0)
                {
                    scheduledReportDetail.IsScheduleCriteriaAvailable = true;
                }
                var data = Mapper.Map<ExportBookshopReportEvent, BookshopReportScheduleResponse>(bookshopTransactionReportCriteria.Data);
                data.Customers.AddRange(_reportUnitOfWork.CompanyRepository.GetCompaniesById(bookshopTransactionReportCriteria.Data.CompanyIds));
                data.ReportPeriod = GetReportPeriod(bookshopTransactionReportCriteria.Data.ReportPeriod);
                data.ReportOption = GetReportOption(bookshopTransactionReportCriteria.Data.ReportOption);
                scheduledReportDetail.ReportExportScheduleFiltersData = data;
            }
        }


        /// <summary>
        /// Gets the report code.
        /// </summary>
        /// <param name="reportCode">The report code.</param>
        /// <returns>
        /// Returns report code
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static string GetReportCode(string reportCode)
        {
            string code = null;
            switch (reportCode)
            {
                case SearchReportType.TotalSearches:
                case SearchReportType.UniqueUsers:
                    code = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", ExportReportName.SearchReport, reportCode);
                    break;
                case SourceUsageReportType.TotalUsage:
                case SourceUsageReportType.SourceUsageUniqueUsers:
                    code = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", ExportReportName.SourceUsageReport, reportCode);
                    break;
                case ReportType.ProductOverview:
                    code = reportCode;
                    break;
                case ReportType.WoltersKluwerCollections:
                    code = reportCode;
                    break;
                case BookshopReportType.ShopTransaction:
                    code = ExportReportName.BookshopTransactionReport;
                    break;
                case BookshopReportType.ShopPurchase:
                    code = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", ExportReportName.BookshopReport, reportCode);
                    break;
                case NpsReportType.NpsScore:
                case NpsReportType.NpsMonthlyData:
                    code = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", ExportReportName.NpsReport, reportCode);
                    break;
                case BookshopReportType.TeacherQuestionnaire:
                    code = ExportReportName.BookshopTeacherQuestionnaireReport;
                    break;
                case UsersReportType.UserActivityMetrics:
                    code = ExportReportName.UserActivityMetricsReport;
                    break;
            }
            return code;
        }

        /// <summary>
        /// Sets the schedule criteria for Nps report.
        /// </summary>
        /// <param name="scheduleCriteria">The schedule criteria.</param>
        /// <param name="scheduledReportDetail">The scheduled report detail.</param>
        private void SetScheduleCriteriaForNpsReport(string scheduleCriteria, ReportExportScheduleData<IScheduleCriteriaData> scheduledReportDetail)
        {
            var criteria = JsonConvert.DeserializeObject<Message<ExportNpsReportEvent>>(scheduleCriteria);
            if (criteria.Data != null)
            {
                if (criteria.Data.UserId > 0 || criteria.Data.CompanyIds.HasItem() || !string.IsNullOrWhiteSpace(criteria.Data.ReportPeriod) || !string.IsNullOrWhiteSpace(criteria.Data.ReportOption) || criteria.Data.CustomerSegmentUnitIds.HasItem() || criteria.Data.CustomerSegmentIds.HasItem())
                {
                    scheduledReportDetail.IsScheduleCriteriaAvailable = true;
                }
                var data = Mapper.Map<ExportNpsReportEvent, NpsReportScheduleResponse>(criteria.Data);
                data.ReportPeriod = GetReportPeriod(criteria.Data.ReportPeriod);
                data.ReportOption = GetReportOption(criteria.Data.ReportOption);
                data.Customers.AddRange(_reportUnitOfWork.CompanyRepository.GetCompaniesById(criteria.Data.CompanyIds));
                data.CustomerSegmentNames.AddRange(_reportUnitOfWork.CustomerSegmentRepository.GetCustomerSegmentNames(criteria.Data.CustomerSegmentIds));
                data.CustomerSegmentUnitNames.AddRange(_reportUnitOfWork.CustomerSegmentUnitRepository.GetCustomerSegmentUnitNames(criteria.Data.CustomerSegmentUnitIds));
                scheduledReportDetail.ReportExportScheduleFiltersData = data;
            }
        }

        #endregion

    }
}