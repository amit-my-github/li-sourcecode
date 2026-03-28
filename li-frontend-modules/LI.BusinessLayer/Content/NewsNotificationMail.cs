using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Communication;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Mail;
using LI.Data.Repository.Content;
using LI.Data.Repository.User;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Mail;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using ContentType = System.Net.Mime.ContentType;
using Placeholder = LI.Core.Common.Constants.Placeholder;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// News notification mail management class
    /// </summary>
    public class NewsNotificationMail : BusinessBase, INewsNotificationMail
    {
        #region Member variables

        /// <summary>
        /// The news repository
        /// </summary>
        private readonly INewsRepository _newsRepository;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The template
        /// </summary>
        private readonly ITemplate _template;

        /// <summary>
        /// The email status report provider
        /// </summary>
        private readonly IEmailStatusReportProvider _emailStatusReportProvider;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The notification manager
        /// </summary>
        private readonly INotificationManager _notificationManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NewsNotificationMail" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="newsRepository">The news repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="template">The template.</param>
        /// <param name="emailStatusReportProvider">The email status report provider.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="notificationManager">The notification manager.</param>
#pragma warning disable S107 // Methods should not have too many parameters
        public NewsNotificationMail(string subSiteCode, INewsRepository newsRepository, ISubSiteInformation subSiteInformation, IMailManager mailManager, ITemplate template, IEmailStatusReportProvider emailStatusReportProvider, IAppUserRepository appUserRepository, INotificationManager notificationManager)
#pragma warning restore S107 // Methods should not have too many parameters
        {
            _newsRepository = newsRepository;
            _subSiteInformation = subSiteInformation;
            _mailManager = mailManager;
            _template = template;
            _emailStatusReportProvider = emailStatusReportProvider;
            _appUserRepository = appUserRepository;
            _notificationManager = notificationManager;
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
            _mailManager.SubSiteCode = subSiteCode;
            _template.SubSiteCode = subSiteCode;
            _emailStatusReportProvider.SubSiteCode = subSiteCode;
            _notificationManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _mailManager.UiCultureCode = uiCultureCode;
            _template.UiCultureCode = uiCultureCode;
            _emailStatusReportProvider.UiCultureCode = uiCultureCode;
            _notificationManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the notification email.
        /// </summary>
        /// <param name="news">The news.</param>
        /// <returns>
        /// Boolean to indicate status of operation
        /// </returns>
        public bool SendNotificationEmail(News news)
        {
            if (news == null)
            {
                return false;
            }
            _newsRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var newsData = Mapper.Map<News, LI.Data.Entity.News>(news);
            var userEmails = _newsRepository.GetUserListForInternalNewsEmail(newsData, news.SelectedRoles, news.SelectedAccessCodes, news.SelectedCustomerSegments, news.SelectedLanguageCodes);
            var failedRecipients = new List<string>();
            var reportInternalNewsTable = new DataTable("Report") { Locale = CultureInfo.InvariantCulture };
            reportInternalNewsTable.Columns.Add("UserId", typeof(int));
            reportInternalNewsTable.Columns.Add("Company");
            reportInternalNewsTable.Columns.Add("Email");
            reportInternalNewsTable.Columns.Add("Status");
            var isSuccess = true;
            if (userEmails != null && userEmails.Tables.Count > 0 && userEmails.Tables[0].Rows.Count > 0)
            {
                isSuccess = news.SubSiteId.HasValue ? SendMailWithSubSiteIdValue(news, userEmails, reportInternalNewsTable, failedRecipients) : SendMailWithoutSubSiteIdValue(news, userEmails, reportInternalNewsTable, failedRecipients);
                var drOk = reportInternalNewsTable.Select("Status='OK'");
                var drError = reportInternalNewsTable.Select("Status='ERROR'");
                reportInternalNewsTable.Columns["UserId"].ColumnName = "UserId";
                reportInternalNewsTable.Columns["Company"].ColumnName = "Company name";
                reportInternalNewsTable.Columns["Email"].ColumnName = "Email address";
                reportInternalNewsTable.Columns["Status"].ColumnName = "Email status";
                SendEmailStatusToAdmin(reportInternalNewsTable, drOk.Length > 0 ? drOk.Length : 0, drError.Length > 0 ? drError.Length : 0);
                SendNotification(reportInternalNewsTable, news.Id ?? 0);
            }
            return isSuccess;
        }

        /// <summary>
        /// Sends the mail without sub site identifier value.
        /// </summary>
        /// <param name="news">The news.</param>
        /// <param name="userEmails">The user emails.</param>
        /// <param name="reportInternalNewsTable">The report internal news table.</param>
        /// <param name="failedRecipients">The failed recipient.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        private bool SendMailWithoutSubSiteIdValue(News news, DataSet userEmails, DataTable reportInternalNewsTable, List<string> failedRecipients)
        {
            var siteCodes = userEmails.Tables[0].AsEnumerable().Select(dr => dr.Field<string>("sitename")).Distinct().ToList();
            var isSuccess = true;
            if (siteCodes.Count > 0)
            {
                foreach (var siteCode in siteCodes)
                {
                    var newSiteCode = siteCode;
                    var usersData = string.IsNullOrWhiteSpace(newSiteCode) ? userEmails.Tables[0].Select("sitename is NULL OR sitename=''") : userEmails.Tables[0].Select("sitename='" + newSiteCode + "'");
                    var bccValue = GetBccValue(usersData, reportInternalNewsTable);
                    if (bccValue != null && bccValue.Count > 0)
                    {
                        var templatePlaceHolders = new Dictionary<string, string> { { Placeholder.NewsSubject, news.Header }, { Placeholder.NewsContent, news.Content }, { Placeholder.NewsEmail, _appUserRepository.GetEmailByUserId(Convert.ToInt32(news.LoggedInUserId, CultureInfo.InvariantCulture)) } };
                        if (string.IsNullOrWhiteSpace(newSiteCode))
                        {
                            newSiteCode = _subSiteInformation.GetDefaultSite().Code;
                        }
                        _mailManager.SubSiteCode = newSiteCode;
                        _template.SubSiteCode = newSiteCode;
                        _mailManager.TemplateKey = _mailManager.TemplateKey = news.CompanyId > 0 ? Convert.ToString(Template.NewsCompanyAdminInternalNewsDetails, CultureInfo.InvariantCulture) : Convert.ToString(Template.NewsInternalNewsDetails, CultureInfo.InvariantCulture);
                        _mailManager.TemplatePlaceholders = templatePlaceHolders;
                        _mailManager.SetTemplate();
                        isSuccess = SendMail(failedRecipients, isSuccess, bccValue);
                        GetReportInternalNewsData(reportInternalNewsTable, failedRecipients);
                    }
                }
            }
            return isSuccess;
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="failedRecipients">The failed recipients.</param>
        /// <param name="isSuccess">if set to <c>true</c> [is success].</param>
        /// <param name="bccValue">The BCC value.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        private bool SendMail(List<string> failedRecipients, bool isSuccess, ICollection<string> bccValue)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            var emailBatches = EmailHelper.SeparateEmailBatches(bccValue, ConfigurationParameter.MaximumEmailRecipientLimit);
            if (emailBatches != null && emailBatches.Count > 0)
            {
                foreach (var emailBatch in emailBatches)
                {
                    mailData.Bcc = emailBatch;
                    isSuccess = _mailManager.SendMail(mailData, failedRecipients);
                }
            }
            return isSuccess;
        }

        /// <summary>
        /// Sends the mail with sub site identifier value.
        /// </summary>
        /// <param name="news">The news.</param>
        /// <param name="userEmails">The user emails.</param>
        /// <param name="reportInternalNewsTable">The report internal news table.</param>
        /// <param name="failedRecipients">The failed recipients.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        private bool SendMailWithSubSiteIdValue(News news, DataSet userEmails, DataTable reportInternalNewsTable, List<string> failedRecipients)
        {
            var isSuccess = true;
            var dataRows = userEmails.Tables[0].Select();
            var bccValue = GetBccValue(dataRows, reportInternalNewsTable);
            if (bccValue != null && bccValue.Count > 0)
            {
                var templatePlaceHolders = new Dictionary<string, string> { { Placeholder.NewsSubject, news.Header }, { Placeholder.NewsContent, news.Content }, { Placeholder.NewsEmail, _appUserRepository.GetEmailByUserId(Convert.ToInt32(news.LoggedInUserId, CultureInfo.InvariantCulture)) } };
                string siteCode = _subSiteInformation.GetSiteById(Convert.ToInt32(news.SubSiteId, CultureInfo.InvariantCulture)).Code;
                if (string.IsNullOrWhiteSpace(siteCode))
                {
                    siteCode = _subSiteInformation.GetDefaultSite().Code;
                }
                _mailManager.SubSiteCode = siteCode;
                _template.SubSiteCode = siteCode;
                _mailManager.TemplateKey = news.CompanyId > 0 ? Convert.ToString(Template.NewsCompanyAdminInternalNewsDetails, CultureInfo.InvariantCulture) : Convert.ToString(Template.NewsInternalNewsDetails, CultureInfo.InvariantCulture);
                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true,
                    ToEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
                };
                _mailManager.TemplatePlaceholders = templatePlaceHolders;
                _mailManager.SetTemplate();
                var emailBatches = EmailHelper.SeparateEmailBatches(bccValue, ConfigurationParameter.MaximumEmailRecipientLimit);
                if (emailBatches != null && emailBatches.Count > 0)
                {
                    foreach (var emailBatch in emailBatches)
                    {
                        mailData.Bcc = emailBatch;
                        isSuccess = _mailManager.SendMail(mailData, failedRecipients);
                    }
                }
                GetReportInternalNewsData(reportInternalNewsTable, failedRecipients);
            }
            return isSuccess;
        }

        /// <summary>
        /// Gets the BCC value.
        /// </summary>
        /// <param name="dataRows">The data rows.</param>
        /// <param name="reportInternalNewsTable">The report internal news table.</param>
        /// <returns>Returns bcc string.</returns>
        private static ICollection<string> GetBccValue(IEnumerable<DataRow> dataRows, DataTable reportInternalNewsTable)
        {
            var bccValue = new List<string>();
            foreach (var dr in dataRows)
            {
                var drRow = reportInternalNewsTable.NewRow();
                drRow["UserId"] = dr.Field<int>("UserID");
                if (!string.IsNullOrWhiteSpace(dr.Field<string>("Name")))
                {
                    drRow["Company"] = Convert.ToString(dr.Field<string>("Name"), CultureInfo.InvariantCulture);
                }
                if (!string.IsNullOrWhiteSpace(dr.Field<string>("Email")))
                {
                    var email = dr["Email"].ToString().Trim();
                    bccValue.Add(email);
                    drRow["Email"] = email;
                }
                if (!string.IsNullOrWhiteSpace(dr.Field<string>("Name")) && !string.IsNullOrWhiteSpace(dr.Field<string>("Email")))
                {
                    drRow["Status"] = "OK";
                    reportInternalNewsTable.Rows.Add(drRow);
                }
            }
            return bccValue;
        }

        /// <summary>
        /// Gets the report internal news data.
        /// </summary>
        /// <param name="reportInternalNewsTable">The report internal news table.</param>
        /// <param name="failedRecipients">The failed recipient.</param>
        private static void GetReportInternalNewsData(DataTable reportInternalNewsTable, List<string> failedRecipients)
        {
            if (failedRecipients.Count > 0)
            {
                for (var i = 0; i <= failedRecipients.Count - 1; i++)
                {
                    if (failedRecipients[i] != null && !string.IsNullOrWhiteSpace(Convert.ToString(failedRecipients[i], CultureInfo.InvariantCulture)))
                    {
                        DataRow[] drEmail = reportInternalNewsTable.Select("Email='" + Convert.ToString(failedRecipients[i], CultureInfo.InvariantCulture).Substring(failedRecipients[i].IndexOf("<", StringComparison.Ordinal) + 1, failedRecipients[i].IndexOf(">", StringComparison.Ordinal) - failedRecipients[i].IndexOf("<", StringComparison.Ordinal) - 1).Replace("'", "''") + "'");
                        if (drEmail.Length > 0)
                        {
                            drEmail[0]["Status"] = "ERROR";
                        }
                    }
                }
                reportInternalNewsTable.AcceptChanges();
            }
        }

        /// <summary>
        /// Sends the email status to admin.
        /// </summary>
        /// <param name="emailReport">The email report.</param>
        /// <param name="countOk">The count ok.</param>
        /// <param name="countError">The count error.</param>
        private void SendEmailStatusToAdmin(DataTable emailReport, int countOk, int countError)
        {
            var attachFileNamePrefix = TextResourceManager.GetResource(TextResourceKeys.NewsNotificationMailAttachedFilePrefix, UiCultureCode) + "_";
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InfoFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AdminOperationReportToEmailAddress, SubSiteCode),
            };
            var mailSender = new MailSender();
            _mailManager.TemplateText = string.Format(CultureInfo.InvariantCulture, TextResourceManager.GetResource(TextResourceKeys.NewsNotificationMailBody, UiCultureCode), "<br/><br/>", "<br/><br/>", countOk, "<br/><br/>", countError, "<br/><br/>", mailSender.GetSmtpServerName());
            _mailManager.Subject = TextResourceManager.GetResource(TextResourceKeys.NewsNotificationMailSubject, UiCultureCode);
            _mailManager.TemplateKey = string.Empty;
            _mailManager.TemplatePlaceholders = null;
            if (emailReport != null && emailReport.Rows.Count > 0)
            {
                var fileName = attachFileNamePrefix + DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture) + ".xlsx";
                var byteArray = _emailStatusReportProvider.EmailStatusReportFile(emailReport, fileName);
                using (var stream = new MemoryStream(byteArray))
                {
                    mailData.MailAttachment.Add(new Attachment(stream, fileName) { ContentType = new ContentType(Core.Common.Constants.ContentType.Excel) });
                    _mailManager.SetTemplate();
                    _mailManager.SendMail(mailData);
                }
            }
            else
            {
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Sends the notification.
        /// </summary>
        /// <param name="newsReport">The news report.</param>
        /// <param name="newsId">The news identifier.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private void SendNotification(DataTable newsReport, int newsId)
        {
            try
            {
                if (newsReport != null && newsReport.Rows.Count > 0)
                {
                    var userIds = newsReport.AsEnumerable().Where(dr => dr.Field<int>("UserId") > 0).Select(dr => dr.Field<int>("UserId")).ToList();
                    _notificationManager.AddNewsNotification(userIds);
                }
            }
            catch (Exception exception)
            {
                ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "Error {0} occurred while sending notification for NewsId : {1}", exception.Message, newsId));
            }
        }

        #endregion
    }
}