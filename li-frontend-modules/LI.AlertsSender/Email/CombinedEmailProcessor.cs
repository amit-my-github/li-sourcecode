using LI.AlertsSender.Common;
using LI.AlertsSender.Log;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Awareness;
using LI.Resources.Localization;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using ILogger = LI.AlertsSender.Log.ILogger;

namespace LI.AlertsSender.Email
{
    /// <summary>
    /// Combined alert processor class
    /// </summary>
    public class CombinedEmailProcessor : ICombinedEmailProcessor
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// The email constructor
        /// </summary>
        private ICombinedEmailGenerator _emailConstructor;

        /// <summary>
        /// The email dispatcher
        /// </summary>
        private IEmailDispatcher _emailDispatcher;

        /// <summary>
        /// The _awareness box cleanup
        /// </summary>
        private IAwarenessBoxCleanup _awarenessBoxCleanup;

        /// <summary>
        /// The alert sender management
        /// </summary>
        private IAlertSenderManagement _alertSenderManagement;

        /// <summary>
        /// The awareness sent provider
        /// </summary>
        private IAwarenessSentProvider _awarenessSentProvider;

        /// <summary>
        /// The user detail provider
        /// </summary>
        private IUserDetailProvider _userDetailProvider;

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
        /// Gets or sets the email constructor.
        /// </summary>
        /// <value>
        /// The email constructor.
        /// </value>
        public ICombinedEmailGenerator EmailConstructor
        {
            get { return _emailConstructor ?? (_emailConstructor = ObjectFactory.GetInstance<ICombinedEmailGenerator>()); }
            set { _emailConstructor = value; }
        }

        /// <summary>
        /// Gets or sets the email dispatcher.
        /// </summary>
        /// <value>
        /// The email dispatcher.
        /// </value>
        public IEmailDispatcher EmailDispatcher
        {
            get { return _emailDispatcher ?? (_emailDispatcher = ObjectFactory.GetInstance<IEmailDispatcher>()); }
            set { _emailDispatcher = value; }
        }

        /// <summary>
        /// Gets or sets the awareness box cleanup.
        /// </summary>
        /// <value>
        /// The awareness box cleanup.
        /// </value>
        public IAwarenessBoxCleanup AwarenessBoxCleanup
        {
            get { return _awarenessBoxCleanup ?? (_awarenessBoxCleanup = ObjectFactory.GetInstance<IAwarenessBoxCleanup>()); }
            set { _awarenessBoxCleanup = value; }
        }

        /// <summary>
        /// Gets or sets the alert sender management.
        /// </summary>
        /// <value>
        /// The alert sender management.
        /// </value>
        public IAlertSenderManagement AlertSenderManagement
        {
            get { return _alertSenderManagement ?? (_alertSenderManagement = ObjectFactory.GetInstance<IAlertSenderManagement>()); }
            set { _alertSenderManagement = value; }
        }

        /// <summary>
        /// Gets or sets the awareness sent provider.
        /// </summary>
        /// <value>
        /// The awareness sent provider.
        /// </value>
        public IAwarenessSentProvider AwarenessSentProvider
        {
            get { return _awarenessSentProvider ?? (_awarenessSentProvider = ObjectFactory.GetInstance<IAwarenessSentProvider>()); }
            set { _awarenessSentProvider = value; }
        }

        /// <summary>
        /// Gets or sets the user detail provider.
        /// </summary>
        /// <value>
        /// The user detail provider.
        /// </value>
        public IUserDetailProvider UserDetailProvider
        {
            get { return _userDetailProvider ?? (_userDetailProvider = ObjectFactory.GetInstance<IUserDetailProvider>()); }
            set { _userDetailProvider = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the combined alert.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="combineAlertMails">The combine alert mails.</param>
        public void ProcessCombinedAlert(int userId, List<CombinedAlertInfo> combineAlertMails)
        {
            var sites = combineAlertMails.Select(t => t.SubSiteId).Distinct();
            var awarenessToUpdate = new List<SourceInfo>();
            foreach (var site in sites)
            {
                FillEmailAlerts(userId, combineAlertMails, site, awarenessToUpdate);
                FillNonEmailAlerts(userId, combineAlertMails, site, awarenessToUpdate);
            }
            if (awarenessToUpdate.HasItem())
            {
                Update(awarenessToUpdate, userId);
            }
        }

        /// <summary>
        /// Fills the email alerts.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="combineAlertMails">The combine alert mails.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="awarenessToUpdate">The awareness to update.</param>
        private void FillEmailAlerts(int userId, IEnumerable<CombinedAlertInfo> combineAlertMails, int siteId, List<SourceInfo> awarenessToUpdate)
        {
            var userAlertsSiteWise = combineAlertMails.Where(x => x.UserId == userId && x.SubSiteId == siteId && !(!x.SendAlertEmail && x.ConnectedWithNewsletter)).Select(x => x).OrderBy(x => x.AlertName).ToList();
            if (userAlertsSiteWise.HasItem())
            {
                var alertSiteCode = userAlertsSiteWise[0].SubSiteCode;
                var combinedAlerts = new CombinedAlertsDetails { SubSiteId = siteId, CombineAlertItems = userAlertsSiteWise, UserId = userId, AwarenessIdsToUpdate = new List<SourceInfo>(), IncludedAlertIds = new List<int>(), SiteCode = alertSiteCode };
                var languagePreference = UserDetailProvider.GetLanguage(userId);
                var templatePlaceholders = EmailConstructor.ConstructCombinedEmail(combinedAlerts, languagePreference);
                if (combinedAlerts.IncludedAlertIds.HasItem())
                {
                    var isMailSend = EmailDispatcher.DispatchMail(userAlertsSiteWise[0].EmailAddress, string.Empty, string.Empty, TextResourceManager.GetResource(TextResourceKeys.AlertSenderCombineAlertMailSubject, languagePreference), combinedAlerts.ExtraLogInfo, alertSiteCode, templatePlaceholders, Template.AlertsGeneratorCombinedAlertEmail, languagePreference);
                    if (isMailSend)
                    {
                        awarenessToUpdate.AddRange(combinedAlerts.AwarenessIdsToUpdate);
                    }
                }
            }
        }

        /// <summary>
        /// Fills the non email alerts.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="combineAlertMails">The combine alert mails.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="awarenessToUpdate">The awareness to update.</param>
        private void FillNonEmailAlerts(int userId, IEnumerable<CombinedAlertInfo> combineAlertMails, int siteId, List<SourceInfo> awarenessToUpdate)
        {
            var userAlertsSiteWise = combineAlertMails.Where(x => x.UserId == userId && x.SubSiteId == siteId && !x.SendAlertEmail && x.ConnectedWithNewsletter).Select(x => x).OrderBy(x => x.AlertName).ToList();
            if (userAlertsSiteWise.HasItem())
            {
                foreach (var alertItem in userAlertsSiteWise)
                {
                    if (alertItem.NumberOfResults > 0)
                    {
                        Logger.Info(new LogData { OtherDetails = @" Mail send skipped. Send email=false and alert connected with newsletter.", AlertId = alertItem.AlertId, AlertName = alertItem.AlertName, UserId = userId, UserEmailAddress = userAlertsSiteWise[0].EmailAddress, SearchType = alertItem.SearchType });
                        var viewId = GetViewId(userId, alertItem);
                        if (!string.IsNullOrWhiteSpace(viewId))
                        {
                            awarenessToUpdate.Add(new SourceInfo { AlertId = alertItem.AlertId, Source = alertItem.Source, IssueNumber = alertItem.IssueNumber, ViewId = viewId, SubSiteId = alertItem.SubSiteId, SubSiteCode = alertItem.SubSiteCode });
                        }
                    }
                    else
                    {
                        AwarenessBoxCleanup.SubSiteCode = alertItem.SubSiteCode;
                        var status = AwarenessBoxCleanup.RemoveByAlertId(alertItem.AlertId, userId, alertItem.Source);
                        if (status == HttpStatusCode.OK)
                        {
                            Logger.Info(new LogData { OtherDetails = @" Document not found for alert - Cleanup operation has been performed from combine mail (Send email=false and alert connected with newsletter) for alert. ", AlertId = alertItem.AlertId, AlertName = alertItem.AlertName, UserId = userId, UserEmailAddress = userAlertsSiteWise[0].EmailAddress, SearchType = alertItem.SearchType, Source = alertItem.Source });
                        }
                    }
                }
            }

        }

        /// <summary>
        /// Gets the view identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertItem">The alert item.</param>
        /// <returns>
        /// Returns view identifier.
        /// </returns>
        private string GetViewId(int userId, CombinedAlertInfo alertItem)
        {
            AwarenessSentProvider.SubSiteCode = alertItem.SubSiteCode;
            return AwarenessSentProvider.GetUnsentViewIdOfAlert(new AwarenessSentRequest { AlertId = alertItem.AlertId, UserId = userId, Source = alertItem.Source });
        }

        /// <summary>
        /// Updates the specified awareness ids to update.
        /// </summary>
        /// <param name="awarenessToUpdate">The awareness to update.</param>
        /// <param name="userId">The user identifier.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSender.Log.LogData.set_Message(System.String)")]
        private void Update(ICollection<SourceInfo> awarenessToUpdate, int userId)
        {
            if (!awarenessToUpdate.HasItem()) return;
            foreach (var awareness in awarenessToUpdate)
            {
                try
                {
                    Logger.Info(new LogData { Message = "Update alert information in database started.", AlertId = awareness.AlertId, UserId = userId, Source = awareness.Source, SubSite = awareness.SubSiteCode, OtherDetails = "[View Id]=" + awareness.ViewId });

                    AlertSenderManagement.SubSiteCode = awareness.SubSiteCode;
                    var request = new UpdateAwarenessDocumentRequest
                    {
                        UserId = userId,
                        AlertId = awareness.AlertId,
                        TimeSent = DateTime.Now,
                        ViewId = awareness.ViewId
                    };
                    if (!string.IsNullOrWhiteSpace(awareness.Source))
                    {
                        request.Sources.Add(awareness.Source);
                    }
                    AlertSenderManagement.UpdateAwarenessDocument(request);

                    Logger.Info(new LogData { Message = "Update alert information in database completed.", AlertId = awareness.AlertId, UserId = userId, Source = awareness.Source, SubSite = awareness.SubSiteCode, OtherDetails = "[View Id]=" + awareness.ViewId });
                }
                catch (Exception ex)
                {
                    Logger.Error(new LogData { Message = ex.ToString(), AlertId = awareness.AlertId, UserId = userId, Source = awareness.Source, SubSite = awareness.SubSiteCode, OtherDetails = "[View Id]=" + awareness.ViewId });
                }
            }
        }

        #endregion
    }
}