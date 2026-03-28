using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Mail;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// External dossier notification sender class
    /// </summary>
    public class ExternalDossierNotificationSender : BusinessBase, IExternalDossierNotificationSender
    {

        #region Member variables

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The shared dossier repository
        /// </summary>
        private readonly ISharedDossierRepository _sharedDossierRepository;

        /// <summary>
        /// The _global placeholders
        /// </summary>
        private Dictionary<string, string> _globalPlaceholders;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the ExternalDossierNotificationSender class.
        /// </summary>
        public ExternalDossierNotificationSender(string subSiteCode, IMailManager mailManager, ISharedDossierRepository sharedDossierRepository)
        {
            _mailManager = mailManager;
            _sharedDossierRepository = sharedDossierRepository;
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
        /// Sends the approval status change notification to user.
        /// </summary>
        /// <param name="sharedId">The shared identifier.</param>
        /// <param name="approvalStatus">The approval status.</param>
        /// <param name="globalPlaceholders">The global placeholders.</param>
        /// <returns>
        /// Returns status whether mail sent to user or not
        /// </returns>
        public bool SendStatusChangeNotificationToUser(long sharedId, string approvalStatus, Dictionary<string, string> globalPlaceholders)
        {
            bool status = false;
            _sharedDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var sharedInfo = _sharedDossierRepository.GetApprovalNotificationDetail(sharedId);
            if (sharedInfo != null)
            {
                _globalPlaceholders = globalPlaceholders;
                if (!string.IsNullOrWhiteSpace(approvalStatus) && string.Equals(approvalStatus, ExternalDossierSharingApprovalStatus.Accepted))
                {
                    status = SendApprovedNotificationToUser(sharedInfo.DossierID, sharedInfo.DossierName, sharedInfo.OwnerFullName, sharedInfo.OwnerEmailAddress, sharedInfo.EmailAddress, sharedInfo.AccessRights);
                }
                else
                {
                    if (sharedInfo.IsInvitationAccepted.HasValue && sharedInfo.IsInvitationAccepted.Value)
                    {
                        status = SendRejectedNotificationToUser(sharedInfo.DossierName, sharedInfo.OwnerFullName, sharedInfo.OwnerEmailAddress, sharedInfo.EmailAddress);
                    }
                }
            }
            return status;
        }

        /// <summary>
        /// Sends the approved notification to user.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="dossierName">Name of the dossier.</param>
        /// <param name="ownerName">Name of the owner.</param>
        /// <param name="ownerEmail">The owner email.</param>
        /// <param name="sharedUserEmail">The shared user email.</param>
        /// <param name="accessRights">The access rights.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        private bool SendApprovedNotificationToUser(long dossierId, string dossierName, string ownerName, string ownerEmail, string sharedUserEmail, string accessRights)
        {
            var mail = new MailData { FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InfoFromEmailAddress, SubSiteCode), FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode), ReplyToEmail = string.Empty, ReplyToName = string.Empty, IsHtmlBody = true };
            var templatePlaceholder = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.OwnerName, ownerName }, { Core.Common.Constants.Placeholder.DossierName, dossierName }, { Core.Common.Constants.Placeholder.DeepLinkUrl, GetConfirmInvitationUrl(dossierId) }, { Core.Common.Constants.Placeholder.AccessRights, string.Empty } };
            _mailManager.GlobalPlaceholders = _globalPlaceholders;
            _mailManager.TemplateKey = Core.Common.Constants.Template.IntercompanyDossierSharing;
            if (!string.IsNullOrWhiteSpace(accessRights))
            {
                templatePlaceholder[Core.Common.Constants.Placeholder.AccessRights] = string.Equals(accessRights, "L", StringComparison.OrdinalIgnoreCase) ? TextResourceManager.GetResource(TextResourceKeys.AccessRightRead, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.AccessRightChange, UiCultureCode);
            }
            mail.ToEmail = sharedUserEmail;
            mail.Cc = ownerEmail;
            _mailManager.TemplatePlaceholders = templatePlaceholder;
            _mailManager.SetTemplate();
            return _mailManager.SendMail(mail);
        }

        /// <summary>
        /// Sends the rejected notification to user.
        /// </summary>
        /// <param name="dossierName">Name of the dossier.</param>
        /// <param name="ownerName">Name of the owner.</param>
        /// <param name="ownerEmail">The owner email.</param>
        /// <param name="sharedUserEmail">The shared user email.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        private bool SendRejectedNotificationToUser(string dossierName, string ownerName, string ownerEmail, string sharedUserEmail)
        {
            var mail = new MailData { FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InfoFromEmailAddress, SubSiteCode), FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode), ReplyToEmail = ownerEmail, Cc = ownerEmail, ReplyToName = string.Empty, IsHtmlBody = true };
            var templatePlaceholder = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.OwnerName, ownerName }, { Core.Common.Constants.Placeholder.DossierName, dossierName } };
            _mailManager.GlobalPlaceholders = _globalPlaceholders;
            _mailManager.TemplatePlaceholders = templatePlaceholder;
            _mailManager.TemplateKey = Core.Common.Constants.Template.DossierSharingRemoved;
            mail.ToEmail = sharedUserEmail;
            _mailManager.SetTemplate();
            return _mailManager.SendMail(mail);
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

            var url = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray()) + "/" + GetExternalDossierSharingConfirmationUrl(dossierId);
            url += "?" + QueryStringValidator.ChecksumQueryString + "=" + QueryStringValidator.GetChecksum(parameters).ToUrlEncode();
            return url;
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

        #endregion

    }
}