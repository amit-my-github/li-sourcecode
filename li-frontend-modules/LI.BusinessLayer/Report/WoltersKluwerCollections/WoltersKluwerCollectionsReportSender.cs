using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Producers;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Globalization;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Mail;
using static System.FormattableString;

namespace LI.BusinessLayer.Report.WoltersKluwerCollections
{
    /// <summary>
    /// Wolters kluwer collections report sender class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IWoltersKluwerCollectionsReportSender" />
    public class WoltersKluwerCollectionsReportSender : BusinessBase, IWoltersKluwerCollectionsReportSender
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
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The wolters kluwer collections data provider
        /// </summary>
        private readonly IWoltersKluwerCollectionsDataProvider _woltersKluwerCollectionsDataProvider;

        /// <summary>
        /// The wolters kluwer collections report excel generator
        /// </summary>
        private readonly IWoltersKluwerCollectionsReportExcelGenerator _woltersKluwerCollectionsReportExcelGenerator;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WoltersKluwerCollectionsReportSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="eventProducer">The event producer.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="woltersKluwerCollectionsDataProvider">The wolters kluwer collections data provider.</param>
        /// <param name="woltersKluwerCollectionsReportExcelGenerator">The wolters kluwer collections report excel generator.</param>
        /// <param name="companyRepository">The company repository.</param>
        public WoltersKluwerCollectionsReportSender(string subSiteCode, IEventProducer eventProducer, IMailManager mailManager, IAppUserRepository appUserRepository, IWoltersKluwerCollectionsDataProvider woltersKluwerCollectionsDataProvider, IWoltersKluwerCollectionsReportExcelGenerator woltersKluwerCollectionsReportExcelGenerator, ICompanyRepository companyRepository)
        {
            _eventProducer = eventProducer;
            _mailManager = mailManager;
            _appUserRepository = appUserRepository;
            _woltersKluwerCollectionsDataProvider = woltersKluwerCollectionsDataProvider;
            _woltersKluwerCollectionsReportExcelGenerator = woltersKluwerCollectionsReportExcelGenerator;
            _companyRepository = companyRepository;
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
            _mailManager.SubSiteCode = subSiteCode;
            _woltersKluwerCollectionsDataProvider.SubSiteCode = subSiteCode;
            _woltersKluwerCollectionsReportExcelGenerator.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _eventProducer.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _woltersKluwerCollectionsDataProvider.UiCultureCode = uiCultureCode;
            _woltersKluwerCollectionsReportExcelGenerator.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Exports the specified wolters kluwer collections report request.
        /// </summary>
        /// <param name="woltersKluwerCollectionsReportRequest">The wolters kluwer collections report request.</param>
        public void Export(WoltersKluwerCollectionsReportRequest woltersKluwerCollectionsReportRequest)
        {
            var data = Mapper.Map<WoltersKluwerCollectionsReportRequest, ExportWoltersKluwerCollectionsReportEvent>(woltersKluwerCollectionsReportRequest);
            _eventProducer.Produce(ExportReportName.WoltersKluwerCollectionsReport, ExportReportRoutingKey.GetKey(ExportReportName.WoltersKluwerCollectionsReport), data);
        }

        /// <summary>
        /// Sends the specified wolters kluwer collections report request.
        /// </summary>
        /// <param name="woltersKluwerCollectionsReportRequest">The wolters kluwer collections report request.</param>
        public void Send(WoltersKluwerCollectionsReportRequest woltersKluwerCollectionsReportRequest)
        {
            if (woltersKluwerCollectionsReportRequest != null)
            {
                woltersKluwerCollectionsReportRequest.IsExportReport = true;
                var woltersKluwerCollectionsReportData = _woltersKluwerCollectionsDataProvider.GetWoltersKluwerCollectionsDetails(woltersKluwerCollectionsReportRequest);
                string fileName;
                if (woltersKluwerCollectionsReportRequest.IsCompanyAdministrator)
                {
                    fileName = Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerCollectionsReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}");
                }
                else
                {
                    var companyName = _companyRepository.GetCompanyNameById(woltersKluwerCollectionsReportRequest.CompanyId);
                    fileName = Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.WoltersKluwerCollectionsReportTitle, UiCultureCode)} - {companyName} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}");
                }
                if (woltersKluwerCollectionsReportData != null && woltersKluwerCollectionsReportData.WoltersKluwerCollectionsReportData.Count > 0)
                {
                    var reportData = _woltersKluwerCollectionsReportExcelGenerator.Generate(woltersKluwerCollectionsReportData);
                    SendReport(woltersKluwerCollectionsReportRequest, reportData, fileName);
                }
                else
                {
                    SendReport(woltersKluwerCollectionsReportRequest, fileName);
                }
            }
        }

        /// <summary>
        /// Sends the product overview report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        private void SendReport(WoltersKluwerCollectionsReportRequest request, byte[] reportData, string fileName)
        {
            if (!request.IsScheduledReportRequest)
            {
                request.Email.Clear();
                request.Email.Add(_appUserRepository.GetEmailByUserId(request.ExportedBy));
            }
            foreach (var toEmail in request.Email)
            {
                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true,
                    ToEmail = toEmail,
                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
                };
                _mailManager.TemplateKey = Core.Common.Constants.Template.NewReportExportEmail;
                var messageText = request.IsScheduledReportRequest ? ReportUtility.GenerateHtml(request.ScheduleName, null, null, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.ReportAttachedFileText, UiCultureCode);
                _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, request.IsScheduledReportRequest ? SetSubjectText(request.ScheduleType, fileName) : fileName }, { Core.Common.Constants.Placeholder.MessageText, messageText } };
                _mailManager.Subject = fileName;
                using (var stream = new MemoryStream(reportData))
                {
                    mailData.MailAttachment.Add(new Attachment(stream, string.Format(CultureInfo.InvariantCulture, "{0}{1}", fileName, FileExtension.Excel)) { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                    _mailManager.SetTemplate();
                    _mailManager.SendMail(mailData);
                }
            }
        }

        /// <summary>
        /// Sends the report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="subject">The subject.</param>
        private void SendReport(WoltersKluwerCollectionsReportRequest request, string subject)
        {
            if (!request.IsScheduledReportRequest)
            {
                request.Email.Clear();
                request.Email.Add(_appUserRepository.GetEmailByUserId(request.ExportedBy));
            }
            foreach (var toEmail in request.Email)
            {
                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true,
                    ToEmail = toEmail,
                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
                };
                _mailManager.TemplateKey = Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail;
                _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, request.IsScheduledReportRequest ? SetSubjectText(request.ScheduleType, subject) : subject } };
                _mailManager.Subject = subject;
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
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
