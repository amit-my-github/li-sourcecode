using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Content;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Model.BusinessModel.Mail;
using System.IO;
using System.Net.Mail;
using ContentType = System.Net.Mime.ContentType;

namespace LI.BusinessLayer.Company.Cleanup
{
    /// <summary>
    /// Company notification mail management class
    /// </summary>
    public class CleanupNotification : BusinessBase, ICleanupNotification
    {
        #region Member variables

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The template
        /// </summary>
        private readonly ITemplate _template;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NewsNotificationMail" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="template">The template.</param>
        public CleanupNotification(string subSiteCode, IMailManager mailManager, ITemplate template)
        {
            _mailManager = mailManager;
            _template = template;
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
        }

        /// <summary>
        /// Sends the company cleanup notification.
        /// </summary>
        /// <param name="report">The report.</param>
        /// <param name="mode">The mode.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="batchJobDetails">The batch job details.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public bool SendCompanyCleanupNotification(byte[] report, string mode, string fileName, BatchJob batchJobDetails)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InfoFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = batchJobDetails.ToRecipients
            };
            if (!string.IsNullOrWhiteSpace(batchJobDetails.CcRecipients))
            {
                mailData.Cc = batchJobDetails.CcRecipients;
            }
            _mailManager.TemplateText = EmailNotification.HeaderName + "<br/><br/>" + EmailNotification.Details + "<br/><br/>" + EmailNotification.Thanks;
            _mailManager.Subject = EmailNotification.Subject + " - " + mode + " " + CleanupConstants.Mode;
            _mailManager.TemplateKey = string.Empty;
            _mailManager.TemplatePlaceholders = null;

            using (var stream = new MemoryStream(report))
            {
                mailData.MailAttachment.Add(new Attachment(stream, fileName) { ContentType = new ContentType(Core.Common.Constants.ContentType.Excel) });
                _mailManager.SetTemplate();
                return _mailManager.SendMail(mailData);
            }
        }

        #endregion
    }
}
