using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Content;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Mail;
using LI.Data.Repository.Company;
using LI.Data.Repository.Settings;
using LI.Data.Repository.User;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Settings;
using LI.Model.BusinessModel.User;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using ContentType = System.Net.Mime.ContentType;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Pilot user mailing class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IPilotUserMailing" />
    public class PilotUserMailing : BusinessBase, IPilotUserMailing
    {
        #region Member variables

        /// <summary>
        /// The company name
        /// </summary>
        private const string CompanyName = "Company Name";

        /// <summary>
        /// The email
        /// </summary>
        private const string Email = "Email Address";

        /// <summary>
        /// The status
        /// </summary>
        private const string Status = "Email Status";

        /// <summary>
        /// The ok status
        /// </summary>
        private const string OkStatus = "OK";

        /// <summary>
        /// The error status
        /// </summary>
        private const string ErrorStatus = "ERROR";

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The email status report provider
        /// </summary>
        private readonly IEmailStatusReportProvider _emailStatusReportProvider;

        /// <summary>
        /// The batch job provider
        /// </summary>
        private readonly IBatchJobProvider _batchJobProvider;

        /// <summary>
        /// The batch job manager
        /// </summary>
        private readonly IBatchJobManager _batchJobManager;

        /// <summary>
        /// The batch job repository
        /// </summary>
        private readonly IBatchJobRepository _batchJobRepository;

        /// <summary>
        /// The batch job report uploader
        /// </summary>
        private readonly IBatchJobReportUploader _batchJobReportUploader;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="emailStatusReportProvider">The email status report provider.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="batchJobManager">The batch job manager.</param>
        /// <param name="batchJobRepository">The batch job repository.</param>
        /// <param name="batchJobReportUploader">The batch job report uploader.</param>
#pragma warning disable S107 // Methods should not have too many parameters
        public PilotUserMailing(string subSiteCode, IAppUserRepository appUserRepository, IMailManager mailManager, ICompanyRepository companyRepository, IEmailStatusReportProvider emailStatusReportProvider, IBatchJobProvider batchJobProvider, IBatchJobManager batchJobManager, IBatchJobRepository batchJobRepository, IBatchJobReportUploader batchJobReportUploader)
#pragma warning restore S107 // Methods should not have too many parameters
        {
            _appUserRepository = appUserRepository;
            _companyRepository = companyRepository;
            _emailStatusReportProvider = emailStatusReportProvider;
            _mailManager = mailManager;
            _batchJobProvider = batchJobProvider;
            _batchJobManager = batchJobManager;
            _batchJobRepository = batchJobRepository;
            _batchJobReportUploader = batchJobReportUploader;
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
            _emailStatusReportProvider.SubSiteCode = subSiteCode;
            _batchJobProvider.SubSiteCode = subSiteCode;
            _batchJobManager.SubSiteCode = subSiteCode;
            _batchJobReportUploader.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _mailManager.UiCultureCode = uiCultureCode;
            _emailStatusReportProvider.UiCultureCode = uiCultureCode;
            _batchJobProvider.UiCultureCode = uiCultureCode;
            _batchJobManager.UiCultureCode = uiCultureCode;
            _batchJobReportUploader.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the pilot user mailing response.
        /// </summary>
        /// <returns>
        /// Returns Pilot user mailing response
        /// </returns>
        public PilotUserMailingResponse GetPilotUserMailingResponse()
        {
            var pilotUserMailingResponse = new PilotUserMailingResponse();
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.PilotUserMailingService
            };
            batchJobRunData.Id = _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
            if (_batchJobProvider.GetStatus(BatchJobCodes.PilotUserMailingService))
            {
                return Send(batchJobRunData);
            }
            pilotUserMailingResponse.Status = ResponseStatus.BatchJobNotActive;
            batchJobRunData.Status = BatchJobExecutionStatus.Inactive;
            batchJobRunData.EndTime = DateTime.Now;
            _batchJobManager.UpdateBatchJobExecutionDetails(batchJobRunData);
            return pilotUserMailingResponse;
        }

        /// <summary>
        /// Sends this instance.
        /// </summary>
        /// <param name="batchJobRunData">The batch job run data.</param>
        /// <returns>
        /// Returns pilot user mailing response.
        /// </returns>
        private PilotUserMailingResponse Send(BatchJobRunData batchJobRunData)
        {
            _appUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var userEmailData = _appUserRepository.GetEmailsForUserMailing(UserMailingOperation.Pilot);
            var countOk = 0;
            var countError = 0;
            if (userEmailData.HasData())
            {
                using (var emailReport = new DataTable("Report"))
                {
                    emailReport.Locale = CultureInfo.InvariantCulture;
                    emailReport.Columns.Add(CompanyName);
                    emailReport.Columns.Add(Email);
                    emailReport.Columns.Add(Status);
                    var siteNames = userEmailData.Tables[0].AsEnumerable().Select(dr => !string.IsNullOrWhiteSpace(dr.Field<string>("SiteName")) ? dr.Field<string>("SiteName") : string.Empty).Distinct().ToList();
                    if (siteNames.HasItem())
                    {
                        foreach (var siteName in siteNames)
                        {
                            var bccAddresses = GetBccAddresses(siteName, userEmailData, emailReport);
                            SendMail(bccAddresses, emailReport, siteName);
                        }
                    }
                    UpdateIsUserMailSentValueForPilotUserMail(userEmailData);
                    var oks = emailReport.Select("[" + Status + "] = '" + OkStatus + "'");
                    countOk = oks.Length > 0 ? oks.Length : 0;
                    var errors = emailReport.Select("[" + Status + "] = '" + ErrorStatus + "'");
                    countError = errors.Length > 0 ? errors.Length : 0;
                    SendEmailStatusToAdmin(emailReport, countOk, countError, batchJobRunData);
                }
            }
            batchJobRunData.Status = BatchJobExecutionStatus.Success;
            batchJobRunData.EndTime = DateTime.Now;
            _batchJobManager.UpdateBatchJobExecutionDetails(batchJobRunData);
            return new PilotUserMailingResponse
            {
                Status = ResponseStatus.Success,
                SuccessCount = countOk,
                FailureCount = countError
            };
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="bccAddresses">The BCC addresses.</param>
        /// <param name="emailReport">The email report.</param>
        /// <param name="siteName">Name of the site.</param>
        private void SendMail(ICollection<string> bccAddresses, DataTable emailReport, string siteName)
        {
            if (bccAddresses != null && bccAddresses.Count > 0)
            {
                _mailManager.SubSiteCode = siteName;
                _mailManager.TemplateKey = Convert.ToString(Template.UserPilotUserMailing, CultureInfo.InvariantCulture);
                _mailManager.SetTemplate();
                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true,
                    ToEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
                };
                var failedRecipients = new Collection<string>();
                var emailBatches = EmailHelper.SeparateEmailBatches(bccAddresses, ConfigurationParameter.MaximumEmailRecipientLimit);
                if (emailBatches != null)
                {
                    foreach (string emailBatch in emailBatches)
                    {
                        mailData.Bcc = emailBatch;
                        _mailManager.SendMail(mailData, failedRecipients.ToList());
                    }
                }
                GetEmailReportStatusData(emailReport, failedRecipients);
            }
        }

        /// <summary>
        /// Gets the BCC addresses.
        /// </summary>
        /// <param name="siteName">Name of the site.</param>
        /// <param name="userEmailData">The user email data.</param>
        /// <param name="emailReport">The email report.</param>
        /// <returns>
        /// Returns bcc addresses string.
        /// </returns>
        private static ICollection<string> GetBccAddresses(string siteName, DataSet userEmailData, DataTable emailReport)
        {
            var siteWiseUserData = string.IsNullOrWhiteSpace(siteName) ? userEmailData.Tables[0].Select("SiteName is NULL OR SiteName=''") : userEmailData.Tables[0].Select("SiteName='" + siteName + "'");
            var bccAddresses = new List<string>();
            foreach (var userData in siteWiseUserData)
            {
                var email = userData.Field<string>("Email");
                if (!string.IsNullOrWhiteSpace(email))
                {
                    var reportRow = emailReport.NewRow();
                    reportRow[Email] = email;
                    reportRow[CompanyName] = userData["CompanyName"].ToString();
                    reportRow[Status] = OkStatus;
                    bccAddresses.Add(email);
                    emailReport.Rows.Add(reportRow);
                }
            }
            return bccAddresses;
        }

        /// <summary>
        /// Gets the email report status data.
        /// </summary>
        /// <param name="emailReport">The email report.</param>
        /// <param name="failedRecipients">The failed recipients.</param>
        private static void GetEmailReportStatusData(DataTable emailReport, Collection<string> failedRecipients)
        {
            if (failedRecipients.Count > 0)
            {
                for (var i = 0; i <= failedRecipients.Count - 1; i++)
                {
                    if (failedRecipients[i] != null && !string.IsNullOrWhiteSpace(Convert.ToString(failedRecipients[i], CultureInfo.InvariantCulture)))
                    {
                        var emails = emailReport.Select("[" + Email + "] = '" + Convert.ToString(failedRecipients[i], CultureInfo.InvariantCulture).Substring(failedRecipients[i].IndexOf("<", StringComparison.Ordinal) + 1, failedRecipients[i].IndexOf(">", StringComparison.Ordinal) - failedRecipients[i].IndexOf("<", StringComparison.Ordinal) - 1).Replace("'", "''") + "'");
                        if (emails.Length > 0)
                        {
                            emails[0][Status] = ErrorStatus;
                        }
                    }
                }
                emailReport.AcceptChanges();
            }
        }

        /// <summary>
        /// Updates the is user mail sent value for pilot user mail.
        /// </summary>
        /// <param name="userEmailData">The user email data.</param>
        private void UpdateIsUserMailSentValueForPilotUserMail(DataSet userEmailData)
        {
            var companyIds = userEmailData.Tables[0].AsEnumerable().Select(dr => dr.Field<int>("CompanyId")).Distinct().ToList();
            if (companyIds.HasItem())
            {
                _companyRepository.UpdateIsUserMailSentValueForPilotUserMail(companyIds);
            }
        }

        /// <summary>
        /// Sends the email status to admin.
        /// </summary>
        /// <param name="emailReport">The email report.</param>
        /// <param name="countOk">The count ok.</param>
        /// <param name="countError">The count error.</param>
        /// <param name="batchJobRunData">The batch job run data.</param>
        private void SendEmailStatusToAdmin(DataTable emailReport, int countOk, int countError, BatchJobRunData batchJobRunData)
        {
            var batchJobDetails = _batchJobRepository.GetBatchJobDetails(BatchJobCodes.PilotUserMailingService);
            if (batchJobDetails != null && !string.IsNullOrWhiteSpace(batchJobDetails.ToRecipients))
            {
                var attachFileNamePrefix = TextResourceManager.GetResource(TextResourceKeys.PilotUserReportEmailAttachedFilePrefix, UiCultureCode) + "_";
                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InfoFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true,
                    ToEmail = batchJobDetails.ToRecipients,
                    Cc = !string.IsNullOrWhiteSpace(batchJobDetails.CcRecipients) ? batchJobDetails.CcRecipients : null
                };
                var mailSender = new MailSender();
                _mailManager.TemplateText = string.Format(CultureInfo.InvariantCulture, TextResourceManager.GetResource(TextResourceKeys.PilotUserReportEmailBody, UiCultureCode), "<br/><br/>", "<br/><br/>", countOk, "<br/><br/>", countError, "<br/><br/>", mailSender.GetSmtpServerName());
                _mailManager.Subject = TextResourceManager.GetResource(TextResourceKeys.PilotUserReportEmailSubject, UiCultureCode);
                _mailManager.TemplateKey = string.Empty;
                _mailManager.TemplatePlaceholders = null;
                var fileName = attachFileNamePrefix + DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture) + ".xlsx";
                if (emailReport != null && emailReport.Rows.Count > 0)
                {
                    var byteArray = _emailStatusReportProvider.EmailStatusReportFile(emailReport, fileName);
                    using (var stream = new MemoryStream(byteArray))
                    {
                        mailData.MailAttachment.Add(new Attachment(stream, fileName) { ContentType = new ContentType(Core.Common.Constants.ContentType.Excel) });
                        _mailManager.SetTemplate();
                        _mailManager.SendMail(mailData);
                    }
                    var isFileUploaded = UploadReport(byteArray, fileName);
                    if (isFileUploaded)
                    {
                        ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Report has been uploaded on OwnCloud successfully. [FileName] {0}", fileName));
                    }
                    else
                    {
                        ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture, "Unable to upload report on OwnCloud. [FileName] {0}", fileName));
                    }
                    batchJobRunData.FileName = fileName;
                    batchJobRunData.IsFileUploaded = isFileUploaded;
                }
                else
                {
                    _mailManager.SetTemplate();
                    _mailManager.SendMail(mailData);
                }
            }
            else
            {
                ApplicationLogManager.Logger.Warn("To recipients value can not be null in DB");
            }
        }

        /// <summary>
        /// Uploads the report.
        /// </summary>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns the status whether the report has been uploaded or not.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private bool UploadReport(byte[] reportData, string fileName)
        {
            var isFileUploaded = false;
            if (reportData.HasItem())
            {
                var batchReportDetails = new BatchJobReportDetails
                {
                    ReportData = reportData,
                    FileName = fileName,
                    BatchJobCode = BatchJobCodes.PilotUserMailingService
                };
                try
                {
                    isFileUploaded = _batchJobReportUploader.Upload(batchReportDetails);
                }
                catch (Exception ex)
                {
                    ApplicationLogManager.Logger.Error(ex);
                }
            }
            return isFileUploaded;
        }

        #endregion
    }
}
