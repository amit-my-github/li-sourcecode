using LI.AlertsSender.Common;
using LI.AlertsSender.Email;
using LI.AlertsSender.Log;
using LI.BusinessLayer.Awareness;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Awareness;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Alert = LI.Model.BusinessModel.Awareness.Alert;
using ILogger = LI.AlertsSender.Log.ILogger;

namespace LI.AlertsSender.Search
{
    /// <summary>
    /// Default search manager class
    /// </summary>
    public class DefaultSearchManager : ISearchManager
    {
        #region Member variables

        /// <summary>
        /// The alert sender searcher
        /// </summary>
        private IAlertSenderSearcher _alertSenderSearcher;

        /// <summary>
        /// The alert sender document provider
        /// </summary>
        private IAlertSenderDocumentProvider _alertSenderDocumentProvider;

        /// <summary>
        /// The _logger
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// The _non combined email processor
        /// </summary>
        private INonCombinedEmailProcessor _nonCombinedEmailProcessor;

        /// <summary>
        /// The _total result
        /// </summary>
        private int _totalResult;

        /// <summary>
        /// The _awareness box cleanup
        /// </summary>
        private IAwarenessBoxCleanup _awarenessBoxCleanup;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user information.
        /// </summary>
        /// <value>
        /// The user information.
        /// </value>
        public AppUserDTO UserInfo { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is combined.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is combined; otherwise, <c>false</c>.
        /// </value>
        public bool IsCombined { get; set; }

        /// <summary>
        /// Gets or sets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        public Alert AlertInfo { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is collection.
        /// </summary>
        /// <value>
        /// true instance determine that it is a collection dossier otherwise not.
        /// </value>
        public bool IsCollection { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is collection has catalog document.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is collection has catalog document; otherwise, <c>false</c>.
        /// </value>
        public bool IsCollectionHasCatalogDocument { get; set; }

        /// <summary>
        /// Gets or sets the alert sender searcher.
        /// </summary>
        /// <value>
        /// The alert sender searcher.
        /// </value>
        public IAlertSenderSearcher AlertSenderSearcher
        {
            get { return _alertSenderSearcher ?? (_alertSenderSearcher = ObjectFactory.GetInstance<IAlertSenderSearcher>()); }
            set { _alertSenderSearcher = value; }
        }

        /// <summary>
        /// Gets or sets the alert sender document provider.
        /// </summary>
        /// <value>
        /// The alert sender document provider.
        /// </value>
        public IAlertSenderDocumentProvider AlertSenderDocumentProvider
        {
            get { return _alertSenderDocumentProvider ?? (_alertSenderDocumentProvider = ObjectFactory.GetInstance<IAlertSenderDocumentProvider>()); }
            set { _alertSenderDocumentProvider = value; }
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
        /// Gets or sets the non combined email processor.
        /// </summary>
        /// <value>
        /// The non combined email processor.
        /// </value>
        public INonCombinedEmailProcessor NonCombinedEmailProcessor
        {
            get { return _nonCombinedEmailProcessor ?? (_nonCombinedEmailProcessor = ObjectFactory.GetInstance<INonCombinedEmailProcessor>()); }
            set { _nonCombinedEmailProcessor = value; }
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

        #endregion

        #region Methods

        /// <summary>
        /// Processes the search.
        /// </summary>
        /// <returns>
        /// Returns combined alert info
        /// </returns>
        public List<CombinedAlertInfo> ProcessSearch()
        {
            var combinedAlerts = new List<CombinedAlertInfo>();
            var isAlertSharedWithUser = true;
            var doNotSendToOwner = false;
            var isAddedForCombinedAlert = false;
            if (UserInfo.UserID == AlertInfo.UserId)
            {
                isAlertSharedWithUser = false;
                if (AlertInfo.NoAlertToOwner)
                {
                    doNotSendToOwner = true;
#pragma warning disable S907 // "goto" statement should not be used
                    goto NonCombinedProcess;
#pragma warning restore S907 // "goto" statement should not be used
                }
            }
            if (IsCombined)
            {
                var combineAlertInfo = GetResultCountForCombinedAlert();
                if (combineAlertInfo != null)
                {
                    combinedAlerts.Add(combineAlertInfo);
                }
                isAddedForCombinedAlert = true;
            }
        NonCombinedProcess:

            GetNonCombinedEmailDetails(doNotSendToOwner, isAddedForCombinedAlert, isAlertSharedWithUser);
            return combinedAlerts;
        }

        /// <summary>
        /// Gets the non combined email details.
        /// </summary>
        /// <param name="doNotSendToOwner">if set to <c>true</c> then don't send alert notification.</param>
        /// <param name="isAddedForCombined">if set to <c>true</c>then It is added for combined.</param>
        /// <param name="isSharedUser">if set to <c>true</c>then process for shared user.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSender.Log.LogData.set_Message(System.String)")]
        private void GetNonCombinedEmailDetails(bool doNotSendToOwner, bool isAddedForCombined, bool isSharedUser)
        {
            var copyToExclusive = false;
            var sendToOwnerExclusive = false;
            if (doNotSendToOwner && string.IsNullOrWhiteSpace(AlertInfo.CopyTo))
            {
                Logger.Info(new LogData { Message = @" Alert processing skipped. [REASON]: No alert to owner set and no copy to set..", AlertId = AlertInfo.AlertId, AlertName = AlertInfo.Name, UserId = UserInfo.UserID, UserEmailAddress = UserInfo.Email, SearchType = AlertInfo.SearchType });
                return;
            }
            if (doNotSendToOwner && !string.IsNullOrWhiteSpace(AlertInfo.CopyTo))
            {
                copyToExclusive = true;
            }
            if (isAddedForCombined && (isSharedUser || string.IsNullOrWhiteSpace(AlertInfo.CopyTo)))
            {
                return;
            }
            if (isAddedForCombined && !string.IsNullOrWhiteSpace(AlertInfo.CopyTo))
            {
                copyToExclusive = true;
            }
            if (!doNotSendToOwner && isAddedForCombined && !string.IsNullOrWhiteSpace(AlertInfo.CopyTo))
            {
                sendToOwnerExclusive = true;
            }
            var sortPara = GetSortParameter();
            DateTime? lastAlertCheckDate = GetLastAlertCheckDate();
            var resultDocuments = GetDocumentsFromAwareness(sortPara);
            if (resultDocuments.HasItem())
            {
                var nonCombined = new EmailBuilderParameters { CopyToExclusive = copyToExclusive, SendToOwnerExclusive = sendToOwnerExclusive, AlertInfo = AlertInfo, SharedUser = isSharedUser, UserInfo = UserInfo, LastCheckDate = lastAlertCheckDate, TotalResult = _totalResult };
                nonCombined.ResultDocuments.AddRange(resultDocuments);
                NonCombinedEmailProcessor.ProcessNonCombinedAlert(nonCombined);
            }
            else
            {
                AwarenessBoxCleanup.SubSiteCode = AlertInfo.SiteCode;
                var status = AwarenessBoxCleanup.RemoveByAlertId(AlertInfo.AlertId, UserInfo.UserID, string.Empty);
                if (status == HttpStatusCode.OK)
                {
                    Logger.Info(new LogData { OtherDetails = @" Document not found for alert - Cleanup operation has been performed for alert. ", AlertId = AlertInfo.AlertId, AlertName = AlertInfo.Name, UserId = UserInfo.UserID });
                }
            }
        }

        /// <summary>
        /// Adds the combined email row.
        /// </summary>
        /// <param name="totalResults">The total results.</param>
        /// <param name="isOwner">if set to <c>true</c> [is owner].</param>
        /// <returns>
        /// Returns Combined alert information
        /// </returns>
        private CombinedAlertInfo AddCombinedEmailRow(int totalResults, bool isOwner)
        {
            return new CombinedAlertInfo
            {
                UserId = UserInfo.UserID,
                UserName = UserInfo.FullName,
                EmailAddress = UserInfo.Email,
                AlertId = AlertInfo.AlertId,
                AlertName = AlertInfo.Name,
                AlertType = AlertInfo.Frequency,
                SearchType = AlertInfo.SearchType,
                NumberOfResults = totalResults,
                IsSeparateCc = AlertInfo.IsSeparateCc,
                Remarks = AlertInfo.Remarks,
                NoAlertToOwner = AlertInfo.NoAlertToOwner,
                Source = string.Empty,
                SubSiteId = AlertInfo.SiteId,
                SubSiteCode = AlertInfo.SiteCode,
                IsOwner = isOwner,
                SendAlertEmail = AlertInfo.SendAlertEmail,
                ConnectedWithNewsletter = AlertInfo.ConnectedWithNewsletter
            };
        }

        /// <summary>
        /// Gets the result count for combined alert.
        /// </summary>
        /// <returns>
        /// Returns Combined alert information
        /// </returns>
        private CombinedAlertInfo GetResultCountForCombinedAlert()
        {
            AlertSenderDocumentProvider.SubSiteCode = AlertInfo.SiteCode;
            var unsentAwarenessSentRequest = new AwarenessSentRequest { AlertId = AlertInfo.AlertId, UserId = UserInfo.UserID };
            var totalResults = AlertSenderDocumentProvider.GetDocumentsCountForCombined(unsentAwarenessSentRequest);
            var isOwner = AlertInfo.UserId == UserInfo.UserID;
            return AddCombinedEmailRow(totalResults, isOwner);
        }

        /// <summary>
        /// Gets the documents from awareness.
        /// </summary>
        /// <param name="sortBy">The sort by.</param>
        /// <returns>
        /// Returns List of documents
        /// </returns>
        private List<Model.BusinessModel.SearchV2.Document> GetDocumentsFromAwareness(string sortBy)
        {
            var requestData = new AwarenessBoxRequest
            {
                UserId = UserInfo.UserID,
                AlertId = AlertInfo.AlertId,
                Source = null,
                SortBy = sortBy,
                MaxResultThreshold = AlertsSenderConfiguration.MaxSearchResults,
                SearchType = AlertInfo.SearchType
            };
            if (string.Equals(AlertInfo.SearchType, SearchType.Dossier, StringComparison.OrdinalIgnoreCase))
            {
                requestData.DossierId = AlertInfo.SearchInfo.DossierId;
            }
            AlertSenderDocumentProvider.SubSiteCode = AlertInfo.SiteCode;
            var responseData = AlertSenderDocumentProvider.GetDocumentsForAwarenessItem(requestData);
            _totalResult = responseData.TotalResult;
            return responseData.ResultDocuments.ToList();
        }

        /// <summary>
        /// Gets the last alert check date.
        /// </summary>
        /// <returns>
        /// Returns Date time
        /// </returns>
        private DateTime GetLastAlertCheckDate()
        {
            AlertSenderSearcher.SubSiteCode = AlertInfo.SiteCode;
            var lastTimeAlertCheckedSolr = AlertSenderSearcher.GetLatestAwarenessRunDateOfAlertType(AlertInfo.AlertId, UserInfo.UserID, null);
            return lastTimeAlertCheckedSolr ?? AlertInfo.DateCreated;
        }

        /// <summary>
        /// Gets the sort parameter.
        /// </summary>
        /// <returns>
        /// Returns sort parameter
        /// </returns>
        private string GetSortParameter()
        {
            string sortBy;
            if (string.Equals(AlertInfo.SearchType, SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase))
            {
                sortBy = SourceSearchSortOrder.PublicationDateDesc;
            }
            else
            {
                sortBy = AlertInfo.SearchInfo.SortBy;
                if (string.IsNullOrWhiteSpace(sortBy))
                {
                    sortBy = TextSearchSortOrder.PublicationDateDesc;
                }
            }
            return sortBy;
        }

        #endregion
    }
}