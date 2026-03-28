using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Core.Security.Cryptography;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Mail;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Notification sender class
    /// </summary>
    public class NotificationSender : BusinessBase, INotificationSender
    {

        #region Member variables

        /// <summary>
        /// The _mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The default application path
        /// </summary>
        private const string DefaultApplicationPath = "/";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="mailManager">The mail manager.</param>
        public NotificationSender(string subSiteCode, IMailManager mailManager)
        {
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
                if (assignedNotificationEmailInfo.TemplatePlaceholders.ContainsKey(Core.Common.Constants.Placeholder.AccessRights))
                {
                    assignedNotificationEmailInfo.TemplatePlaceholders.Remove(Core.Common.Constants.Placeholder.AccessRights);
                }
                templatePlaceholder.Add(Core.Common.Constants.Placeholder.AccessRights, TextResourceManager.GetResource(TextResourceKeys.AccessRightRead, UiCultureCode));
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
                if (assignedNotificationEmailInfo.TemplatePlaceholders.ContainsKey(Core.Common.Constants.Placeholder.AccessRights))
                {
                    assignedNotificationEmailInfo.TemplatePlaceholders.Remove(Core.Common.Constants.Placeholder.AccessRights);
                }
                templatePlaceholder.Add(Core.Common.Constants.Placeholder.AccessRights, TextResourceManager.GetResource(TextResourceKeys.AccessRightChange, UiCultureCode));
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

        /// <summary>
        /// Sends the sharing removed notification email.
        /// </summary>
        /// <param name="notificationInfo">The notification info.</param>
        /// <param name="emailAddress">The emailAddress.</param>
        public void SendSharingRemovedNotificationEmail(SendSharingRemovedNotificationEmail notificationInfo, string emailAddress)
        {
            if (notificationInfo != null)
            {
                var mail = new MailData { FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode), FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode), ReplyToEmail = emailAddress, ReplyToName = string.Empty, IsHtmlBody = true };
                if (notificationInfo.RemoveShareEmails != null && notificationInfo.RemoveShareEmails.HasItem())
                {
                    var removeAccessUserEmail = notificationInfo.RemoveShareEmails.Select(itm => itm.ToString(CultureInfo.InvariantCulture)).Distinct().ToList();
                    _mailManager.GlobalPlaceholders = notificationInfo.GlobalPlaceholders;
                    _mailManager.TemplatePlaceholders = notificationInfo.TemplatePlaceholders;
                    _mailManager.TemplateKey = notificationInfo.TemplateKey;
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
        /// Sends the external company dossier sharing mail.
        /// </summary>
        /// <param name="externalCompanyDossierSharingInfo">The external company dossier sharing.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string SendExternalCompanyDossierSharingMail(ExternalCompanyDossierSharing externalCompanyDossierSharingInfo)
        {
            var status = string.Empty;
            if (externalCompanyDossierSharingInfo != null && externalCompanyDossierSharingInfo.SharedDossierEmails.HasItem())
            {

                var mail = new MailData { FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode), FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode), ReplyToEmail = externalCompanyDossierSharingInfo.OwnerEmail, ReplyToName = string.Empty, IsHtmlBody = true };
                if (externalCompanyDossierSharingInfo.GlobalPlaceholders != null)
                {
                    _mailManager.GlobalPlaceholders = externalCompanyDossierSharingInfo.GlobalPlaceholders;
                }
                var notConfirmedSharedUsers = externalCompanyDossierSharingInfo.SharedDossierEmails.Where(item => !string.IsNullOrWhiteSpace(item.ApprovalStatus) && string.Equals(item.ApprovalStatus, ExternalDossierSharingApprovalStatus.Awaited)).Select(item => item).ToList();
                if (notConfirmedSharedUsers.HasItem())
                {
                    var templatePlaceholder = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.OwnerName, externalCompanyDossierSharingInfo.Owner }, { Core.Common.Constants.Placeholder.DossierName, externalCompanyDossierSharingInfo.DossierName }, { Core.Common.Constants.Placeholder.DeepLinkUrl, string.Empty }, { Core.Common.Constants.Placeholder.AccessRights, string.Empty }, { Core.Common.Constants.Placeholder.EmailAddress, string.Empty } };
                    _mailManager.TemplateKey = Core.Common.Constants.Template.IntercompanyDossierSharingGrantAccess;
                    foreach (var itm in notConfirmedSharedUsers)
                    {
                        if (!string.IsNullOrWhiteSpace(itm.Email))
                        {
                            templatePlaceholder[Core.Common.Constants.Placeholder.AccessRights] = string.Equals(itm.AccessRights, "L", StringComparison.OrdinalIgnoreCase) ? TextResourceManager.GetResource(TextResourceKeys.AccessRightRead, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.AccessRightChange, UiCultureCode);
                            templatePlaceholder[Core.Common.Constants.Placeholder.EmailAddress] = itm.Email;
                            templatePlaceholder[Core.Common.Constants.Placeholder.GrantAcceptUrl] = GetGrantAccessUrl(externalCompanyDossierSharingInfo.DossierId, itm.UserId, ExternalDossierSharingApprovalStatus.Accepted);
                            templatePlaceholder[Core.Common.Constants.Placeholder.GrantRejectUrl] = GetGrantAccessUrl(externalCompanyDossierSharingInfo.DossierId, itm.UserId, ExternalDossierSharingApprovalStatus.Rejected);
                        }
                        mail.ToEmail = externalCompanyDossierSharingInfo.AdminEmail.HasItem() ? externalCompanyDossierSharingInfo.AdminEmail.ToSeparateString(",") : string.Empty;
                        _mailManager.TemplatePlaceholders = templatePlaceholder;
                        _mailManager.SetTemplate();
                        _mailManager.SendMail(mail);
                    }
                }

                var confirmedSharedUsers = externalCompanyDossierSharingInfo.SharedDossierEmails.Where(item => !string.IsNullOrWhiteSpace(item.ApprovalStatus) && string.Equals(item.ApprovalStatus, ExternalDossierSharingApprovalStatus.Accepted)).Select(item => item).ToList();
                if (confirmedSharedUsers.HasItem())
                {
                    var templatePlaceholder = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.OwnerName, externalCompanyDossierSharingInfo.Owner }, { Core.Common.Constants.Placeholder.DossierName, externalCompanyDossierSharingInfo.DossierName }, { Core.Common.Constants.Placeholder.DeepLinkUrl, GetConfirmInvitationUrl(externalCompanyDossierSharingInfo.DossierId) }, { Core.Common.Constants.Placeholder.AccessRights, string.Empty } };
                    _mailManager.TemplateKey = Core.Common.Constants.Template.IntercompanyDossierSharing;
                    foreach (var itm in confirmedSharedUsers)
                    {
                        if (!string.IsNullOrWhiteSpace(itm.Email))
                        {
                            templatePlaceholder[Core.Common.Constants.Placeholder.AccessRights] = string.Equals(itm.AccessRights, "L", StringComparison.OrdinalIgnoreCase) ? TextResourceManager.GetResource(TextResourceKeys.AccessRightRead, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.AccessRightChange, UiCultureCode);
                        }
                        mail.ToEmail = itm.Email;
                        mail.Cc = externalCompanyDossierSharingInfo.OwnerEmail;
                        _mailManager.TemplatePlaceholders = templatePlaceholder;
                        _mailManager.SetTemplate();
                        _mailManager.SendMail(mail);
                    }
                }
                status = ResponseStatus.InvitationEmailsSentSuccessfully;
            }
            return status;
        }

        /// <summary>
        /// Sends the remove white list user domain mail.
        /// </summary>
        /// <param name="removeWhitelistSendMailData">The remove white list send mail data.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        ///  </returns>
        public bool SendRemoveWhitelistUserDomainMail(SendExternalDossierWhitelistRemoveData removeWhitelistSendMailData)
        {
            if (removeWhitelistSendMailData != null)
            {
                var mail = new MailData { FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode), FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode), ReplyToEmail = removeWhitelistSendMailData.OwnerEmail, ReplyToName = string.Empty, IsHtmlBody = true };
                var templatePlaceholder = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.DossierName, removeWhitelistSendMailData.DossierName }, { Core.Common.Constants.Placeholder.OwnerName, removeWhitelistSendMailData.OwnerName }, { Core.Common.Constants.Placeholder.CompanyName, removeWhitelistSendMailData.CompanyName } };
                if (removeWhitelistSendMailData.GlobalPlaceholders != null)
                {
                    _mailManager.GlobalPlaceholders = removeWhitelistSendMailData.GlobalPlaceholders;
                }
                _mailManager.TemplateKey = Core.Common.Constants.Template.RemoveWhitelistSharedDossier;
                mail.ToEmail = removeWhitelistSendMailData.UserEmail;
                mail.Cc = removeWhitelistSendMailData.OwnerEmail;
                _mailManager.TemplatePlaceholders = templatePlaceholder;
                _mailManager.SetTemplate();
                _mailManager.SendMail(mail);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Approvals the notification mail.
        /// </summary>
        /// <param name="approvalNotificationInfo">The approval notification information.</param>
        /// <param name="approver">The approver.</param>
        /// <param name="approvalStatus">The approval status.</param>
        public void ApprovalNotificationMail(ExternalCompanyDossierSharing approvalNotificationInfo, string approver, string approvalStatus)
        {
            if (approvalNotificationInfo != null)
            {
                var mail = new MailData { FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode), FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode), ReplyToEmail = string.Empty, ReplyToName = string.Empty, IsHtmlBody = true };
                if (approvalNotificationInfo.GlobalPlaceholders != null)
                {
                    _mailManager.GlobalPlaceholders = approvalNotificationInfo.GlobalPlaceholders;
                }
                var templatePlaceholder = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.OwnerName, approvalNotificationInfo.Owner }, { Core.Common.Constants.Placeholder.DossierName, approvalNotificationInfo.DossierName }, { Core.Common.Constants.Placeholder.ApprovalStatus, approvalStatus }, { Core.Common.Constants.Placeholder.UserName, approver } };
                _mailManager.TemplateKey = Core.Common.Constants.Template.IntercompanyDossierSharingApprovalNotification;
                mail.ToEmail = approvalNotificationInfo.AdminEmail.HasItem() ? approvalNotificationInfo.AdminEmail.ToSeparateString(",") : string.Empty;
                if (string.Equals(approvalStatus, ExternalDossierSharingApprovalStatus.Rejected, StringComparison.OrdinalIgnoreCase))
                {
                    mail.Cc = approvalNotificationInfo.OwnerEmail;
                }
                _mailManager.TemplatePlaceholders = templatePlaceholder;
                _mailManager.SetTemplate();
                _mailManager.SendMail(mail);
            }
        }

        /// <summary>
        /// Gets the external dossier sharing confirmation URL.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns dossier sharing confirmation request url
        /// </returns>
        private static string GetExternalDossierSharingConfirmationUrl(long dossierId)
        {
            string generalPart = "Dossiers/ConfirmAccess/{0}";
            generalPart = string.Format(CultureInfo.InvariantCulture, generalPart, dossierId);
            return generalPart;
        }

        /// <summary>
        /// Gets the confirm invitation URL.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns confirm invitation url
        /// </returns>
        private string GetConfirmInvitationUrl(long dossierId)
        {
            var parameters = new Dictionary<string, string> { { "id", dossierId.ToString(CultureInfo.InvariantCulture) } };

            var url = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray()) + DefaultApplicationPath + GetExternalDossierSharingConfirmationUrl(dossierId);
            url += "?" + QueryStringValidator.ChecksumQueryString + "=" + QueryStringValidator.GetChecksum(parameters).ToUrlEncode();
            return url;
        }

        /// <summary>
        /// Gets the grant access URL.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="approvalStatus">The approval status.</param>
        /// <returns>
        /// Returns grant access url
        /// </returns>
        private string GetGrantAccessUrl(long dossierId, int userId, string approvalStatus)
        {
            var encryptedUserId = CryptoServiceProvider.EncryptAES(userId.ToString(CultureInfo.InvariantCulture));
            var parameters = new Dictionary<string, string> { { "dossierid", dossierId.ToString(CultureInfo.InvariantCulture) }, { "u", encryptedUserId } };
            var url = string.Empty;
            if (!string.IsNullOrWhiteSpace(approvalStatus) && string.Equals(approvalStatus, ExternalDossierSharingApprovalStatus.Accepted))
            {
                url = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray()) + DefaultApplicationPath + string.Format(CultureInfo.InvariantCulture, "Dossiers/AcceptGrantAccess/?dossierid={0}&u={1}", dossierId, encryptedUserId.ToUrlEncode());
            }
            else if (!string.IsNullOrWhiteSpace(approvalStatus) && string.Equals(approvalStatus, ExternalDossierSharingApprovalStatus.Rejected))
            {
                url = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray()) + DefaultApplicationPath + string.Format(CultureInfo.InvariantCulture, "Dossiers /RejectGrantAccess/?dossierid={0}&u={1}", dossierId, encryptedUserId.ToUrlEncode());
            }
            url += "&" + QueryStringValidator.ChecksumQueryString + "=" + QueryStringValidator.GetChecksum(parameters).ToUrlEncode();
            return url;
        }

        #endregion


    }
}