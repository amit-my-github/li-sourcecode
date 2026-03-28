using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Mail;
using System.Collections.Generic;
using Placeholder = LI.Core.Common.Constants.Placeholder;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.Helpdesk
{
    /// <summary>
    /// Feedback Receiver class.
    /// </summary>
    public class FeedbackReceiver : BusinessBase, IFeedbackReceiver
    {
        #region Member variables

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        #endregion

        #region Constructors and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FeedbackReceiver" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="mailManager">The mail manager.</param>
        public FeedbackReceiver(string subSiteCode, ICompanyRepository companyRepository, ISubSiteInformation subSiteInformation, IMailManager mailManager)
        {
            _companyRepository = companyRepository;
            _subSiteInformation = subSiteInformation;
            _mailManager = mailManager;
            SubSiteCode = subSiteCode;

        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code change.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _mailManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _mailManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the feedback.
        /// </summary>
        /// <param name="feedbackData">The feedback data.</param>
        public void SendFeedback(Feedback feedbackData)
        {
            if (feedbackData != null)
            {
                var siteCode = _subSiteInformation.GetSiteByCode(SubSiteCode).Code;
                var mailData = new MailData
                {
                    ToEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FeedbackEmailSendTo, siteCode),
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, siteCode),
                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, siteCode),
                    IsHtmlBody = true,
                    ReplyToName = string.Empty,
                    Cc = string.Empty,
                    Bcc = string.Empty,
                    ReplyToEmail = string.Empty
                };
                var helpDeskEnabled = false;
                var simpleTextEmailEnabled = false;
                if (feedbackData.CompanyId.HasValue)
                {
                    var companySettings = _companyRepository.GetCompanySettings(feedbackData.CompanyId.Value);
                    if (companySettings?.IsHelpdesk != null && companySettings.IsHelpdesk.Value)
                    {
                        mailData.ToEmail = companySettings.HelpdeskEmail;
                        if (!string.IsNullOrWhiteSpace(companySettings.FeedbackText))
                        {
                            helpDeskEnabled = true;
                        }
                        if (companySettings.SendNonHtmlHelpdeskEmail)
                        {
                            simpleTextEmailEnabled = true;
                        }
                    }
                }
                var templatePlaceholder = new Dictionary<string, string>
                {
                    {Placeholder.Name, feedbackData.Name},
                    {Placeholder.EmailAddress, feedbackData.Email},
                    {Placeholder.SubjectText, feedbackData.Subject},
                    {Placeholder.MessageText, feedbackData.Message},
                    {Placeholder.FeedbackType, feedbackData.FeedbackType}
                };
                _mailManager.GlobalPlaceholders = feedbackData.EmailTemplateData?.GlobalPlaceholders;
                _mailManager.TemplatePlaceholders = templatePlaceholder;
                if (simpleTextEmailEnabled)
                {
                    _mailManager.TemplateKey = Template.InfoFeedbackHelpDeskNonHtml;
                    mailData.FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InfoFromEmailAddress, siteCode);
                }
                else
                {
                    _mailManager.TemplateKey = Template.InfoFeedbackLi;
                }
                mailData.ReplyToEmail = feedbackData.Email;
                mailData.ReplyToName = feedbackData.Name;
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
                if (helpDeskEnabled)
                {
                    _mailManager.TemplateKey = Template.InfoFeedbackHelpdesk;
                }
                else
                {
                    _mailManager.TemplateKey = Template.InfoFeedbackUser;
                    mailData.FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InfoFromEmailAddress, siteCode);
                }
                mailData.ToEmail = feedbackData.Email;
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
        }
        #endregion
    }
}
