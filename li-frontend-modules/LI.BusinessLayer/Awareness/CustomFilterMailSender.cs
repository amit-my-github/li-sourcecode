using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Custom filter mail sender class
    /// </summary>
    public class CustomFilterMailSender : BusinessBase, ICustomFilterMailSender
    {
        #region Member variables

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The preselection profiles repository
        /// </summary>
        private readonly IPreSelectionProfilesRepository _preSelectionProfilesRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterMailSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="preSelectionProfilesRepository">The pre selection profiles repository.</param>
        public CustomFilterMailSender(string subSiteCode, IMailManager mailManager, IAppUserRepository appUserRepository, IPreSelectionProfilesRepository preSelectionProfilesRepository)
        {
            _mailManager = mailManager;
            _appUserRepository = appUserRepository;
            _preSelectionProfilesRepository = preSelectionProfilesRepository;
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
        /// Sends mail for change owner.
        /// </summary>
        /// <param name="oldOwnerId">The old owner identifier.</param>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="newOwnerId">The new owner identifier.</param>
        public void Send(int oldOwnerId, int customFilterId, int newOwnerId)
        {
            if (oldOwnerId > 0 && customFilterId > 0 && newOwnerId > 0)
            {
                var mailData = SetMailDetails(oldOwnerId, newOwnerId);
                _mailManager.TemplatePlaceholders = SetTemplatePlaceholder(customFilterId, mailData.FromName);
                _mailManager.TemplateKey = Core.Common.Constants.Template.CustomFilterOwnerChanged;
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Sets the mail details.
        /// </summary>
        /// <param name="oldOwnerId">The old owner identifier.</param>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <returns>
        /// Returns mail details
        /// </returns>
        private MailData SetMailDetails(int oldOwnerId, int newOwnerId)
        {
            var oldOwnerDetails = _appUserRepository.GetUserDetail(oldOwnerId);
            var newOwnerDetails = _appUserRepository.GetUserDetail(newOwnerId);
            return new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                ReplyToEmail = oldOwnerDetails.Email,
                ReplyToName = oldOwnerDetails.FullName,
                ToEmail = newOwnerDetails.Email,
                IsHtmlBody = true
            };
        }

        /// <summary>
        /// Sets the template placeholder.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="oldOwnerName">Old name of the owner.</param>
        /// <returns>
        /// Returns placeholders
        /// </returns>
        private Dictionary<string, string> SetTemplatePlaceholder(int customFilterId, string oldOwnerName)
        {
            return new Dictionary<string, string>
                {
                    {Core.Common.Constants.Placeholder.CustomFilterName, _preSelectionProfilesRepository.GetCustomFilterName(customFilterId)},
                    {Core.Common.Constants.Placeholder.PreviousOwnerName, oldOwnerName}
                };
        }

        #endregion

    }
}