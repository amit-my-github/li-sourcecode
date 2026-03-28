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
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using Alert = LI.Model.BusinessModel.Awareness.Alert;

namespace LI.AlertsSender.Search
{
    /// <summary>
    /// Source handler class
    /// </summary>
    public class SourceSearchManager : ISearchManager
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
        /// The _source
        /// </summary>
        private List<string> _source;

        /// <summary>
        /// The _publication title caching
        /// </summary>
        private IPublicationTitleCaching _publicationTitleCaching;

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
        /// Gets or sets the publication title caching.
        /// </summary>
        /// <value>
        /// The publication title caching.
        /// </value>
        public IPublicationTitleCaching PublicationTitleCaching
        {
            get { return _publicationTitleCaching ?? (_publicationTitleCaching = ObjectFactory.GetInstance<IPublicationTitleCaching>()); }
            set { _publicationTitleCaching = value; }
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
            AlertSenderSearcher.SubSiteCode = AlertInfo.SiteCode;
            _source = AlertSenderSearcher.GetTitleInformationFromSolr(UserInfo.UserID, AlertInfo.AlertId).ToList();
            if (_source.HasItem())
            {
                var noAlertToOwner = AlertInfo.NoAlertToOwner;
                var isSharedUser = true;
                var doNotSendToOwner = false;
                var isAddedForCombined = false;
                if (UserInfo.UserID == AlertInfo.UserId)
                {
                    isSharedUser = false;
                    if (noAlertToOwner)
                    {
                        doNotSendToOwner = true;
#pragma warning disable S907 // "goto" statement should not be used
                        goto NonCombinedProcess;
#pragma warning restore S907 // "goto" statement should not be used
                    }
                }
                if (IsCombined)
                {
                    if (AlertInfo.IsSeparateCc)
                    {
                        foreach (var sourceItem in _source)
                        {
                            var combineAlertInfo = GetResultCountForCombinedAlert(sourceItem);
                            if (combineAlertInfo != null)
                            {
                                combinedAlertItems.Add(combineAlertInfo);
                            }
                        }
                    }
                    else
                    {
                        var combineAlertInfo = GetResultCountForCombinedAlert(null);
                        if (combineAlertInfo != null)
                        {
                            combinedAlertItems.Add(combineAlertInfo);
                        }
                    }

                    isAddedForCombined = true;
                }

            NonCombinedProcess:

                GetNonCombinedEmailDetails(doNotSendToOwner, isAddedForCombined, isSharedUser, _source);
            }

            if (IsCollectionHasCatalogDocument)
            {
                SetCatalogDocuments(combinedAlertItems);
            }
            return combinedAlertItems;
        }

        /// <summary>
        /// Sets the catalog documents.
        /// </summary>
        /// <param name="combinedAlertInformation">The combined alert information.</param>
        private void SetCatalogDocuments(ICollection<CombinedAlertInfo> combinedAlertInformation)
        {
            var noAlertToOwner = AlertInfo.NoAlertToOwner;
            var isSharedUser = true;
            var doNotSendToOwner = false;
            var isAddedForCombined = false;
            if (UserInfo.UserID == AlertInfo.UserId)
            {
                isSharedUser = false;
                if (noAlertToOwner)
                {
                    doNotSendToOwner = true;
                }
            }
            if (IsCombined && !doNotSendToOwner)
            {
                var combineAlertInfo = GetResultCountForCombinedAlert(null);
                if (combineAlertInfo != null)
                {
                    combinedAlertInformation.Add(combineAlertInfo);
                }
                isAddedForCombined = true;
            }
            GetNonCombinedEmailDetails(doNotSendToOwner, isAddedForCombined, isSharedUser, null);
        }

        /// <summary>
        /// Gets the non combined email details.
        /// </summary>
        /// <param name="doNotSendToOwner">if set to <c>true</c> then don't send alert notification.</param>
        /// <param name="isAddedForCombined">if set to <c>true</c>then It is added for combined.</param>
        /// <param name="isSharedUser">if set to <c>true</c>then process for shared user.</param>
        /// <param name="sources">The sources.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSender.Log.LogData.set_Message(System.String)")]
        private void GetNonCombinedEmailDetails(bool doNotSendToOwner, bool isAddedForCombined, bool isSharedUser, ICollection<string> sources)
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
            DateTime? lastAlertCheckDate = GetLastAlertCheckDate(sources);
            var headerCriteria = new StringBuilder();
            var tempSources = new List<string>();
            if (sources.HasItem())
            {
                foreach (var sourceItem in _source)
                {
                    if (AlertInfo.IsSeparateCc)
                    {
                        var responseData = GetDocumentsFromAwareness(new List<string> { sourceItem }, false);
                        if (responseData.ResultDocuments.HasItem())
                        {
                            var nonCombined = new EmailBuilderParameters { CopyToExclusive = copyToExclusive, SendToOwnerExclusive = sendToOwnerExclusive, AlertInfo = AlertInfo, SharedUser = isSharedUser, UserInfo = UserInfo, LastCheckDate = lastAlertCheckDate, TotalResult = responseData.TotalResult, HeaderCriteria = GetHeaderCriteria(AlertInfo.SearchType, sourceItem, AlertInfo.SiteCode), IsCollection = IsCollection };
                            nonCombined.ResultDocuments.AddRange(responseData.ResultDocuments);
                            nonCombined.Sources.Add(sourceItem);
                            NonCombinedEmailProcessor.ProcessNonCombinedAlert(nonCombined);
                        }
                        else
                        {
                            AwarenessBoxCleanup.SubSiteCode = AlertInfo.SiteCode;
                            var status = AwarenessBoxCleanup.RemoveByAlertId(AlertInfo.AlertId, UserInfo.UserID, sourceItem);
                            if (status == HttpStatusCode.OK)
                            {
                                Logger.Info(new LogData { OtherDetails = @" Document not found for alert - Cleanup operation has been performed for [SOURCE]:" + sourceItem, AlertId = AlertInfo.AlertId, AlertName = AlertInfo.Name, UserId = UserInfo.UserID });
                            }
                        }
                    }
                    else
                    {
                        tempSources.Add(sourceItem);
                        headerCriteria.Append(GetHeaderCriteria(AlertInfo.SearchType, sourceItem, AlertInfo.SiteCode));
                    }

                }
                if (tempSources.HasItem())
                {
                    var responseData = GetDocumentsFromAwareness(tempSources, false);
                    if (responseData.ResultDocuments.HasItem())
                    {
                        var nonCombined = new EmailBuilderParameters { CopyToExclusive = copyToExclusive, SendToOwnerExclusive = sendToOwnerExclusive, AlertInfo = AlertInfo, SharedUser = isSharedUser, UserInfo = UserInfo, LastCheckDate = lastAlertCheckDate, TotalResult = responseData.TotalResult, HeaderCriteria = headerCriteria.ToString(), IsCollection = IsCollection };
                        nonCombined.ResultDocuments.AddRange(responseData.ResultDocuments);
                        NonCombinedEmailProcessor.ProcessNonCombinedAlert(nonCombined);
                    }
                }
            }
            else if (IsCollectionHasCatalogDocument)
            {
                var responseData = GetDocumentsFromAwareness(null, true);
                if (responseData.ResultDocuments.HasItem())
                {
                    var nonCombined = new EmailBuilderParameters { CopyToExclusive = copyToExclusive, SendToOwnerExclusive = sendToOwnerExclusive, AlertInfo = AlertInfo, SharedUser = isSharedUser, UserInfo = UserInfo, LastCheckDate = lastAlertCheckDate, TotalResult = responseData.TotalResult, IsCollection = IsCollection };
                    nonCombined.ResultDocuments.AddRange(responseData.ResultDocuments);
                    NonCombinedEmailProcessor.ProcessNonCombinedAlert(nonCombined);
                }
            }

        }

        /// <summary>
        /// Adds the combined email row.
        /// </summary>
        /// <param name="totalResults">The total results.</param>
        /// <param name="source">The source.</param>
        /// <param name="isOwner">The is owner.</param>
        /// <returns>
        /// Returns Combined alert information
        /// </returns>
        private CombinedAlertInfo AddCombinedEmailRow(int totalResults, string source, bool isOwner)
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
                Source = source,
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
        private CombinedAlertInfo GetResultCountForCombinedAlert(string source)
        {
            AlertSenderDocumentProvider.SubSiteCode = AlertInfo.SiteCode;
            var unsentAwarenessSentRequest = new AwarenessSentRequest { AlertId = AlertInfo.AlertId, UserId = UserInfo.UserID, Source = source, IsBookshelfAndDossierAlert = IsCollectionHasCatalogDocument && string.IsNullOrWhiteSpace(source) };
            var totalResults = AlertSenderDocumentProvider.GetDocumentsCountForCombined(unsentAwarenessSentRequest);
            var isOwner = AlertInfo.UserId == UserInfo.UserID;
            return AddCombinedEmailRow(totalResults, source, isOwner);

        }

        /// <summary>
        /// Gets the documents from awareness.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="isCatalogRequest">if set to <c>true</c> [is catalog request].</param>
        /// <returns>
        /// Returns List of documents
        /// </returns>
        private AwarenessBoxResponse GetDocumentsFromAwareness(List<string> source, bool isCatalogRequest)
        {
            var requestData = new AwarenessBoxRequest
            {
                UserId = UserInfo.UserID,
                AlertId = AlertInfo.AlertId,
                Source = IsCombined || AlertInfo.IsSeparateCc ? source : new List<string>(),
                MaxResultThreshold = AlertsSenderConfiguration.MaxSearchResults,
                SearchType = AlertInfo.SearchType,
                SortBy = SourceSearchSortOrder.PublicationDateDesc
            };
            requestData.MaxResultThreshold = string.Equals(AlertInfo.SearchType, SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase) ? AlertsSenderConfiguration.MaxSearchResultsCurrentContent : AlertsSenderConfiguration.MaxSearchResults;
            requestData.IsCollection = IsCollection;
            requestData.IsCatalogRequest = !source.HasItem() && isCatalogRequest;
            if (requestData.IsCatalogRequest)
            {
                requestData.DossierId = AlertInfo.SearchInfo.DossierId;
            }
            AlertSenderDocumentProvider.SubSiteCode = AlertInfo.SiteCode;
            var responseData = AlertSenderDocumentProvider.GetDocumentsForAwarenessItem(requestData);
            return responseData;
        }

        /// <summary>
        /// Gets the last alert check date.
        /// </summary>
        /// <param name="sources">The sources.</param>
        /// <returns>
        /// Returns Date time
        /// </returns>
        private DateTime GetLastAlertCheckDate(ICollection<string> sources)
        {
            AlertSenderSearcher.SubSiteCode = AlertInfo.SiteCode;
            var lastTimeAlertCheckedSolr = AlertSenderSearcher.GetLatestAwarenessRunDateOfAlertType(AlertInfo.AlertId, UserInfo.UserID, sources);
            return lastTimeAlertCheckedSolr ?? AlertInfo.DateCreated;
        }

        /// <summary>
        /// Gets the header criteria.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="sourceDetail">The source detail.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns publication title
        /// </returns>
        private string GetHeaderCriteria(string searchType, string sourceDetail, string subSiteCode)
        {
            var headerCriteria = new StringBuilder();
            if ((string.Equals(searchType.Trim(), SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase) || string.Equals(searchType.Trim(), SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase) || IsCollection) && !string.IsNullOrWhiteSpace(sourceDetail))
            {
                headerCriteria.Append(GetPublicationTitleText(sourceDetail, subSiteCode) + "<br>");
            }
            return headerCriteria.ToString();
        }

        /// <summary>
        /// Gets the publication title text.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns publication display code
        /// </returns>
        private string GetPublicationTitleText(string key, string subSiteCode)
        {
            var titleText = new StringBuilder();
            var publicationTitleItems = PublicationTitleCaching.GetPublicationTitle(subSiteCode);
            if (publicationTitleItems.HasItem())
            {
                var pubTitle = publicationTitleItems.FirstOrDefault(x => x.Displaycode.Equals(key, StringComparison.OrdinalIgnoreCase));
                if (pubTitle != null)
                {
                    titleText.Append(pubTitle.Displaycode);
                    if (!string.Equals(pubTitle.Name.Trim(), pubTitle.Displaycode.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        titleText.Append(" - " + Convert.ToString(pubTitle.Name, CultureInfo.InvariantCulture));
                    }
                }
            }
            return titleText.ToString();
        }

        #endregion
    }
}