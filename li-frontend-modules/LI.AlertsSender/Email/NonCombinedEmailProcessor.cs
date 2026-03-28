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
using System.Globalization;
using System.Linq;
using System.Text;
using ILogger = LI.AlertsSender.Log.ILogger;

namespace LI.AlertsSender.Email
{
    /// <summary>
    /// Non combined email processor class
    /// </summary>
    public class NonCombinedEmailProcessor : INonCombinedEmailProcessor
    {
        #region Memeber variables

        /// <summary>
        /// The _email dispatcher
        /// </summary>
        private IEmailDispatcher _emailDispatcher;

        /// <summary>
        /// The _logger
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// The _non combined email constructor
        /// </summary>
        private INonCombinedEmailGenerator _nonCombinedEmailConstructor;

        /// <summary>
        /// The _non combined view identifier storage
        /// </summary>
        private INonCombinedViewIdentifierStorage _nonCombinedViewIdentifierStorage;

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
        /// Gets or sets the email dispatcher.
        /// </summary>
        /// <value>
        /// The i email dispatcher.
        /// </value>
        public IEmailDispatcher EmailDispatcher
        {
            get { return _emailDispatcher ?? (_emailDispatcher = ObjectFactory.GetInstance<IEmailDispatcher>()); }
            set { _emailDispatcher = value; }
        }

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
        /// Gets or sets the non combined view identifier storage.
        /// </summary>
        /// <value>
        /// The non combined view identifier storage.
        /// </value>
        public INonCombinedViewIdentifierStorage NonCombinedViewIdentifierStorage
        {
            get { return _nonCombinedViewIdentifierStorage ?? (_nonCombinedViewIdentifierStorage = ObjectFactory.GetInstance<INonCombinedViewIdentifierStorage>()); }
            set { _nonCombinedViewIdentifierStorage = value; }
        }

        /// <summary>
        /// Gets or sets the non combined email constructor.
        /// </summary>
        /// <value>
        /// The non combined email constructor.
        /// </value>
        public INonCombinedEmailGenerator NonCombinedEmailConstructor
        {
            get { return _nonCombinedEmailConstructor ?? (_nonCombinedEmailConstructor = ObjectFactory.GetInstance<INonCombinedEmailGenerator>()); }
            set { _nonCombinedEmailConstructor = value; }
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
        /// <param name="emailBuilderParameters">The non combined.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSender.Log.LogData.set_Message(System.String)")]
        public void ProcessNonCombinedAlert(EmailBuilderParameters emailBuilderParameters)
        {
            var viewId = GetViewId(emailBuilderParameters);
            if (string.IsNullOrWhiteSpace(viewId))
            {
                Logger.Info(new LogData { Message = @"Mail send skipped. View identifier not exist.", AlertId = emailBuilderParameters.AlertInfo.AlertId, UserId = emailBuilderParameters.UserInfo.UserID, Source = emailBuilderParameters.Sources.HasItem() ? emailBuilderParameters.Sources.ToSeparateString(",") : string.Empty, SubSite = emailBuilderParameters.AlertInfo.SiteCode });
                return;
            }
            bool isMailSend;
            var copyToSent = false;
            var extraLogInfo = string.Format(CultureInfo.InvariantCulture, "[ALERT ID]: {0} ( {1} )", emailBuilderParameters.AlertInfo.AlertId.ToString(CultureInfo.InvariantCulture), viewId);
            emailBuilderParameters.ViewId = viewId;
            if (emailBuilderParameters.AlertInfo.ConnectedWithNewsletter && !emailBuilderParameters.AlertInfo.SendAlertEmail) //LI-4779
            {
                Logger.Info(new LogData { Message = @"Mail send skipped. Send email=false and alert connected with newsletter.", AlertId = emailBuilderParameters.AlertInfo.AlertId, UserId = emailBuilderParameters.UserInfo.UserID, Source = emailBuilderParameters.Sources.HasItem() ? emailBuilderParameters.Sources.ToSeparateString(",") : string.Empty, SubSite = emailBuilderParameters.AlertInfo.SiteCode, OtherDetails = "[View Id]=" + viewId });
                isMailSend = true;
#pragma warning disable S907 // "goto" statement should not be used
                goto UpdateViewID;
#pragma warning restore S907 // "goto" statement should not be used
            }
            var languagePreference = UserDetailProvider.GetLanguage(emailBuilderParameters.UserInfo.UserID);
            var searchType = SearchTypeHelper.GetSearchType(emailBuilderParameters.AlertInfo.SearchType, languagePreference);
            var subject = GetSubject(emailBuilderParameters, searchType, languagePreference);
            var templatePlaceholders = NonCombinedEmailConstructor.ConstructHtmlFromDocuments(emailBuilderParameters, languagePreference);
            if (templatePlaceholders == null) return;
            var copyTo = emailBuilderParameters.AlertInfo.CopyTo;
            if (emailBuilderParameters.CopyToExclusive && !string.IsNullOrWhiteSpace(copyTo))
            {
                var toEmailAddresses = copyTo;
                string ccEmailAddresses = null;
                if (emailBuilderParameters.AlertInfo.UserId == emailBuilderParameters.UserInfo.UserID)
                {
                    var cacheViewIdKey = emailBuilderParameters.AlertInfo.AlertId.ToString(CultureInfo.InvariantCulture) + "#" + emailBuilderParameters.UserInfo.UserID.ToString(CultureInfo.InvariantCulture);
                    if (emailBuilderParameters.Sources.HasItem())
                    {
                        cacheViewIdKey = cacheViewIdKey + "#" + emailBuilderParameters.Sources.ElementAt(0);
                    }
                    NonCombinedViewIdentifierStorage.StoreViewId(cacheViewIdKey, viewId);
                    if (emailBuilderParameters.SendToOwnerExclusive)
                    {
                        toEmailAddresses = emailBuilderParameters.UserInfo.Email;
                        ccEmailAddresses = copyTo;
                    }
                }
                isMailSend = EmailDispatcher.DispatchMail(toEmailAddresses, ccEmailAddresses, null, subject.ToString(), " Copy to," + extraLogInfo, emailBuilderParameters.AlertInfo.SiteCode, templatePlaceholders, Template.AlertsGeneratorAlertEmail, languagePreference);
                copyToSent = true;
#pragma warning disable S907 // "goto" statement should not be used
                goto UpdateViewID;
#pragma warning restore S907 // "goto" statement should not be used
            }
            if (emailBuilderParameters.SharedUser)
            {
                copyTo = string.Empty;
            }
            if (!string.IsNullOrWhiteSpace(copyTo))
            {
                isMailSend = EmailDispatcher.DispatchMail(emailBuilderParameters.UserInfo.Email, copyTo, null, subject.ToString(), extraLogInfo, emailBuilderParameters.AlertInfo.SiteCode, templatePlaceholders, Template.AlertsGeneratorAlertEmail, languagePreference);
                copyToSent = true;
#pragma warning disable S907 // "goto" statement should not be used
                goto UpdateViewID;
#pragma warning restore S907 // "goto" statement should not be used
            }
            isMailSend = EmailDispatcher.DispatchMail(emailBuilderParameters.UserInfo.Email, null, null, subject.ToString(), emailBuilderParameters.SharedUser ? " Shared user," + extraLogInfo : extraLogInfo, emailBuilderParameters.AlertInfo.SiteCode, templatePlaceholders, Template.AlertsGeneratorAlertEmail, languagePreference);
            UpdateViewID:
            if (!emailBuilderParameters.SharedUser && isMailSend && !string.IsNullOrWhiteSpace(emailBuilderParameters.AlertInfo.CopyTo))
            {
                Logger.Info(new LogData { OtherDetails = copyToSent ? @"(Copy to) mail sent" : @"(Copy to) mail not sent", AlertId = emailBuilderParameters.AlertInfo.AlertId, AlertName = emailBuilderParameters.AlertInfo.Name, UserId = emailBuilderParameters.UserInfo.UserID });
            }
            if (!isMailSend) return;
            
            Logger.Info(new LogData { Message = "Update alert information in database started.", AlertId = emailBuilderParameters.AlertInfo.AlertId, UserId = emailBuilderParameters.UserInfo.UserID, Source = emailBuilderParameters.Sources.HasItem() ? emailBuilderParameters.Sources.ToSeparateString(",") : string.Empty, SubSite = emailBuilderParameters.AlertInfo.SiteCode, OtherDetails = "[View Id]=" + viewId });
            
            AlertSenderManagement.SubSiteCode = emailBuilderParameters.AlertInfo.SiteCode;
            var request = new UpdateAwarenessDocumentRequest
            {
                UserId = emailBuilderParameters.UserInfo.UserID,
                AlertId = emailBuilderParameters.AlertInfo.AlertId,
                TimeSent = DateTime.Now,
                ViewId = viewId
            };
            if (emailBuilderParameters.Sources.HasItem())
            {
                request.Sources.AddRange(emailBuilderParameters.Sources);
            }
            AlertSenderManagement.UpdateAwarenessDocument(request);

            Logger.Info(new LogData { Message = "Update alert information in database completed.", AlertId = emailBuilderParameters.AlertInfo.AlertId, UserId = emailBuilderParameters.UserInfo.UserID, Source = emailBuilderParameters.Sources.HasItem() ? emailBuilderParameters.Sources.ToSeparateString(",") : string.Empty, SubSite = emailBuilderParameters.AlertInfo.SiteCode, OtherDetails = "[View Id]=" + viewId });
        }

        /// <summary>
        /// Gets the view identifier.
        /// </summary>
        /// <param name="emailBuilderParameters">The email builder parameters.</param>
        /// <returns>
        /// Returns view identifier.
        /// </returns>
        private string GetViewId(EmailBuilderParameters emailBuilderParameters)
        {
            AwarenessSentProvider.SubSiteCode = emailBuilderParameters.AlertInfo.SiteCode;
            return AwarenessSentProvider.GetUnsentViewIdOfAlert(new AwarenessSentRequest { AlertId = emailBuilderParameters.AlertInfo.AlertId, UserId = emailBuilderParameters.UserInfo.UserID, Source = emailBuilderParameters.Sources.FirstOrDefault() });
        }

        /// <summary>
        /// Gets the subject.
        /// </summary>
        /// <param name="emailBuilderParameters">The email builder parameters.</param>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns subject
        /// </returns>
        private static StringBuilder GetSubject(EmailBuilderParameters emailBuilderParameters, string searchType, string cultureCode)
        {
            var subject = new StringBuilder();
            switch (emailBuilderParameters.AlertInfo.Frequency)
            {
                case AlertFrequency.Weekly:
                    {
                        subject.Append(TextResourceManager.GetResource(TextResourceKeys.AlertSenderWeeklyAlertMailSubject, cultureCode) + " - " + emailBuilderParameters.AlertInfo.Name + " (" + searchType + ")");
                        break;
                    }
                case AlertFrequency.Intraday:
                    {
                        subject.Append(TextResourceManager.GetResource(TextResourceKeys.AlertSenderIntradayAlertMailSubject, cultureCode) + " - " + emailBuilderParameters.AlertInfo.Name + " (" + searchType + ")");
                        break;
                    }
                case AlertFrequency.Daily:
                    {
                        subject.Append(TextResourceManager.GetResource(TextResourceKeys.AlertSenderDailyAlertMailSubject, cultureCode) + " - " + emailBuilderParameters.AlertInfo.Name + " (" + searchType + ")");
                        break;
                    }
            }

            if (emailBuilderParameters.Sources.HasItem())
            {
                subject.Append(" - " + emailBuilderParameters.Sources.ElementAt(0));
            }
            return subject;
        }

        #endregion
    }
}