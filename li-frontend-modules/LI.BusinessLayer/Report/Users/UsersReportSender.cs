using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Producers;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.Users;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using static System.FormattableString;

namespace LI.BusinessLayer.Report.Users
{
    /// <summary>
    /// Users report sender class
    /// </summary>
    public class UsersReportSender : BusinessBase, IUsersReportSender
    {
        #region Member variables

        /// <summary>
        /// The event producer
        /// </summary>
        private readonly IEventProducer _eventProducer;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The users report exporter
        /// </summary>
        private readonly IUsersReportExporter _usersReportExporter;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersReportSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="eventProducer">The event producer.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="usersReportExporter">The users report exporter.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        public UsersReportSender(string subSiteCode, IEventProducer eventProducer, IMailManager mailManager, IUsersReportExporter usersReportExporter, IAppUserRepository appUserRepository, ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
            _appUserRepository = appUserRepository;
            _usersReportExporter = usersReportExporter;
            _mailManager = mailManager;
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
            _eventProducer.SubSiteCode = subSiteCode;
            _usersReportExporter.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _eventProducer.UiCultureCode = uiCultureCode;
            _usersReportExporter.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the chart data.
        /// </summary>
        /// <param name="usersReportRequest">The users report request.</param>
        public void SendChartData(UsersReportRequest usersReportRequest)
        {
            var data = Mapper.Map<UsersReportRequest, ExportUsersReportEvent>(usersReportRequest);
            _eventProducer.Produce(ExportReportName.UsersReport, ExportReportRoutingKey.GetKey(ExportReportName.UsersReport), data);
        }

        /// <summary>
        /// Sends the specified users report response.
        /// </summary>
        /// <param name="usersReportRequest">The users report request.</param>
        public void Send(UsersReportRequest usersReportRequest)
        {
            if (usersReportRequest != null)
            {
                SetCompanyIdsAndReportPeriod(usersReportRequest);
                var export = _usersReportExporter.GetExportData(usersReportRequest);
                Send(usersReportRequest.UserId, export, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.Website, UiCultureCode)} {TextResourceManager.GetResource(TextResourceKeys.UniqueUsersReportChartHeaderText, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
            }
        }

        /// <summary>
        /// Sends the user activity metrics.
        /// </summary>
        /// <param name="reportRequestedBy">The report requested by.</param>
        public void SendUserActivityMetrics(int reportRequestedBy)
        {
            if (reportRequestedBy > 0)
            {
                _eventProducer.Produce(ExportReportName.UserActivityMetricsReport, ExportReportRoutingKey.GetKey(ExportReportName.UserActivityMetricsReport), new ExportUserActivityMetricsReportEvent { ReportRequestedBy = reportRequestedBy });
            }
        }

        /// <summary>
        /// Sends the user activity metrics report.
        /// </summary>
        /// <param name="reportRequestedBy">The report requested by.</param>
        public void SendUserActivityMetricsReport(int reportRequestedBy)
        {
            if (reportRequestedBy > 0)
            {
                var data = _usersReportExporter.GetUserActivityMetrics();
                if (data.Length > 0)
                {
                    Send(reportRequestedBy, data, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.UserActivityMetricsReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                }
                else
                {
                    Send(reportRequestedBy, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.UserActivityMetricsReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                }
            }
        }

        /// <summary>
        /// Sends the user activity metrics scheduled report request.
        /// </summary>
        /// <param name="userActivityMetricsReportRequest">The user activity metrics report request.</param>
        public void SendUserActivityMetricsScheduledReportRequest(UserActivityReportRequest userActivityMetricsReportRequest)
        {
            if (userActivityMetricsReportRequest != null)
            {
                var userActivityMetricsReportData = _usersReportExporter.GetUserActivityMetrics();
                userActivityMetricsReportRequest.Email.Clear();
                userActivityMetricsReportRequest.Email.Add(_appUserRepository.GetEmailByUserId(userActivityMetricsReportRequest.ReportRequestedBy));
                SendScheduledReportRequest(userActivityMetricsReportRequest, userActivityMetricsReportData, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.UserActivityMetricsReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
            }
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="exportedBy">The exported by.</param>
        /// <param name="subject">The subject.</param>
        private void Send(int exportedBy, string subject)
        {
            var mailData = new MailData
            {
                ToEmail = _appUserRepository.GetEmailByUserId(exportedBy),
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.TemplateKey = Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail;
            _mailManager.Subject = subject;
            _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, subject }, { Core.Common.Constants.Placeholder.MessageText, TextResourceManager.GetResource(TextResourceKeys.ReportAttachedFileText, UiCultureCode) } };
            _mailManager.SetTemplate();
            _mailManager.SendMail(mailData);
        }

        /// <summary>
        /// Sends the specified exported by.
        /// </summary>
        /// <param name="exportedBy">The exported by.</param>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        private void Send(int exportedBy, byte[] reportData, string fileName)
        {
            var mailData = new MailData
            {
                ToEmail = _appUserRepository.GetEmailByUserId(exportedBy),
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.TemplateKey = Core.Common.Constants.Template.NewReportExportEmail;
            _mailManager.Subject = fileName;
            _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, fileName }, { Core.Common.Constants.Placeholder.MessageText, TextResourceManager.GetResource(TextResourceKeys.ReportAttachedFileText, UiCultureCode) } };
            using (var stream = new MemoryStream(reportData))
            {
                mailData.MailAttachment.Add(new Attachment(stream, string.Format(CultureInfo.InvariantCulture, "{0}{1}", fileName, FileExtension.Excel)) { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Sets the subject text.
        /// </summary>
        /// <param name="scheduleType">Type of the schedule.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>The formatted subject text for the scheduled report.</returns>
        private string SetSubjectText(string scheduleType, string fileName)
        {
            var subjectText = string.Format(CultureInfo.InvariantCulture, "{0} {1}", TextResourceManager.GetResource(TextResourceKeys.ReportScheduleTypeWeekly, UiCultureCode), fileName);
            if (string.Equals(scheduleType, ReportScheduleType.Monthly, StringComparison.OrdinalIgnoreCase))
            {
                subjectText = string.Format(CultureInfo.InvariantCulture, "{0} {1}", TextResourceManager.GetResource(TextResourceKeys.ReportScheduleTypeMonthly, UiCultureCode), fileName);
            }
            return subjectText;
        }

        /// <summary>
        /// Sends the scheduled report request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        private void SendScheduledReportRequest(UserActivityReportRequest request, byte[] reportData, string fileName)
        {
            var mailData = new MailData
            {
                ToEmail = _appUserRepository.GetEmailByUserId(request.ReportRequestedBy),
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.TemplateKey = Core.Common.Constants.Template.NewReportExportEmail;
            var messageText = request.IsScheduledReportRequest ? ReportUtility.GenerateHtml(request.ScheduleName , null, null, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.ReportAttachedFileText, UiCultureCode);
            var subjectText = SetSubjectText(request.ScheduleType, fileName);
            _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, subjectText }, { Core.Common.Constants.Placeholder.MessageText, messageText } };
            _mailManager.Subject = fileName;
            using (var stream = new MemoryStream(reportData))
            {
                mailData.MailAttachment.Add(new Attachment(stream, string.Format(CultureInfo.InvariantCulture, "{0}{1}", fileName, FileExtension.Excel)) { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Sets the company ids and report period.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetCompanyIdsAndReportPeriod(UsersReportRequest request)
        {
            request.ReportPeriod = ReportUtility.TransformToFieldName(request.ReportPeriod);
            if (!request.CompanyIds.HasItem())
            {
                var companyData = _companyRepository.GetCompaniesByName(string.Empty, 0, false);
                if (companyData.HasItem())
                {
                    request.CompanyIds.AddRange(companyData.Select(item => item.CompID).ToList());
                }
            }
        }

        #endregion
    }
}