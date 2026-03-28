using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Mail;
using LI.Resources.Localization;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Placeholder = LI.Core.Common.Constants.Placeholder;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert notification sender class.
    /// </summary>
    public class AlertNotificationSender : BusinessBase, IAlertNotificationSender
    {
        #region Member variables

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The shared alert repository
        /// </summary>
        private readonly ISharedAlertRepository _sharedAlertRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertNotificationSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="sharedAlertRepository">The shared alert repository.</param>
        public AlertNotificationSender(string subSiteCode, IMailManager mailManager, IAlertRepository alertRepository, ISharedAlertRepository sharedAlertRepository)
        {
            _alertRepository = alertRepository;
            _sharedAlertRepository = sharedAlertRepository;
            _mailManager = mailManager;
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
        /// Mails to shared users.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        public void MailToSharedUsers(int alertId)
        {
            if (alertId > 0)
            {
                var ownerInformation = _alertRepository.GetAlertOwnerInformation(alertId);
                if (ownerInformation != null)
                {
                    var alertNotification = new AlertNotificationDetail { AlertName = _alertRepository.GetAlertNameById(alertId), OwnerEmail = ownerInformation.Email, OwnerName = ownerInformation.FullName };
                    alertNotification.SharedUsers.AddRange(_sharedAlertRepository.GetAlertSharedUserEmails(alertId));
                    var mail = new MailData { FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode), FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode), ReplyToEmail = alertNotification.OwnerEmail, ReplyToName = string.Empty, IsHtmlBody = true };
                    var templatePlaceholder = new Dictionary<string, string> { { Placeholder.OwnerName, alertNotification.OwnerName }, { Placeholder.AlertName, alertNotification.AlertName } };
                    _mailManager.TemplatePlaceholders = templatePlaceholder;
                    _mailManager.TemplateKey = Template.AlertOwnerDeleteAlertAndShareAccess;
                    _mailManager.SetTemplate();
                    foreach (var sharedUser in alertNotification.SharedUsers)
                    {
                        mail.ToEmail = sharedUser;
                        _mailManager.SendMail(mail);
                    }
                }
            }
        }

        /// <summary>
        /// Sends the sharing removed notification email.
        /// </summary>
        /// <param name="removedNotificationEmailInfo">The removed notification email information.</param>
        /// <param name="emailAddress">The email address.</param>
        public void SendSharingRemovedNotificationEmail(SendSharingRemovedNotificationEmail removedNotificationEmailInfo, string emailAddress)
        {
            if (removedNotificationEmailInfo != null)
            {
                var mail = new MailData { FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode), FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode), ReplyToEmail = emailAddress, ReplyToName = string.Empty, IsHtmlBody = true };
                if (removedNotificationEmailInfo.RemoveShareEmails != null && removedNotificationEmailInfo.RemoveShareEmails.HasItem())
                {
                    var removeAccessUserEmail = removedNotificationEmailInfo.RemoveShareEmails.Select(itm => itm.ToString(CultureInfo.InvariantCulture)).Distinct().ToList();
                    _mailManager.GlobalPlaceholders = removedNotificationEmailInfo.GlobalPlaceholders;
                    _mailManager.TemplatePlaceholders = removedNotificationEmailInfo.TemplatePlaceholders;
                    _mailManager.TemplateKey = removedNotificationEmailInfo.TemplateKey;
                    _mailManager.SetTemplate();
                    foreach (var emailItem in removeAccessUserEmail)
                    {
                        mail.ToEmail = emailItem;
                        _mailManager.SendMail(mail);
                    }
                }
            }
        }

        /// <summary>
        /// Sends the sharing assigned notification email.
        /// </summary>
        /// <param name="assignedNotificationEmailInfo">The send sharing assigned notification email.</param>
        /// <param name="email">The email.</param>
        public void SendSharingAssignedNotificationEmail(SendSharingAssignedNotificationEmail assignedNotificationEmailInfo, string email)
        {
            var mail = new MailData { FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode), FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode), ReplyToEmail = email, ReplyToName = string.Empty, IsHtmlBody = true };
            if (assignedNotificationEmailInfo != null && assignedNotificationEmailInfo.ReadAccessMailingList.HasItem())
            {
                Dictionary<string, string> templatePlaceholder = assignedNotificationEmailInfo.TemplatePlaceholders;
                if (assignedNotificationEmailInfo.TemplatePlaceholders.ContainsKey(Placeholder.AccessRights))
                {
                    assignedNotificationEmailInfo.TemplatePlaceholders.Remove(Placeholder.AccessRights);
                }
                templatePlaceholder.Add(Placeholder.AccessRights, TextResourceManager.GetResource(TextResourceKeys.AccessRightRead, UiCultureCode));
                var accessAccessUserEmail = assignedNotificationEmailInfo.ReadAccessMailingList.Select(itm => itm.ToString(CultureInfo.InvariantCulture)).Distinct().ToList();
                _mailManager.GlobalPlaceholders = assignedNotificationEmailInfo.GlobalPlaceholders;
                _mailManager.TemplatePlaceholders = templatePlaceholder;
                _mailManager.TemplateKey = assignedNotificationEmailInfo.TemplateKey;
                _mailManager.SetTemplate();
                foreach (var emailItem in accessAccessUserEmail)
                {
                    mail.ToEmail = emailItem;
                    _mailManager.SendMail(mail);
                }
            }

            if (assignedNotificationEmailInfo != null && assignedNotificationEmailInfo.WriteAccessMailingList.HasItem())
            {
                Dictionary<string, string> templatePlaceholder = assignedNotificationEmailInfo.TemplatePlaceholders;
                if (assignedNotificationEmailInfo.TemplatePlaceholders.ContainsKey(Placeholder.AccessRights))
                {
                    assignedNotificationEmailInfo.TemplatePlaceholders.Remove(Placeholder.AccessRights);
                }
                templatePlaceholder.Add(Placeholder.AccessRights, TextResourceManager.GetResource(TextResourceKeys.AccessRightChange, UiCultureCode));
                var accessAccessUserEmail = assignedNotificationEmailInfo.WriteAccessMailingList.Select(itm => itm.ToString(CultureInfo.InvariantCulture)).Distinct().ToList();
                _mailManager.GlobalPlaceholders = assignedNotificationEmailInfo.GlobalPlaceholders;
                _mailManager.TemplatePlaceholders = templatePlaceholder;
                _mailManager.TemplateKey = assignedNotificationEmailInfo.TemplateKey;
                _mailManager.SetTemplate();
                foreach (var emailItem in accessAccessUserEmail)
                {
                    mail.ToEmail = emailItem;
                    _mailManager.SendMail(mail);
                }
            }
        }

        #endregion
    }

}
