using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Source;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Globalization;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.ProductOverview;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Mail;
using static System.FormattableString;

namespace LI.BusinessLayer.Report.ProductOverview
{
    /// <summary>
    /// Product overview report sender
    /// </summary>
    public class ProductOverviewReportSender : BusinessBase, IProductOverviewReportSender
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
        /// The product overview data provider
        /// </summary>
        private readonly IProductOverviewDataProvider _productOverviewDataProvider;

        /// <summary>
        /// The product overview report excel generator
        /// </summary>
        private readonly IProductOverviewReportExcelGenerator _productOverviewReportExcelGenerator;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The source access right change report provider
        /// </summary>
        private readonly ISourceAccessRightChangeReportProvider _sourceAccessRightChangeReportProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductOverviewReportSender"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="eventProducer">The event producer.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="productOverviewDataProvider">The product overview data provider.</param>
        /// <param name="productOverviewReportExcelGenerator">The product overview report excel generator.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="sourceAccessRightChangeReportProvider">The source access right change report provider.</param>
#pragma warning disable S107 // Methods should not have too many parameters
        public ProductOverviewReportSender(string subSiteCode, IEventProducer eventProducer, IMailManager mailManager, IAppUserRepository appUserRepository, IProductOverviewDataProvider productOverviewDataProvider, IProductOverviewReportExcelGenerator productOverviewReportExcelGenerator, ICompanyRepository companyRepository, ISourceAccessRightChangeReportProvider sourceAccessRightChangeReportProvider)
#pragma warning restore S107 // Methods should not have too many parameters
        {
            _eventProducer = eventProducer;
            _mailManager = mailManager;
            _appUserRepository = appUserRepository;
            _productOverviewDataProvider = productOverviewDataProvider;
            _productOverviewReportExcelGenerator = productOverviewReportExcelGenerator;
            _companyRepository = companyRepository;
            _sourceAccessRightChangeReportProvider = sourceAccessRightChangeReportProvider;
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
            _productOverviewDataProvider.SubSiteCode = subSiteCode;
            _productOverviewReportExcelGenerator.SubSiteCode = subSiteCode;
            _sourceAccessRightChangeReportProvider.SubSiteCode = subSiteCode;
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
            _productOverviewDataProvider.UiCultureCode = uiCultureCode;
            _productOverviewReportExcelGenerator.UiCultureCode = uiCultureCode;
            _sourceAccessRightChangeReportProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Exports the specified product overview report request.
        /// </summary>
        /// <param name="productOverviewReportRequest">The product overview report request.</param>
        public void Export(ProductOverviewReportRequest productOverviewReportRequest)
        {
            var data = Mapper.Map<ProductOverviewReportRequest, ExportProductOverviewReportEvent>(productOverviewReportRequest);
            _eventProducer.Produce(ExportReportName.ProductOverviewReport, ExportReportRoutingKey.GetKey(ExportReportName.ProductOverviewReport), data);
        }

        /// <summary>
        /// Sends the specified product overview report request.
        /// </summary>
        /// <param name="productOverviewReportRequest">The product overview report request.</param>
        public void Send(ProductOverviewReportRequest productOverviewReportRequest)
        {
            if (productOverviewReportRequest != null)
            {
                var productOverviewReportData = _productOverviewDataProvider.GetProductOverviewDetails(productOverviewReportRequest);
                var companyName = _companyRepository.GetCompanyNameById(productOverviewReportRequest.CompanyId);
                var fileName = productOverviewReportRequest.IsCompanyAdmin
                    ? Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.ProductOverviewReportTitle, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}")
                    : Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.ProductOverviewReportTitle, UiCultureCode)} - {companyName} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}");
                if (!productOverviewReportRequest.IsScheduledReportRequest)
                {
                    productOverviewReportRequest.Email.Clear();
                    productOverviewReportRequest.Email.Add(_appUserRepository.GetEmailByUserId(productOverviewReportRequest.ExportedBy));
                }
                if (productOverviewReportData != null && productOverviewReportData.ProductOverviewReportData.Count > 0)
                {
                    var reportData = _productOverviewReportExcelGenerator.Generate(productOverviewReportData);
                    SendProductOverviewReport(productOverviewReportRequest, reportData, fileName);
                }
                else
                {
                    SendProductOverviewReport(productOverviewReportRequest, fileName);
                }
            }
        }

        /// <summary>
        /// Exports the source access right change report.
        /// </summary>
        /// <param name="sourceAccessRightsChangeReportRequest">The source access rights change report request.</param>
        public void ExportSourceAccessRightChangeReport(SourceAccessRightsChangeReportRequest sourceAccessRightsChangeReportRequest)
        {
            var data = Mapper.Map<SourceAccessRightsChangeReportRequest, ExportSourceAccessRightsChangeReportEvent>(sourceAccessRightsChangeReportRequest);
            _eventProducer.Produce(ExportReportName.SourceAccessRightsChangeReport, ExportReportRoutingKey.GetKey(ExportReportName.SourceAccessRightsChangeReport), data);
        }

        /// <summary>
        /// Sends the source access right change report.
        /// </summary>
        /// <param name="sourceAccessRightsChangeReportRequest">The source access rights change report request.</param>
        public void SendSourceAccessRightChangeReport(SourceAccessRightsChangeReportRequest sourceAccessRightsChangeReportRequest)
        {
            if (sourceAccessRightsChangeReportRequest != null && sourceAccessRightsChangeReportRequest.RunId > 0 && sourceAccessRightsChangeReportRequest.CompanyId > 0)
            {
                var sourceAccessRightsChangeReportData = _sourceAccessRightChangeReportProvider.GetSourceAccessRightsChangeReportExportData(sourceAccessRightsChangeReportRequest.RunId, sourceAccessRightsChangeReportRequest.CompanyId);
                var fileName = $"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.SourceAccessRightChangeReportName, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)}";
                var toEmail = _appUserRepository.GetEmailByUserId(sourceAccessRightsChangeReportRequest.ExportedBy);
                if (sourceAccessRightsChangeReportData != null && sourceAccessRightsChangeReportData.Length > 0)
                {
                    var templatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, fileName }, { Core.Common.Constants.Placeholder.MessageText, TextResourceManager.GetResource(TextResourceKeys.ReportAttachedFileText, UiCultureCode) } };
                    SendMail(toEmail, sourceAccessRightsChangeReportData, fileName, templatePlaceholders);
                }
                else
                {
                    var templatePlaceholders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SubjectText, fileName } };
                    SendMail(toEmail, fileName, templatePlaceholders);
                }
            }
        }

        /// <summary>
        /// Sends the product overview report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        private void SendProductOverviewReport(ProductOverviewReportRequest request, byte[] reportData, string fileName)
        {
            foreach (var toEmail in request.Email)
            {
                var templatePlaceholders = new Dictionary<string, string>
                {
                    { Core.Common.Constants.Placeholder.SubjectText, request.IsScheduledReportRequest ? SetSubjectText(request.ScheduleType, fileName) : fileName },
                    { Core.Common.Constants.Placeholder.MessageText, request.IsScheduledReportRequest ? ReportUtility.GenerateHtml(request.ScheduleName, null, null, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.ReportAttachedFileText, UiCultureCode)}
                };
                SendMail(toEmail, reportData, fileName, templatePlaceholders);
            }
        }

        /// <summary>
        /// Sends the product overview report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="fileName">Name of the file.</param>
        private void SendProductOverviewReport(ProductOverviewReportRequest request, string fileName)
        {
            foreach (var toEmail in request.Email)
            {
                var templatePlaceholders = new Dictionary<string, string>
                {
                    { Core.Common.Constants.Placeholder.SubjectText, request.IsScheduledReportRequest ? SetSubjectText(request.ScheduleType, fileName) : fileName }
                };
                SendMail(toEmail, fileName, templatePlaceholders);
            }
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="toEmail">To email.</param>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="templatePlaceholders">The template placeholders.</param>
        private void SendMail(string toEmail, byte[] reportData, string fileName, Dictionary<string, string> templatePlaceholders)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = toEmail,
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.TemplateKey = Core.Common.Constants.Template.NewReportExportEmail;
            _mailManager.TemplatePlaceholders = templatePlaceholders;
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
        /// <param name="toEmail">To email.</param>
        /// <param name="subject">The subject.</param>
        /// <param name="templatePlaceholders">The template placeholders.</param>
        private void SendMail(string toEmail, string subject, Dictionary<string, string> templatePlaceholders)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = toEmail,
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.TemplateKey = Core.Common.Constants.Template.ReportExportNoRecordsFoundEmail;
            _mailManager.TemplatePlaceholders = templatePlaceholders;
            _mailManager.Subject = subject;
            _mailManager.SetTemplate();
            _mailManager.SendMail(mailData);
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
