using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Core;
using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Producers;
using LI.Core.Common.Constants;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.UserSatisfactionScore;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Mail;

namespace LI.BusinessLayer.Report.UserSatisfactionScore
{
    /// <summary>
    /// User satisfaction score report sender class
    /// </summary>
    public class UserSatisfactionScoreReportSender : BusinessBase, IUserSatisfactionScoreReportSender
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
        /// The user satisfaction score report data provider
        /// </summary>
        private readonly IUserSatisfactionScoreReportDataProvider _userSatisfactionScoreReportDataProvider;

        /// <summary>
        /// The excel generator
        /// </summary>
        private readonly IExcelGenerator _excelGenerator;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserSatisfactionScoreReportSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="eventProducer">The event producer.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="userSatisfactionScoreReportDataProvider">The user satisfaction score report data provider.</param>
        /// <param name="excelGenerator">The excel generator.</param>
        public UserSatisfactionScoreReportSender(string subSiteCode, IEventProducer eventProducer, IMailManager mailManager, IAppUserRepository appUserRepository, IUserSatisfactionScoreReportDataProvider userSatisfactionScoreReportDataProvider, IExcelGenerator excelGenerator)
        {
            _eventProducer = eventProducer;
            _mailManager = mailManager;
            _appUserRepository = appUserRepository;
            _userSatisfactionScoreReportDataProvider = userSatisfactionScoreReportDataProvider;
            _excelGenerator = excelGenerator;
            SubSiteCode= subSiteCode;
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
            _userSatisfactionScoreReportDataProvider.SubSiteCode = subSiteCode;
            _excelGenerator.SubSiteCode = subSiteCode;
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
            _userSatisfactionScoreReportDataProvider.UiCultureCode = uiCultureCode;
            _excelGenerator.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Exports the specified user satisfaction score report request.
        /// </summary>
        /// <param name="userSatisfactionScoreReportRequest">The user satisfaction score report request.</param>
        public void ExportUserSatisfactionScoreReport(UserSatisfactionScoreReportRequest userSatisfactionScoreReportRequest)
        {
            var data = Mapper.Map<UserSatisfactionScoreReportRequest, ExportUserSatisfactionScoreReportEvent>(userSatisfactionScoreReportRequest);
            _eventProducer.Produce(ExportReportName.UserSatisfactionScoreReport, ExportReportRoutingKey.GetKey(ExportReportName.UserSatisfactionScoreReport), data);
        }

        /// <summary>
        /// Sends the specified user satisfaction score report request.
        /// </summary>
        /// <param name="userSatisfactionScoreReportRequest">The user satisfaction score report request.</param>
        public void Send(UserSatisfactionScoreReportRequest userSatisfactionScoreReportRequest)
        {
            if(userSatisfactionScoreReportRequest != null)
            {
                var data = _userSatisfactionScoreReportDataProvider.GetChartData(userSatisfactionScoreReportRequest);
                var reportData = _excelGenerator.GetReportData(userSatisfactionScoreReportRequest, data);
                SendMail(userSatisfactionScoreReportRequest.UserId, reportData, string.Format(CultureInfo.InvariantCulture, "{0}: {1} - {2}", TextResourceManager.GetResource(TextResourceKeys.ReportExport, UiCultureCode), TextResourceManager.GetResource(TextResourceKeys.UserSatisfactionScoreReportTitle, UiCultureCode), DateTime.Now.ToString(DateFormat.YearMonthDayHourMinuteWithSpace, CultureInfo.InvariantCulture)));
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

        #endregion
    }
}
