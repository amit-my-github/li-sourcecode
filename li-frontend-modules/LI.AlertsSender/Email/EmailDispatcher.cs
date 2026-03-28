using LI.AlertsSender.Common;
using LI.AlertsSender.Log;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Mail;
using StructureMap;
using System.Collections.Generic;
using System.Linq;

namespace LI.AlertsSender.Email
{
    /// <summary>
    /// Email dispatcher class
    /// </summary>
    public class EmailDispatcher : IEmailDispatcher
    {
        #region Member variables

        /// <summary>
        /// The _logger
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// The mail manager
        /// </summary>
        private IMailManager _mailManager;

        /// <summary>
        /// The template
        /// </summary>
        private ITemplate _template;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the logger.
        /// </summary>
        /// <value>
        /// The logger.
        /// </value>
        public ILogger Logger
        {
            get { return _logger ?? (_logger = ObjectFactory.GetInstance<ILogger>()); }
            set { _logger = value; }
        }

        /// <summary>
        /// Gets or sets the mail manager.
        /// </summary>
        /// <value>
        /// The mail manager.
        /// </value>
        public IMailManager MailManager
        {
            get { return _mailManager ?? (_mailManager = ObjectFactory.GetInstance<IMailManager>()); }
            set { _mailManager = value; }
        }

        /// <summary>
        /// Gets or sets the template.
        /// </summary>
        /// <value>
        /// The template.
        /// </value>
        public ITemplate Template
        {
            get { return _template ?? (_template = ObjectFactory.GetInstance<ITemplate>()); }
            set { _template = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Dispatches the mail.
        /// </summary>
        /// <param name="toEmail">To email.</param>
        /// <param name="ccEmail">The cc email.</param>
        /// <param name="bccEmail">The BCC email.</param>
        /// <param name="subject">The subject.</param>
        /// <param name="extraLogInfo">The extra log information.</param>
        /// <param name="siteCode">The site code.</param>
        /// <param name="templatePlaceholders">The template place holders</param>
        /// <param name="templateKey">The template key.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns whether mail delivered or not
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSender.Log.LogData.set_Message(System.String)")]
        public bool DispatchMail(string toEmail, string ccEmail, string bccEmail, string subject, string extraLogInfo, string siteCode, Dictionary<string, string> templatePlaceholders, string templateKey, string cultureCode)
        {
            if (string.IsNullOrWhiteSpace(toEmail) && string.IsNullOrWhiteSpace(ccEmail) && string.IsNullOrWhiteSpace(bccEmail))
            {
                //Due to University optional email changes, there may be a chance to have blank email address
                Logger.Warning(new LogData { OtherDetails = MessageConstants.NoEmailAddressExists });
                return false;
            }
            MailManager.SubSiteCode = siteCode;
            Template.SubSiteCode = siteCode;
            Template.UiCultureCode = cultureCode;
            MailManager.UiCultureCode = cultureCode;
            MailManager.TemplateKey = templateKey;
            MailManager.TemplatePlaceholders = templatePlaceholders;
            MailManager.GlobalPlaceholders = GetGlobalPlaceholder(siteCode);
            MailManager.SetTemplate();
            MailManager.Subject = subject;
            var fromEmailName = GetSubSiteNameByCode(siteCode);
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, siteCode),
                IsHtmlBody = true,
                ToEmail = toEmail,
                Cc = ccEmail,
                Bcc = bccEmail,
                FromName = fromEmailName
            };
            if (_mailManager.SendMail(mailData))
            {
                Logger.Info(new LogData { Message = @"Mail sent.", UserEmailAddress = toEmail + (!string.IsNullOrWhiteSpace(ccEmail) ? "," + ccEmail : string.Empty), OtherDetails = extraLogInfo });
                return true;
            }
            else
            {
                Logger.Error(new LogData { Message = MessageConstants.ErrorInSendingEmail, UserEmailAddress = toEmail + (!string.IsNullOrWhiteSpace(ccEmail) ? "," + ccEmail : string.Empty), OtherDetails = extraLogInfo });
                return false;
            }
        }

        /// <summary>
        /// Gets the sub site name by code.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns sub site name
        /// </returns>
        private static string GetSubSiteNameByCode(string subSiteCode)
        {
            return GlobalSetting.SubSites.HasItem() ? GlobalSetting.SubSites.Where(x => x.Code == subSiteCode).Select(x => x.Name).FirstOrDefault() : string.Empty;
        }

        /// <summary>
        /// Gets the global placeholder.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns the global placeholder.
        /// </returns>
        private static Dictionary<string, string> GetGlobalPlaceholder(string subSiteCode)
        {
            return new Dictionary<string, string>
            {
                {
                    Core.Common.Constants.Placeholder.GlobalBasicImagePath,
                    ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, subSiteCode).Trim().TrimEnd("/".ToCharArray()) + AlertsSenderConfiguration.BasicImagePath
                }
            };
        }

        #endregion
    }
}