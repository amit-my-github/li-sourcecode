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
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.Nps;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Mail;

namespace LI.BusinessLayer.Report.Nps
{
    /// <summary>
    /// NPS report sender class
    /// </summary>
    public class NpsReportSender : BusinessBase, INpsReportSender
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
        /// The NPS report exporter
        /// </summary>
        private readonly INpsReportExporter _npsReportExporter;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The NPS report chart
        /// </summary>
        private readonly INpsReportChart _npsReportChart;

        /// <summary>
        /// The NPS report data provider
        /// </summary>
        private readonly INpsReportDataProvider _npsReportDataProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsReportSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="eventProducer">The event producer.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="npsReportExporter">The NPS report exporter.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="npsReportChart">The NPS report chart.</param>
        /// <param name="npsReportDataProvider">The NPS report data provider.</param>
        public NpsReportSender(string subSiteCode, IEventProducer eventProducer, IMailManager mailManager, INpsReportExporter npsReportExporter, IAppUserRepository appUserRepository, INpsReportDataProvider npsReportDataProvider, INpsReportChart npsReportChart)
        {
            _appUserRepository = appUserRepository;
            _npsReportExporter = npsReportExporter;
            _mailManager = mailManager;
            _eventProducer = eventProducer;
            _npsReportChart = npsReportChart;
            _npsReportDataProvider = npsReportDataProvider;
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
            _npsReportExporter.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
            _npsReportChart.SubSiteCode = subSiteCode;
            _npsReportDataProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _eventProducer.UiCultureCode = uiCultureCode;
            _npsReportExporter.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _npsReportChart.UiCultureCode = uiCultureCode;
            _npsReportDataProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the NPS report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendNpsReport(NpsReportRequest request)
        {
            var data = Mapper.Map<NpsReportRequest, ExportNpsReportEvent>(request);
            _eventProducer.Produce(ExportReportName.NpsReport, ExportReportRoutingKey.GetKey(ExportReportName.NpsReport), data);
        }

        /// <summary>
        /// Sends the NPS score report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendNpsScoreReport(NpsReportRequest request)
        {
            if (request != null)
            {
                var export = _npsReportExporter.GetNpsScoreDataToExport(request);
                if (export != null && export.Length > 0)
                {
                    Send(request, export, TextResourceKeys.NpsScore);
                }
                else
                {
                    Send(request, TextResourceKeys.NpsScore);
                }
            }
        }

        /// <summary>
        /// Sends the NPS monthly data report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendNpsMonthlyDataReport(NpsReportRequest request)
        {
            if (request != null)
            {
                var npsMonthlyDataList = _npsReportDataProvider.GetNpsMonthlyReportData(request);
                if (npsMonthlyDataList.HasItem())
                {
                    var export = _npsReportExporter.GetNpsMonthlyDataToExport(npsMonthlyDataList);
                    Send(request, export, TextResourceKeys.NpsMonthlyData);
                }
                else
                {
                    Send(request, TextResourceKeys.NpsMonthlyData);
                }
            }
        }

        /// <summary>
        /// Sends the NPS responses report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendNpsResponsesReport(NpsReportRequest request)
        {
            if (request != null)
            {
                request.PageSize = 0;
                request.StartOffset = 0;
                var response = _npsReportDataProvider.GetNpsResponsesReportData(request);
                if (response != null && response.NpsResponseDetails.HasItem())
                {
                    var export = _npsReportExporter.GetNpsResponsesDataToExport(response);
                    Send(request, export, TextResourceKeys.NpsResponses);
                }
                else
                {
                    Send(request, TextResourceKeys.NpsResponses);
                }
            }
        }

        /// <summary>
        /// Sends the drivers.
        /// </summary>
        /// <param name="npsReportRequest">The request.</param>
        public void SendNpsDriversReport(NpsReportRequest npsReportRequest)
        {
            if (npsReportRequest != null)
            {
                var isCompanyExist = _npsReportChart.SetCompanyIdsAndReportPeriod(npsReportRequest);
                if (isCompanyExist)
                {
                    var npsDrivers = _npsReportChart.GetNpsDriversExport(npsReportRequest);
                    if (npsDrivers != null)
                    {
                        var export = _npsReportExporter.GetNpsDriversData(npsDrivers);
                        Send(npsReportRequest, export, TextResourceKeys.NpsDriverReportHeader);
                    }
                }
            }
        }

        /// <summary>
        /// Sends the NPS usage type report.
        /// </summary>
        /// <param name="npsReportRequest">The NPS report request.</param>
        public void SendNpsUsageTypeReport(NpsReportRequest npsReportRequest)
        {
            if (npsReportRequest != null)
            {
                var export = _npsReportExporter.GetNpsUsageTypeData(npsReportRequest);
                if (export != null && export.Length > 0)
                {
                    Send(npsReportRequest, export, TextResourceKeys.NpsUsageTypeReportHeader);
                }
                else
                {
                    Send(npsReportRequest, TextResourceKeys.NpsUsageTypeReportHeader);
                }
            }
        }

        /// <summary>
        /// Sends the report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="reportData">The report data.</param>
        /// <param name="reportName">Name of the report.</param>
        private void Send(NpsReportRequest request, byte[] reportData, string reportName)
        {
            if (reportData != null && reportData.Length > 0)
            {
                if (!request.IsScheduledReportRequest)
                {
                    request.Email.Clear();
                    request.Email.Add(_appUserRepository.GetEmailByUserId(request.UserId));
                }
                var fileName = $"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(reportName, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}";
                foreach (var toEmail in request.Email)
                {
                    var mailData = new MailData
                    {
                        ToEmail = toEmail,
                        FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                        IsHtmlBody = true,
                        FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
                    };
                    var messageText = request.IsScheduledReportRequest ? ReportUtility.GenerateHtml(request.ScheduleName, request.StartDate, request.EndDate, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.ReportAttachedFileText, UiCultureCode);
                    var subjectText = request.IsScheduledReportRequest ? SetSubjectText(request.ScheduleType, fileName) : fileName;
                    _mailManager.TemplateKey = Core.Common.Constants.Template.NewReportExportEmail;
                    _mailManager.Subject = fileName;
                    _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, subjectText }, { Core.Common.Constants.Placeholder.MessageText, messageText } };
                    using (var stream = new MemoryStream(reportData))
                    {
                        mailData.MailAttachment.Add(new Attachment(stream, string.Format(CultureInfo.InvariantCulture, "{0}{1}", fileName, FileExtension.Excel)) { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                        _mailManager.SetTemplate();
                        _mailManager.SendMail(mailData);
                    }
                }
            }
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="reportName">Name of the report.</param>
        private void Send(NpsReportRequest request, string reportName)
        {
            if (!request.IsScheduledReportRequest)
            {
                request.Email.Clear();
                request.Email.Add(_appUserRepository.GetEmailByUserId(request.UserId));
            }
            var subject = $"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(reportName, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}";
            foreach (var toEmail in request.Email)
            {
                var mailData = new MailData
                {
                    ToEmail = toEmail,
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true,
                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
                };
                var subjectText = request.IsScheduledReportRequest ? SetSubjectText(request.ScheduleType, subject) : subject;
                _mailManager.TemplateKey = Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail;
                _mailManager.Subject = subject;
                _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, subjectText } };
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
            var subjectText = $"{TextResourceManager.GetResource(TextResourceKeys.ReportScheduleTypeWeekly, UiCultureCode)} {fileName}";
            if (string.Equals(scheduleType, ReportScheduleType.Monthly, StringComparison.OrdinalIgnoreCase))
            {
                subjectText = $"{TextResourceManager.GetResource(TextResourceKeys.ReportScheduleTypeMonthly, UiCultureCode)} {fileName}";
            }
            return subjectText;
        }

        #endregion
    }
}