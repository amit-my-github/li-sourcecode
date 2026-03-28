using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Mail;
using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Remove sharing notification sender class
    /// </summary>
    public class RemoveSharingNotificationSender : BusinessBase, IRemoveSharingNotificationSender
    {
        #region Member variables

        /// <summary>
        /// The remove sharing notification helper
        /// </summary>
        private readonly IRemoveSharingNotificationHelper _removeSharingNotificationHelper;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The dossier permalink
        /// </summary>
        private readonly IDossierPermalink _dossierPermalink;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveSharingNotificationSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="removeSharingNotificationHelper">The remove sharing notification helper.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="dossierPermalink">The dossier permalink.</param>
        public RemoveSharingNotificationSender(string subSiteCode, IRemoveSharingNotificationHelper removeSharingNotificationHelper, IMailManager mailManager, IDossierPermalink dossierPermalink)
        {
            _removeSharingNotificationHelper = removeSharingNotificationHelper;
            _mailManager = mailManager;
            _dossierPermalink = dossierPermalink;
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
            _removeSharingNotificationHelper.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
            _dossierPermalink.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _removeSharingNotificationHelper.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _dossierPermalink.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Mails to shared users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public void MailToSharedUsers(long dossierId)
        {
            var data = _removeSharingNotificationHelper.GetDataForMailToSharedUsers(dossierId);
            if (data != null)
            {
                var mail = new MailData { FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode), FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode), ReplyToEmail = data.OwnerEmail, ReplyToName = string.Empty, IsHtmlBody = true };
                var templatePlaceholder = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.OwnerName, data.OwnerName }, { Core.Common.Constants.Placeholder.DossierName, data.DossierName } };
                _mailManager.TemplatePlaceholders = templatePlaceholder;
                _mailManager.TemplateKey = Core.Common.Constants.Template.DossierOwnerDeleteDossierAndShareAccess;
                _mailManager.SetTemplate();
                foreach (var sharedUser in data.SharedUserList)
                {
                    mail.ToEmail = sharedUser;
                    _mailManager.SendMail(mail);
                }
            }
        }

        #endregion
    }
}