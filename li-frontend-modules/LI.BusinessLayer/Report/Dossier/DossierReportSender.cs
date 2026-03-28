using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Producers;
using LI.Core.Common.Constants;
using LI.Core.Common.RegularExpressions;
using LI.Core.Globalization;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.Dossier;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Mail;
using System.Text.RegularExpressions;
using static System.FormattableString;

namespace LI.BusinessLayer.Report.Dossier
{
    /// <summary>
    /// Dossier report sender class
    /// </summary>
    public class DossierReportSender : BusinessBase, IDossierReportSender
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
        /// The dossier report provider
        /// </summary>
        private readonly IDossierReportProvider _dossierReportProvider;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierReportSender"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="eventProducer">The event producer.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="dossierReportProvider">The dossier report provider.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public DossierReportSender(string subSiteCode, IEventProducer eventProducer, IMailManager mailManager, IDossierReportProvider dossierReportProvider, ICompanyRepository companyRepository, IAppUserRepository appUserRepository)
        {
            _eventProducer = eventProducer;
            _mailManager = mailManager;
            _dossierReportProvider = dossierReportProvider;
            _companyRepository = companyRepository;
            _appUserRepository = appUserRepository;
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
            _dossierReportProvider.SubSiteCode = subSiteCode;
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
            _dossierReportProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the dossier report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendDossierReport(ReportRequest request)
        {
            var data = Mapper.Map<ReportRequest, ExportDossierOverviewReportEvent>(request);
            _eventProducer.Produce(ExportReportName.DossierOverviewReport, ExportReportRoutingKey.GetKey(ExportReportName.DossierOverviewReport), data);
        }

        /// <summary>
        /// Sends the dossier overview report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendDossierOverviewReport(ReportRequest request)
        {
            if (request != null)
            {
                var companyName = _companyRepository.GetCompanyNameById(request.CompanyId);
                var fileName = Invariant($"{TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode)}: {TextResourceManager.GetResource(TextResourceKeys.DossiersExportFilePrefix, UiCultureCode)} - {CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now)} - {Regex.Replace(companyName, FileRegex.ValidFileName, "", RegexOptions.None, TimeSpan.FromSeconds(60))}");
                var export = _dossierReportProvider.Export(request);
                if (export.Length > 0)
                {
                    Send(request.ExportedBy, export, fileName);
                }
                else
                {
                    Send(request.ExportedBy, fileName);
                }
            }
        }

        /// <summary>
        /// Sends the specified company identifier.
        /// </summary>
        /// <param name="exportedBy">The exported by.</param>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        private void Send(int exportedBy, byte[] reportData, string fileName)
        {
            if (reportData != null && reportData.Length > 0)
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
        }

        /// <summary>
        /// Sends the specified company identifier.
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

        #endregion
    }
}