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

namespace LI.AlertsSender.Search
{
    /// <summary>
    /// Source Catalog Search Executor Class
    /// </summary>
    public class SourceCatalogSearchExecutor : ISearchManager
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
            var combinedAlertItems = new List<CombinedAlertInfo>();
            var noAlertToOwner = AlertInfo.NoAlertToOwner;
            var isAddedForCombined = false;
            if (UserInfo.UserID == AlertInfo.UserId && noAlertToOwner)
            {
                SetNonCombinedEmailDetails(true, false);
                return combinedAlertItems;
            }
            if (IsCombined)
            {
                var combineAlertInfo = GetResultCountForCombinedAlert();
                if (combineAlertInfo != null)
                {
                    combinedAlertItems.Add(combineAlertInfo);
                }
                isAddedForCombined = true;
            }
            SetNonCombinedEmailDetails(false, isAddedForCombined);
            return combinedAlertItems;
        }


        /// <summary>
        /// Sets the non combined email details.
        /// </summary>
        /// <param name="doNotSendToOwner">if set to <c>true</c> [is send to owner].</param>
        /// <param name="isAddedForCombined">if set to <c>true</c> [is added for combined].</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSender.Log.LogData.set_Message(System.String)")]
        private void SetNonCombinedEmailDetails(bool doNotSendToOwner, bool isAddedForCombined)
        {
            if (doNotSendToOwner)
            {
                Logger.Info(new LogData { Message = @" Alert processing skipped. [REASON]: No alert to owner set and no copy to set..", AlertId = AlertInfo.AlertId, AlertName = AlertInfo.Name, UserId = UserInfo.UserID, UserEmailAddress = UserInfo.Email, SearchType = AlertInfo.SearchType });
                return;
            }
            if (isAddedForCombined)
            {
                return;
            }
            var sortPara = GetSortParameter();
            var response = GetDocumentsFromAwareness(sortPara);
            if (response != null && response.ResultDocuments.HasItem())
            {
                var lastAlertCheckDate = GetLastAlertCheckDate();
                var nonCombined = new EmailBuilderParameters { AlertInfo = AlertInfo, UserInfo = UserInfo, LastCheckDate = lastAlertCheckDate, TotalResult = response.TotalResult, SharedUser = AlertInfo.UserId != UserInfo.UserID };
                nonCombined.ResultDocuments.AddRange(response.ResultDocuments.ToList());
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

        /// <summary>Gets the documents from awareness.</summary>
        /// <param name="sortBy">The sort by.</param>
        /// <returns>Return awareness box response response</returns>
        private AwarenessBoxResponse GetDocumentsFromAwareness(string sortBy)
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
            AlertSenderDocumentProvider.SubSiteCode = AlertInfo.SiteCode;
            var responseData = AlertSenderDocumentProvider.GetDocumentsForAwarenessItem(requestData);
            return responseData;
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
            string sortBy = AlertInfo.SearchInfo.SortBy;
            if (string.IsNullOrWhiteSpace(sortBy))
            {
                sortBy = SourceSortOrder.Name;
            }
            return sortBy;
        }

        #endregion
    }
}
