using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Mail;
using LI.Model.BusinessModel.Mail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;

namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// Mail manager class
    /// </summary>
    public class MailManager : BusinessBase, IMailManager
    {
        #region Member variables

        /// <summary>
        /// The email template
        /// </summary>
        private readonly ITemplate _template;

        /// <summary>
        /// The mail sender
        /// </summary>
        private readonly IMailSender _mailSender;

        /// <summary>
        /// The mail address separator
        /// </summary>
        private const string MailAddressSeparator = ",;";

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MailManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="template">The template.</param>
        /// <param name="mailSender">The mail sender.</param>
        /// <param name="logger">The logger.</param>
        public MailManager(string subSiteCode, ITemplate template, IMailSender mailSender, ILogger logger)
        {
            _template = template;
            _mailSender = mailSender;
            _logger = logger;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the template placeholders.
        /// </summary>
        /// <value>
        /// The template placeholders.
        /// </value>
        public Dictionary<string, string> TemplatePlaceholders { get; set; }

        /// <summary>
        /// Gets or sets the global placeholders.
        /// </summary>
        /// <value>
        /// The global placeholders.
        /// </value>
        public Dictionary<string, string> GlobalPlaceholders { get; set; }

        /// <summary>
        /// Gets or sets the template text.
        /// </summary>
        /// <value>
        /// The template text.
        /// </value>
        public string TemplateText { get; set; }

        /// <summary>
        /// Gets or sets the template key.
        /// </summary>
        /// <value>
        /// The template key.
        /// </value>
        public string TemplateKey { get; set; }

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        public string Subject { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _template.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _template.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sets the template.
        /// </summary>
        public void SetTemplate()
        {
            var mailData = _template.SetTemplate(TemplateKey, TemplatePlaceholders, GlobalPlaceholders);
            if (mailData != null)
            {
                TemplateText = mailData.Item1;
                Subject = mailData.Item2;
            }
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <returns>
        /// Returns true if mail send successfully otherwise false
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "General exception are handle to continue process of sending mail.")]
        public bool SendMail(MailData data)
        {
            var failedRecipients = new List<string>();
            return SendMail(data, failedRecipients);
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="failedRecipients">The failed recipients.</param>
        /// <returns>
        /// Returns true if mail send successfully otherwise false
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "General exception are handle to continue process of sending mail.")]
        public bool SendMail(MailData data, List<string> failedRecipients)
        {
            var isMailSent = true;
            try
            {
                isMailSent = Send(data);
            }
            catch (SmtpFailedRecipientsException ex)
            {
                if (ex.InnerExceptions != null && ex.InnerExceptions.Length > 0)
                {
                    for (var i = 0; i <= ex.InnerExceptions.Length - 1; i++)
                    {
                        if (!string.IsNullOrWhiteSpace(ex.InnerExceptions[i].FailedRecipient))
                        {
                            failedRecipients?.Add(ex.InnerExceptions[i].FailedRecipient);
                        }
                    }
                    LogFail(null, null, null, failedRecipients);
                    LogSuccess(_mailSender.ToAddress, _mailSender.Cc, _mailSender.Bcc, failedRecipients);
                    LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex.ToString());
                    isMailSent = false;
                }
            }
            catch (SmtpFailedRecipientException ex)
            {
                if (!string.IsNullOrWhiteSpace(ex.FailedRecipient))
                {
                    failedRecipients?.Add(ex.FailedRecipient);
                }
                LogFail(null, null, null, failedRecipients);
                LogSuccess(_mailSender.ToAddress, _mailSender.Cc, _mailSender.Bcc, failedRecipients);
                LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex.ToString());
                isMailSent = false;
            }
            catch (Exception ex)
            {
                LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex.ToString());
                LogFail(_mailSender.ToAddress, _mailSender.Cc, _mailSender.Bcc, null);
                isMailSent = false;
            }
            if (isMailSent)
            {
                LogSuccess(_mailSender.ToAddress, _mailSender.Cc, _mailSender.Bcc, null);
            }
            return isMailSent;
        }

        /// <summary>
        /// Converts to mail address.
        /// </summary>
        /// <param name="mailAddress">The mail address.</param>
        /// <param name="splitBy">The split by.</param>
        /// <returns>
        /// Returns Mail address collection
        /// </returns>
        private static MailAddressCollection ConvertToMailAddress(string mailAddress, string splitBy)
        {
            var mailAddresses = new MailAddressCollection();
            if (!string.IsNullOrWhiteSpace(mailAddress))
            {
                foreach (var address in mailAddress.Split(splitBy.ToArray(), StringSplitOptions.RemoveEmptyEntries).Where(x => !string.IsNullOrWhiteSpace(x)))
                {
                    mailAddresses.Add(address.Trim());
                }
            }
            return mailAddresses;
        }

        /// <summary>
        /// Sends the mail with specified data.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <returns>
        /// Returns true if mail successfully sent otherwise false
        /// </returns>
        private bool Send(MailData data)
        {
            if (string.IsNullOrWhiteSpace(Subject) || string.IsNullOrWhiteSpace(TemplateText) || (string.IsNullOrWhiteSpace(data.ToEmail) && string.IsNullOrWhiteSpace(data.Cc) && string.IsNullOrWhiteSpace(data.Bcc)))
            {
                return false;
            }
            _mailSender.Reset();
            _mailSender.FromAddress = !string.IsNullOrWhiteSpace(data.FromName) ? new MailAddress(data.FromEmail, data.FromName) : new MailAddress(data.FromEmail);
            _mailSender.ToAddress.AddRange(ConvertToMailAddress(data.ToEmail, MailAddressSeparator));
            _mailSender.Subject = Subject;
            _mailSender.MessageBody = TemplateText;
            if (!string.IsNullOrWhiteSpace(data.ReplyToEmail))
            {
                _mailSender.ReplyToAddress.AddRange(new MailAddressCollection { !string.IsNullOrWhiteSpace(data.ReplyToName) ? new MailAddress(data.ReplyToEmail, data.ReplyToName) : new MailAddress(data.ReplyToEmail) });
            }
            if (!string.IsNullOrWhiteSpace(data.Cc))
            {
                _mailSender.Cc.AddRange(ConvertToMailAddress(data.Cc, MailAddressSeparator));
            }
            if (!string.IsNullOrWhiteSpace(data.Bcc))
            {
                _mailSender.Bcc.AddRange(ConvertToMailAddress(data.Bcc, MailAddressSeparator));
            }
            _mailSender.IsHtmlBody = data.IsHtmlBody;
            _mailSender.MailAttachment.AddRange(data.MailAttachment);
            _mailSender.Send();
            return true;
        }

        /// <summary>
        /// Logs success email.
        /// </summary>
        /// <param name="to">To.</param>
        /// <param name="cc">The cc.</param>
        /// <param name="bcc">The BCC.</param>
        /// <param name="failedRecipients">The failed recipients.</param>
        private void LogSuccess(MailAddressCollection to, MailAddressCollection cc, MailAddressCollection bcc, List<string> failedRecipients)
        {
            var emailAddresses = new List<string>();
            if (to != null && to.Count > 0)
            {
                emailAddresses.AddRange(to.Select(x => x.Address).ToList());
            }
            if (cc != null && cc.Count > 0)
            {
                emailAddresses.AddRange(cc.Select(x => x.Address).ToList());
            }
            if (bcc != null && bcc.Count > 0)
            {
                emailAddresses.AddRange(bcc.Select(x => x.Address).ToList());
            }
            if (failedRecipients != null && failedRecipients.Count > 0)
            {
                emailAddresses = emailAddresses.Except(failedRecipients).ToList();
            }
            var logData = new SecurityLog
            {
                EventId = EventType.EmailSent,
                Timestamp = DateTime.Now,
                EmailTemplate = TemplateKey
            };
            logData.EmailAddresses.AddRange(emailAddresses);
            _logger.LogSecurity(logData);
        }

        /// <summary>
        /// Logs fail email.
        /// </summary>
        /// <param name="to">To.</param>
        /// <param name="cc">The cc.</param>
        /// <param name="bcc">The BCC.</param>
        /// <param name="failedRecipients">The failed recipients.</param>
        private void LogFail(MailAddressCollection to, MailAddressCollection cc, MailAddressCollection bcc, List<string> failedRecipients)
        {
            var emailAddresses = new List<string>();
            if (failedRecipients != null && failedRecipients.Count > 0)
            {
                emailAddresses.AddRange(failedRecipients);
            }
            else
            {
                if (to != null && to.Count > 0)
                {
                    emailAddresses.AddRange(to.Select(x => x.Address).ToList());
                }
                if (cc != null && cc.Count > 0)
                {
                    emailAddresses.AddRange(cc.Select(x => x.Address).ToList());
                }
                if (bcc != null && bcc.Count > 0)
                {
                    emailAddresses.AddRange(bcc.Select(x => x.Address).ToList());
                }
            }
            var logData = new SecurityLog
            {
                EventId = EventType.EmailDeliveryFailure,
                Timestamp = DateTime.Now,
                EmailTemplate = TemplateKey
            };
            logData.EmailAddresses.AddRange(emailAddresses);
            _logger.LogSecurity(logData);
        }
    }
    #endregion
}