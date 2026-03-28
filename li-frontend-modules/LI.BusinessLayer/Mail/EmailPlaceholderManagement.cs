using AutoMapper;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Mail;
using LI.Model.BusinessModel.Mail;
using System;
using System.Globalization;

namespace LI.BusinessLayer.Mail
{
    /// <summary>
    /// Email placeholder management class
    /// </summary>
    public class EmailPlaceholderManagement : BusinessBase, IEmailPlaceholderManagement
    {
        #region Member variables

        /// <summary>
        /// The email placeholder repository
        /// </summary>
        private readonly IEmailPlaceholderRepository _emailPlaceholderRepository;

        /// <summary>
        /// The log
        /// </summary>
        private readonly Logging.ILogger _log;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The email placeholder cache
        /// </summary>
        private readonly IEmailPlaceholderCache _emailPlaceholderCache;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailPlaceholderManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="emailPlaceholderRepository">The email placeholder repository.</param>
        /// <param name="log">The log.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="emailPlaceholderCache">The email placeholder cache.</param>
        public EmailPlaceholderManagement(string subSiteCode, IEmailPlaceholderRepository emailPlaceholderRepository, Logging.ILogger log, ISubSiteInformation subSiteInformation, IEmailPlaceholderCache emailPlaceholderCache)
        {
            _emailPlaceholderRepository = emailPlaceholderRepository;
            _log = log;
            _subSiteInformation = subSiteInformation;
            _emailPlaceholderCache = emailPlaceholderCache;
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
            _log.SubSiteCode = subSiteCode;
            _emailPlaceholderCache.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _log.UiCultureCode = uiCultureCode;
            _emailPlaceholderCache.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the fixed email placeholder.
        /// </summary>
        /// <param name="placeholder">The placeholder.</param>
        /// <returns>Returns the status of operation.</returns>
        public string SaveFixedEmailPlaceholder(EmailPlaceholder placeholder)
        {
            var emailPlaceholder = Mapper.Map<EmailPlaceholder, Data.Entity.EmailPlaceholder>(placeholder);
            if (_emailPlaceholderRepository.IsPlaceholderExist(emailPlaceholder))
            {
                return ResponseStatus.Duplicate;
            }
            emailPlaceholder.Type = EmailPlaceholderType.Fixed;
            var isSaved = _emailPlaceholderRepository.SaveFixedEmailPlaceholder(emailPlaceholder);
            if (isSaved)
            {
                _emailPlaceholderCache.Expire();
            }
            LogUsage(placeholder);
            return isSaved ? ResponseStatus.Success : ResponseStatus.NotFound;
        }

        /// <summary>
        /// Gets the email placeholder data based on identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the email placeholder data.</returns>
        public EmailPlaceholder GetEmailPlaceholder(int id)
        {
            var placeholderData = _emailPlaceholderRepository.GetEmailPlaceholder(id);
            return Mapper.Map<EmailPlaceholderDTO, EmailPlaceholder>(placeholderData);
        }

        /// <summary>
        /// Logs the usage.
        /// </summary>
        /// <param name="placeholder">The placeholder.</param>
        private void LogUsage(EmailPlaceholder placeholder)
        {
            var applicationUsageLogData = new Logging.Data.ApplicationUsageLog
            {
                EventId = placeholder.Id.HasValue ? EventType.ContentEdited : EventType.ContentCreated,
                ChangesMade = GetChangesMade(placeholder),
                UserId = placeholder.UserId,
                ChangesMadeByUserId = placeholder.UserId,
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID
            };
            _log.LogApplicationUsage(applicationUsageLogData);
        }

        /// <summary>
        /// Gets the changes made.
        /// </summary>
        /// <param name="placeholder">The placeholder.</param>
        /// <returns></returns>
        private static string GetChangesMade(EmailPlaceholder placeholder)
        {
            return placeholder.Id.HasValue ? string.Format(CultureInfo.InvariantCulture, "{0} {1}", "Email placeholder edited = ", placeholder.Name) : string.Format(CultureInfo.InvariantCulture, "{0} {1}", "New Email placeholder Created = ", placeholder.Name);
        }

        #endregion
    }
}
