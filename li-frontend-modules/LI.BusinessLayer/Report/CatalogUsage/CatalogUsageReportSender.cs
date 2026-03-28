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
using LI.Model.BusinessModel.Reports.CatalogUsage;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Mail;
using static System.FormattableString;

namespace LI.BusinessLayer.Report.CatalogUsage
{
    /// <summary>
    /// Catalog usage report sender class
    /// </summary>
    public class CatalogUsageReportSender : BusinessBase, ICatalogUsageReportSender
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
        /// The catalog usage report chart provider
        /// </summary>
        private readonly ICatalogUsageReportChartProvider _catalogUsageReportChartProvider;

        /// <summary>
        /// The catalog usage report excel generator
        /// </summary>
        private readonly ICatalogUsageReportExcelGenerator _catalogUsageReportExcelGenerator;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogUsageReportSender"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="eventProducer">The event producer.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="catalogUsageReportChartProvider">The catalog usage report chart provider.</param>
        /// <param name="catalogUsageReportExcelGenerator">The catalog usage report excel generator.</param>
        public CatalogUsageReportSender(string subSiteCode, IEventProducer eventProducer, IMailManager mailManager, IAppUserRepository appUserRepository, ICatalogUsageReportChartProvider catalogUsageReportChartProvider, ICatalogUsageReportExcelGenerator catalogUsageReportExcelGenerator)
        {
            _eventProducer = eventProducer;
            _mailManager = mailManager;
            _appUserRepository = appUserRepository;
            _catalogUsageReportChartProvider = catalogUsageReportChartProvider;
            _catalogUsageReportExcelGenerator = catalogUsageReportExcelGenerator;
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
            _catalogUsageReportExcelGenerator.SubSiteCode = subSiteCode;
            _catalogUsageReportChartProvider.SubSiteCode = subSiteCode;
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
            _catalogUsageReportChartProvider.UiCultureCode = uiCultureCode;
            _catalogUsageReportExcelGenerator.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the catalog usage report data.
        /// </summary>
        /// <param name="catalogUsageReportRequest">The catalog usage report request.</param>
        public void SendCatalogUsageReportData(CatalogUsageReportRequest catalogUsageReportRequest)
        {
            var data = Mapper.Map<CatalogUsageReportRequest, ExportCatalogUsageReportEvent>(catalogUsageReportRequest);
            _eventProducer.Produce(ExportReportName.CatalogUsageReport, ExportReportRoutingKey.GetKey(ExportReportName.CatalogUsageReport), data);
        }

        /// <summary>
        /// Sends the catalog usage report.
        /// </summary>
        /// <param name="catalogUsageReportRequest">The catalog usage report request.</param>
        public void SendCatalogUsageReport(CatalogUsageReportRequest catalogUsageReportRequest)
        {
            if (catalogUsageReportRequest != null)
            {
                var data = _catalogUsageReportChartProvider.GetChart(catalogUsageReportRequest);
                if (data != null && (data.Charts.Count > 0 || data.PreviousYearChartData.Count > 0 || data.Years.Count > 0))
                {
                    if (string.Equals(catalogUsageReportRequest.ReportType, CatalogUsageReportType.DocumentUsageReport, StringComparison.OrdinalIgnoreCase))
                    {
                        var reportData = _catalogUsageReportExcelGenerator.GetCatalogUsageReportData(catalogUsageReportRequest, data, true);
                        if (reportData.HasItem())
                        {
                            SendMail(catalogUsageReportRequest.UserId, reportData, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.CatalogUsageReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                        }
                    }
                    else if (string.Equals(catalogUsageReportRequest.ReportType, CatalogUsageReportType.CheckInCheckOutReport, StringComparison.OrdinalIgnoreCase))
                    {
                        var reportData = _catalogUsageReportExcelGenerator.GetCatalogUsageReportData(catalogUsageReportRequest, data, false);
                        if (reportData.HasItem())
                        {
                            SendMail(catalogUsageReportRequest.UserId, reportData, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.CatalogCheckInCheckOutReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                        }
                    }
                }
                else
                {
                    if (string.Equals(catalogUsageReportRequest.ReportType, CatalogUsageReportType.DocumentUsageReport, StringComparison.OrdinalIgnoreCase))
                    {
                        SendMail(catalogUsageReportRequest.UserId, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.CatalogUsageReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                    }
                    else if (string.Equals(catalogUsageReportRequest.ReportType, CatalogUsageReportType.CheckInCheckOutReport, StringComparison.OrdinalIgnoreCase))
                    {
                        SendMail(catalogUsageReportRequest.UserId, Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.CatalogCheckInCheckOutReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}"));
                    }
                }
            }
        }

        /// <summary>
        /// Sends the specified exported by.
        /// </summary>
        /// <param name="exportedBy">The exported by.</param>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        private void SendMail(int exportedBy, byte[] reportData, string fileName)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = _appUserRepository.GetEmailByUserId(exportedBy),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.TemplateKey = Core.Common.Constants.Template.NewReportExportEmail;
            _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, fileName }, { Core.Common.Constants.Placeholder.MessageText, TextResourceManager.GetResource(TextResourceKeys.ReportAttachedFileText, UiCultureCode) } };
            _mailManager.Subject = fileName;
            using (var stream = new MemoryStream(reportData))
            {
                mailData.MailAttachment.Add(new Attachment(stream, string.Format(CultureInfo.InvariantCulture, "{0}{1}", fileName, FileExtension.Excel)) { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="exportedBy">The exported by.</param>
        /// <param name="fileName">Name of the file.</param>
        private void SendMail(int exportedBy, string fileName)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = _appUserRepository.GetEmailByUserId(exportedBy),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.TemplateKey = Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail;
            _mailManager.TemplatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, fileName } };
            _mailManager.Subject = fileName;
            _mailManager.SetTemplate();
            _mailManager.SendMail(mailData);
        }

        #endregion
    }
}
