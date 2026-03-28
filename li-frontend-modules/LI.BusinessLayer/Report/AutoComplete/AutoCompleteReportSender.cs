using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Producers;
using LI.Core.Common.Constants;
using LI.Core.Globalization;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.AutoComplete;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Mail;
using static System.FormattableString;

namespace LI.BusinessLayer.Report.AutoComplete
{
    /// <summary>
    /// Automatic complete report sender class
    /// </summary>
    public class AutoCompleteReportSender : BusinessBase, IAutoCompleteReportSender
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
        /// The automatic complete report exporter
        /// </summary>
        private readonly IAutoCompleteReportExporter _autoCompleteReportExporter;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoCompleteReportSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="eventProducer">The event producer.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="autoCompleteReportExporter">The automatic complete report exporter.</param>
        public AutoCompleteReportSender(string subSiteCode, IEventProducer eventProducer, IMailManager mailManager, IAppUserRepository appUserRepository, IAutoCompleteReportExporter autoCompleteReportExporter)
        {
            _appUserRepository = appUserRepository;
            _autoCompleteReportExporter = autoCompleteReportExporter;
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
            _autoCompleteReportExporter.SubSiteCode = subSiteCode;
            _eventProducer.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _autoCompleteReportExporter.UiCultureCode = uiCultureCode;
            _eventProducer.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the automatic complete report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendAutoCompleteReport(AutoCompleteReportRequest request)
        {
            var data = Mapper.Map<AutoCompleteReportRequest, ExportAutoCompleteReportEvent>(request);
            _eventProducer.Produce(ExportReportName.AutoCompleteReport, ExportReportRoutingKey.GetKey(ExportReportName.AutoCompleteReport), data);
        }

        /// <summary>
        /// Sends the total clicks report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendTotalClicksReport(AutoCompleteReportRequest request)
        {
            if (request != null)
            {
                var reportData = _autoCompleteReportExporter.TotalClicksExport(request);
                if (reportData.Length > 0)
                {
                    Send(request.UserId, reportData, TextResourceKeys.AutoCompleteReportTotalClicksFilterHeaderText);
                }
                else
                {
                    Send(request.UserId, TextResourceKeys.AutoCompleteReportTotalClicksFilterHeaderText);
                }
            }
        }

        /// <summary>
        /// Sends the position clicked histogram report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendPositionClickedHistogramReport(AutoCompleteReportRequest request)
        {
            if (request != null)
            {
                var reportData = _autoCompleteReportExporter.PositionClickedHistogramExport(request);
                if (reportData.Length > 0)
                {
                    Send(request.UserId, reportData, TextResourceKeys.AutoCompleteReportPositionClickedHistogramFilterHeaderText);
                }
                else
                {
                    Send(request.UserId, TextResourceKeys.AutoCompleteReportPositionClickedHistogramFilterHeaderText);
                }
            }
        }

        /// <summary>
        /// Sends the unique users report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendUniqueUsersReport(AutoCompleteReportRequest request)
        {
            if (request != null)
            {
                var reportData = _autoCompleteReportExporter.ExportUniqueUsers(request);
                if (reportData.Length > 0)
                {
                    Send(request.UserId, reportData, TextResourceKeys.UniqueUsersReportChartHeaderText);
                }
                else
                {
                    Send(request.UserId, TextResourceKeys.UniqueUsersReportChartHeaderText);
                }   
            }
        }

        /// <summary>
        /// Sends the total keystrokes saved report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendTotalKeystrokesSavedReport(AutoCompleteReportRequest request)
        {
            if (request != null)
            {
                var reportData = _autoCompleteReportExporter.ExportTotalKeystrokesSaved(request);
                if (reportData.Length > 0)
                {
                    Send(request.UserId, reportData, TextResourceKeys.AutoCompleteReportTotalKeystrokesSavedTitle);
                }
                else
                {
                    Send(request.UserId, TextResourceKeys.AutoCompleteReportTotalKeystrokesSavedTitle);
                }
            }
        }

        /// <summary>
        /// Sends the specified exported by.
        /// </summary>
        /// <param name="exportedBy">The exported by.</param>
        /// <param name="reportData">The report data.</param>
        /// <param name="reportName">Name of the report.</param>
        private void Send(int exportedBy, byte[] reportData, string reportName)
        {
            if (reportData != null && reportData.Length > 0)
            {
                var fileName = Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(reportName, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}");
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
        }

        /// <summary>
        /// Sends the specified exported by.
        /// </summary>
        /// <param name="exportedBy">The exported by.</param>
        /// <param name="reportName">Name of the report.</param>
        private void Send(int exportedBy, string reportName)
        {
            var subject = Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(reportName, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}");
            var mailData = new MailData
            {
                ToEmail = _appUserRepository.GetEmailByUserId(exportedBy),
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.TemplateKey = Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail;
            _mailManager.Subject = subject;
            _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, subject } };
            _mailManager.SetTemplate();
            _mailManager.SendMail(mailData);
        }

        #endregion
    }
}
