using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Producers;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Data.Entity;
using LI.Data.Repository.Logging;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using static System.FormattableString;

namespace LI.BusinessLayer.Report.Search
{
    /// <summary>
    /// Search report sender
    /// </summary>
    public class SearchReportSender : BusinessBase, ISearchReportSender
    {
        #region Member variables

        /// <summary>
        /// The search report export
        /// </summary>
        private readonly ISearchReportExport _searchReportExport;

        /// <summary>
        /// The search type repository
        /// </summary>
        private readonly ISearchTypeRepository _searchTypeRepository;

        /// <summary>
        /// The excel generator/
        /// </summary>
        private readonly IExcelGenerator _excelGenerator;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The event producer
        /// </summary>
        private readonly IEventProducer _eventProducer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchReportSender"/> class.
        /// </summary>
        /// <param name="subSiteCode"></param>
        /// <param name="searchReportExport"></param>
        /// <param name="searchTypeRepository"></param>
        /// <param name="excelGenerator"></param>
        /// <param name="mailManager"></param>
        /// <param name="appUserRepository"></param>
        /// <param name="eventProducer"></param>
#pragma warning disable S107 // Methods should not have too many parameters
        public SearchReportSender(string subSiteCode, ISearchReportExport searchReportExport, ISearchTypeRepository searchTypeRepository, IExcelGenerator excelGenerator, IMailManager mailManager, IAppUserRepository appUserRepository, IEventProducer eventProducer)
#pragma warning restore S107 // Methods should not have too many parameters
        {
            _searchReportExport = searchReportExport;
            _searchTypeRepository = searchTypeRepository;
            _excelGenerator = excelGenerator;
            _mailManager = mailManager;
            _appUserRepository = appUserRepository;
            _eventProducer = eventProducer;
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
            _searchReportExport.SubSiteCode = subSiteCode;
            _excelGenerator.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
            _eventProducer.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _excelGenerator.UiCultureCode = uiCultureCode;
            _searchReportExport.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _eventProducer.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the search report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendSearchReport(SearchReportRequest request)
        {
            if (request != null)
            {
                var data = Mapper.Map<SearchReportRequest, ExportSearchReportEvent>(request);
                _eventProducer.Produce(ExportReportName.SearchReport, ExportReportRoutingKey.GetKey(ExportReportName.SearchReport), data);
            }
        }

        /// <summary>
        /// Send the total searches report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendTotalSearchReport(SearchReportRequest request)
        {
            if (request != null)
            {
                request.ReportPeriod = ReportUtility.TransformToFieldName(request.ReportPeriod);
                var exportSolrData = _searchReportExport.GetChartDataToExport(request);
                var searchTypeIds = GetSearchTypeIds(request.ApplicationId);
                var searchType = _searchTypeRepository.GetSearchTypes(searchTypeIds.ToList());
                if (exportSolrData != null)
                {
                    var isPreviousYearOption = !string.IsNullOrWhiteSpace(request.ReportOption) && string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase);
                    SetFinalDataForExport(searchType, exportSolrData, request.IsApplyUniqueUser, isPreviousYearOption);
                    var export = _excelGenerator.Export(request, exportSolrData, searchType);
                    Send(request, export, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(request.IsApplyUniqueUser ? TextResourceKeys.UniqueUsersReportChartHeaderText : TextResourceKeys.SearchReportTotalSearchTextFilterHeaderText, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                }
                else
                {
                    Send(request, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(request.IsApplyUniqueUser ? TextResourceKeys.UniqueUsersReportChartHeaderText : TextResourceKeys.SearchReportTotalSearchTextFilterHeaderText, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                }
            }
        }

        /// <summary>
        /// Sends the frequent searches report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendFrequentSearchesReport(SearchReportRequest request)
        {
            if (request != null)
            {
                request.ReportPeriod = ReportUtility.TransformToFieldName(request.ReportPeriod);
                var exportSolrData = _searchReportExport.GetFrequentSearchesToExport(request);
                if (exportSolrData != null && exportSolrData.SearchData.HasItem())
                {
                    var export = _excelGenerator.ExportFrequentSearches(request, exportSolrData);
                    Send(request, export, string.Format(CultureInfo.InvariantCulture, "{0}: {1} - {2}", TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode), TextResourceManager.GetResource(TextResourceKeys.SearchReportFrequentSearchesHeaderText, UiCultureCode), CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)));
                }
                else
                {
                    Send(request, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.SearchReportFrequentSearchesHeaderText, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                }
            }
        }

        /// <summary>
        /// Sends the search performance report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendSearchPerformanceReport(SearchReportRequest request)
        {
            if (request != null)
            {
                request.ReportPeriod = ReportUtility.TransformToFieldName(request.ReportPeriod);
                var exportSolrData = _searchReportExport.GetSearchPerformanceReportToExport(request);
                if (exportSolrData != null && exportSolrData.ExportChartData.HasItem())
                {
                    var export = _excelGenerator.ExportSearchPerformance(request, exportSolrData);
                    Send(request, export, string.Format(CultureInfo.InvariantCulture, "{0}: {1} - {2}", TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode), TextResourceManager.GetResource(TextResourceKeys.SearchReportSearchPerformanceHeaderText, UiCultureCode), CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)));
                }
                else
                {
                    Send(request, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.SearchReportSearchPerformanceHeaderText, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                }
            }
        }

        /// <summary>
        /// Sends the total searches per segment report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendTotalSearchesPerSegmentReport(SearchReportRequest request)
        {
            if (request != null)
            {
                request.ReportPeriod = ReportUtility.TransformToFieldName(request.ReportPeriod);
                var exportSolrData = _searchReportExport.GetTotalSearchesPerSegmentChartDataToExport(request);
                if (exportSolrData != null && exportSolrData.ExportSegmentChartData.HasItem())
                {
                    var export = _excelGenerator.ExportTotalSearchesPerSegment(request, exportSolrData);
                    Send(request, export, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.SearchReportTotalSearchSegmentFilterHeaderText, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                }
                else
                {
                    Send(request, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.SearchReportTotalSearchSegmentFilterHeaderText, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                }
            }
        }

        /// <summary>
        /// Gets the search type ids.
        /// </summary>
        /// <param name="applicationId">The application identifier.</param>
        /// <returns>Returns the search type ids</returns>
        private static ICollection<decimal> GetSearchTypeIds(int? applicationId)
        {
            var searchTypeIds = new List<decimal>();
            switch (applicationId)
            {
                case 1:
                    searchTypeIds.AddRange(new List<decimal> { Core.Common.Constants.LoggingSearchType.SimpleSearch, Core.Common.Constants.LoggingSearchType.ComprehensiveSearch, Core.Common.Constants.LoggingSearchType.SearchInCrossReference });
                    break;
                case 3:
                    searchTypeIds.Add(Core.Common.Constants.LoggingSearchType.SimpleSearch);
                    break;
                default:
                    searchTypeIds.AddRange(new List<decimal> { Core.Common.Constants.LoggingSearchType.SimpleSearch, Core.Common.Constants.LoggingSearchType.ComprehensiveSearch, Core.Common.Constants.LoggingSearchType.SearchInCrossReference });
                    break;
            }
            return searchTypeIds;
        }

        /// <summary>
        /// Sets the final data for export.
        /// </summary>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="exportReport">The export report.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private static void SetFinalDataForExport(IEnumerable<SearchType> searchTypes, ExportReport exportReport, bool isApplyUniqueUser, bool isPreviousYearOption)
        {
            var enumerable = searchTypes as SearchType[] ?? searchTypes.ToArray();
            if (isApplyUniqueUser)
            {
                exportReport.ExportUniqueUserData.AddRange(GetExportData(exportReport.ExportUniqueUserReportData, enumerable, true));
                if (isPreviousYearOption)
                {
                    exportReport.ExportPreviousYearUniqueUserData.AddRange(GetExportData(exportReport.ExportPreviousYearUniqueUserReportData, enumerable, true));
                }
            }
            else
            {
                exportReport.ExportReportData.AddRange(GetExportData(exportReport.ExportData, enumerable, false));
                if (isPreviousYearOption)
                {
                    exportReport.ExportPreviousYearReportData.AddRange(GetExportData(exportReport.ExportPreviousYearData, enumerable, false));
                }
            }
        }

        /// <summary>
        /// Gets the export data.
        /// </summary>
        /// <param name="exportData">The export data.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="isUniqueUser">if set to <c>true</c> [is unique user].</param>
        /// <returns>Returns the total record of export data based on search type</returns>
        private static ICollection<ExportData> GetExportData(ICollection<ExportData> exportData, IEnumerable<SearchType> searchTypes, bool isUniqueUser)
        {
            var exportReportData = new List<ExportData>();
            var searchTypeInformation = new Dictionary<string, string>();
            if (exportData != null && exportData.Count > 0)
            {
                foreach (var item in searchTypes)
                {
                    searchTypeInformation.Add(Convert.ToString(item.SearchTypeID, CultureInfo.InvariantCulture), item.Name);
                }
                exportReportData.AddRange(GetExportReportData(exportData, searchTypeInformation, isUniqueUser));
            }
            return exportReportData;
        }

        /// <summary>
        /// Gets the export report data.
        /// </summary>
        /// <param name="exportData">The export data.</param>
        /// <param name="searchTypeInformation">The search type information.</param>
        /// <param name="isUniqueUser">if set to <c>true</c> [is unique user].</param>
        /// <returns>Returns the total record of export data based on search type</returns>
        private static ICollection<ExportData> GetExportReportData(ICollection<ExportData> exportData, Dictionary<string, string> searchTypeInformation, bool isUniqueUser)
        {
            var exportReportData = new List<ExportData>();
            var subType = 0;
            var year = 0;
            foreach (var dr in exportData)
            {
                if (dr.Year == year && dr.Subtype == subType)
                {
                    subType = dr.Subtype;
                    year = dr.Year;
                }
                else
                {
                    var data = new ExportData { ReportType = dr.Subtype == 0 ? Convert.ToString(dr.Year, CultureInfo.InvariantCulture) : string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", Convert.ToString(dr.Year, CultureInfo.InvariantCulture), "-", dr.Subtype) };
                    if (isUniqueUser)
                    {
                        var allSearchType = exportData.Where(item => item.Year == dr.Year && item.Subtype == dr.Subtype)
                        .Where(i => searchTypeInformation.ContainsKey(Convert.ToString(i.SearchTypeId, CultureInfo.InvariantCulture)))
                        .ToDictionary(i => searchTypeInformation[Convert.ToString(i.SearchTypeId, CultureInfo.InvariantCulture)], i => Convert.ToInt32(i.UniqueUsers, CultureInfo.InvariantCulture));
                        data.TotalSearchTypes = allSearchType;
                        exportReportData.Add(data);
                    }
                    else
                    {
                        var allSearchType = exportData.Where(item => item.Year == dr.Year && item.Subtype == dr.Subtype)
                       .Where(i => searchTypeInformation.ContainsKey(Convert.ToString(i.SearchTypeId, CultureInfo.InvariantCulture)))
                       .ToDictionary(i => searchTypeInformation[Convert.ToString(i.SearchTypeId, CultureInfo.InvariantCulture)], i => i.SearchesTotal);
                        data.TotalSearchTypes = allSearchType;
                        exportReportData.Add(data);
                    }
                    subType = dr.Subtype;
                    year = dr.Year;
                }
            }
            return exportReportData;
        }

        /// <summary>
        /// Sends the specified exported by.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        private void Send(SearchReportRequest request, byte[] reportData, string fileName)
        {
            var toEmails = SetToEmails(request.UserId, request.IsScheduledReportRequest, request.Email);
            foreach (var toEmail in toEmails)
            {
                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(Core.Common.Constants.ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true,
                    ToEmail = toEmail,
                    FromName = ApplicationConfigurationManager.GetKey<string>(Core.Common.Constants.ConfigKeys.FromEmailName, SubSiteCode)
                };
                _mailManager.TemplateKey = Core.Common.Constants.Template.NewReportExportEmail;
                var messageText = request.IsScheduledReportRequest ? ReportUtility.GenerateHtml(request.ScheduleName, request.StartDate, request.EndDate, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.ReportAttachedFileText, UiCultureCode);
                var subjectText = request.IsScheduledReportRequest ? SetSubjectText(request.ScheduleType, fileName) : fileName;
                _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, subjectText }, { Core.Common.Constants.Placeholder.MessageText, messageText } };
                _mailManager.Subject = fileName;
                using (var stream = new MemoryStream(reportData))
                {
                    mailData.MailAttachment.Add(new Attachment(stream, string.Format(CultureInfo.InvariantCulture, "{0}{1}", fileName, Core.Common.Constants.FileExtension.Excel)) { ContentType = new System.Net.Mime.ContentType(Core.Common.Constants.ContentType.Excel) });
                    _mailManager.SetTemplate();
                    _mailManager.SendMail(mailData);
                }
            }
        }

        /// <summary>
        /// Sends the specified exported by.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="subject">The subject.</param>
        private void Send(SearchReportRequest request, string subject)
        {
            var toEmails = SetToEmails(request.UserId, request.IsScheduledReportRequest, request.Email);
            foreach (var toEmail in toEmails)
            {
                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(Core.Common.Constants.ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true,
                    ToEmail = toEmail,
                    FromName = ApplicationConfigurationManager.GetKey<string>(Core.Common.Constants.ConfigKeys.FromEmailName, SubSiteCode)
                };
                _mailManager.TemplateKey = Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail;
                var subjectText = request.IsScheduledReportRequest ? SetSubjectText(request.ScheduleType, subject) : subject;
                _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, subjectText } };
                _mailManager.Subject = subject;
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Sets to emails.
        /// </summary>
        /// <param name="exportedBy">The exported by.</param>
        /// <param name="isScheduledReportRequest">if set to true, then it is scheduled report request.</param>
        /// <param name="emails">The emails.</param>
        /// <returns>
        /// Returns to emails
        /// </returns>
        private ICollection<string> SetToEmails(int exportedBy, bool isScheduledReportRequest, ICollection<string> emails)
        {
            var toEmails = new List<string>();
            if (isScheduledReportRequest)
            {
                toEmails.AddRange(emails);
            }
            else
            {
                toEmails.Add(_appUserRepository.GetEmailByUserId(exportedBy));
            }
            return toEmails;
        }

        /// <summary>
        /// Sets the subject text.
        /// </summary>
        /// <param name="scheduleType">Type of the schedule.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns subject text
        /// </returns>
        private string SetSubjectText(string scheduleType, string fileName)
        {
            var subjectText = string.Format(CultureInfo.InvariantCulture, "{0} {1}", TextResourceManager.GetResource(TextResourceKeys.ReportScheduleTypeWeekly, UiCultureCode), fileName);
            if (string.Equals(scheduleType, ReportScheduleType.Monthly, StringComparison.OrdinalIgnoreCase))
            {
                subjectText = string.Format(CultureInfo.InvariantCulture, "{0} {1}", TextResourceManager.GetResource(TextResourceKeys.ReportScheduleTypeMonthly, UiCultureCode), fileName);
            }
            return subjectText;
        }

        #endregion
    }
}
