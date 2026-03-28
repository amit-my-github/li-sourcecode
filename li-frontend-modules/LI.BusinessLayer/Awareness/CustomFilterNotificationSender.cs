using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Mail;
using LI.Resources.Localization;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Placeholder = LI.Core.Common.Constants.Placeholder;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Custom filter notification sender class.
    /// </summary>
    public class CustomFilterNotificationSender : BusinessBase, ICustomFilterNotificationSender
    {
        #region Member variables

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The pre selection profiles repository
        /// </summary>
        private readonly IPreSelectionProfilesRepository _preSelectionProfilesRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterNotificationSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="preSelectionProfilesRepository">The pre selection profiles repository.</param>
        public CustomFilterNotificationSender(string subSiteCode, IMailManager mailManager, IPreSelectionProfilesRepository preSelectionProfilesRepository)
        {
            _preSelectionProfilesRepository = preSelectionProfilesRepository;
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
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="sharedUserEmails">The shared user emails.</param>
        public void MailToSharedUsers(int customFilterId, ICollection<string> sharedUserEmails)
        {
            var ownerInformation = _preSelectionProfilesRepository.GetCustomFilterOwnerInformation(customFilterId);
            if (ownerInformation != null)
            {
                var customFilterNotification = new CustomFilterNotificationDetail { CustomFilterName = _preSelectionProfilesRepository.GetCustomFilterName(customFilterId), OwnerEmail = ownerInformation.Email, OwnerName = ownerInformation.FullName };
                customFilterNotification.SharedUsers.AddRange(sharedUserEmails);
                var mail = new MailData { FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode), FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode), ReplyToEmail = customFilterNotification.OwnerEmail, ReplyToName = string.Empty, IsHtmlBody = true };
                var templatePlaceholder = new Dictionary<string, string> { { Placeholder.OwnerName, customFilterNotification.OwnerName }, { Placeholder.CustomFilterName, customFilterNotification.CustomFilterName } };
                _mailManager.TemplatePlaceholders = templatePlaceholder;
                _mailManager.TemplateKey = Template.CustomFilterOwnerDeleteCustomFilterAndShareAccess;
                _mailManager.SetTemplate();
                foreach (var sharedUser in customFilterNotification.SharedUsers)
                {
                    mail.ToEmail = sharedUser;
                    _mailManager.SendMail(mail);
                }
            }
        }

        /// <summary>
        /// Sends the sharing removed notification mail.
        /// </summary>
        /// <param name="sharedUserEmail">The shared user email.</param>
        /// <param name="owner">The owner.</param>
        /// <param name="profileName">Name of the profile.</param>
        /// <param name="email">The email.</param>
        /// <param name="placeholders">The placeholders.</param>
        public void SendSharingRemovedNotificationMail(ICollection<CustomFilterEmailDetail> sharedUserEmail, string owner, string profileName, string email, Dictionary<string, string> placeholders)
        {
            if (sharedUserEmail != null && sharedUserEmail.Count > 0)
            {
                foreach (var emailAddress in sharedUserEmail.Select(x => x.EmailAddress))
                {
                    if (!string.IsNullOrWhiteSpace(emailAddress))
                    {
                        SendEmailNotification(owner, profileName, email, emailAddress, placeholders);
                    }
                }
            }
        }

        /// <summary>
        /// Sends the email notification.
        /// </summary>
        /// <param name="owner">The owner.</param>
        /// <param name="profileName">Name of the profile.</param>
        /// <param name="email">The email.</param>
        /// <param name="toEmail">To email.</param>
        /// <param name="placeholders">The placeholders.</param>
        public void SendEmailNotification(string owner, string profileName, string email, string toEmail, Dictionary<string, string> placeholders)
        {
            string fromEmailAddress = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode);
            string fromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode);
            if (!string.IsNullOrEmpty(toEmail))
            {
                var templatePlaceholder = new Dictionary<string, string>
                {
                    { Placeholder.OwnerName, owner },
                    { Placeholder.VoorSelectieName, profileName }
                };
                _mailManager.GlobalPlaceholders = placeholders;
                _mailManager.TemplatePlaceholders = templatePlaceholder;
                _mailManager.TemplateKey = Template.PreselectionProfileSharingRemoved;
                _mailManager.SetTemplate();
                var mailData = new MailData
                {
                    FromEmail = fromEmailAddress,
                    FromName = fromName,
                    ReplyToEmail = email,
                    ToEmail = toEmail,
                    IsHtmlBody = true
                };
                _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Sends the sharing assigned notification mail.
        /// </summary>
        /// <param name="sharedUserEmail">The shared user email.</param>
        /// <param name="owner">The owner.</param>
        /// <param name="profileName">Name of the profile.</param>
        /// <param name="email">The email.</param>
        /// <param name="placeholders">The placeholders.</param>
        public void SendSharingAssignedNotificationMail(ICollection<CustomFilterEmailDetail> sharedUserEmail, string owner, string profileName, string email, Dictionary<string, string> placeholders)
        {
            var fromEmailAddress = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode);
            var fromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode);

            if (sharedUserEmail != null && sharedUserEmail.Count > 0)
            {
                var readAccessMail = sharedUserEmail.Where(x => x.AccessRight == SharingAccessType.Read).ToList();
                if (readAccessMail.Count > 0)
                {
                    var templatePlaceholder = new Dictionary<string, string>
                    {
                        { Placeholder.OwnerName, owner },
                        { Placeholder.VoorSelectieName, profileName },
                        { Placeholder.AccessRights, TextResourceManager.GetResource(TextResourceKeys.AccessRightRead, UiCultureCode) }
                    };
                    _mailManager.GlobalPlaceholders = placeholders;
                    _mailManager.TemplatePlaceholders = templatePlaceholder;
                    _mailManager.TemplateKey = Template.PreselectionProfileSharingGranted;
                    _mailManager.SetTemplate();
                    var accessMail = readAccessMail.AsEnumerable().Select(x => x.EmailAddress).Distinct().ToList();
                    foreach (var emailItem in accessMail)
                    {
                        var mailData = new MailData
                        {
                            FromEmail = fromEmailAddress,
                            FromName = fromName,
                            ReplyToEmail = email,
                            ToEmail = emailItem,
                            IsHtmlBody = true
                        };
                        _mailManager.SendMail(mailData);
                    }
                }
                var writeAccessMail = sharedUserEmail.Where(x => x.AccessRight == SharingAccessType.Write).ToList();
                if (writeAccessMail.Count > 0)
                {
                    var templatePlaceholder = new Dictionary<string, string>
                    {
                        { Placeholder.OwnerName, owner },
                        { Placeholder.VoorSelectieName, profileName },
                        { Placeholder.AccessRights, TextResourceManager.GetResource(TextResourceKeys.AccessRightChange  , UiCultureCode) }
                    };
                    _mailManager.GlobalPlaceholders = placeholders;
                    _mailManager.TemplatePlaceholders = templatePlaceholder;
                    _mailManager.TemplateKey = Template.PreselectionProfileSharingGranted;
                    _mailManager.SetTemplate();
                    var accessMail = writeAccessMail.AsEnumerable().Select(x => x.EmailAddress).Distinct().ToList();
                    foreach (string emailItem in accessMail)
                    {
                        var mailData = new MailData
                        {
                            FromEmail = fromEmailAddress,
                            FromName = fromName,
                            ReplyToEmail = email,
                            ToEmail = emailItem,
                            IsHtmlBody = true
                        };
                        _mailManager.SendMail(mailData);
                    }
                }
            }
        }

        #endregion
    }
}
