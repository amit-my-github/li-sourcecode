using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Source;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Model.BusinessModel.SearchV2;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Awareness widget manager class
    /// </summary>
    public class AwarenessWidgetProvider : BusinessBase, IAwarenessWidgetProvider
    {
        #region Member variables

        /// <summary>
        /// The _alert authorization
        /// </summary>
        private readonly IAlertAuthorization _alertAuthorization;

        /// <summary>
        /// The alert search information parser
        /// </summary>
        private readonly IAlertSearchInformationParser _alertSearchInformationParser;

        /// <summary>
        /// The awareness widget unit of work
        /// </summary>
        private readonly IAwarenessWidgetUnitOfWork _awarenessWidgetUnitOfWork;

        /// <summary>
        /// The awareness sent provider
        /// </summary>
        private readonly IAwarenessSentProvider _awarenessSentProvider;

        /// <summary>
        /// The search executor
        /// </summary>
        private readonly ISearchExecutor _searchExecutor;

        /// <summary>
        /// The source list searcher
        /// </summary>
        private readonly ISourceListSearcher _sourceListSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessWidgetProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="awarenessWidgetUnitOfWork">The awareness widget unit of work.</param>
        /// <param name="alertAuthorization">The alert authorization.</param>
        /// <param name="alertSearchInformationParser">The alert search information parser.</param>
        /// <param name="awarenessSentProvider">The awareness sent provider.</param>
        /// <param name="searchExecutor">The search executor.</param>
        /// <param name="sourceListSearcher">The source list searcher.</param>
        public AwarenessWidgetProvider(string subSiteCode, IAwarenessWidgetUnitOfWork awarenessWidgetUnitOfWork, IAlertAuthorization alertAuthorization, IAlertSearchInformationParser alertSearchInformationParser, IAwarenessSentProvider awarenessSentProvider, ISearchExecutor searchExecutor, ISourceListSearcher sourceListSearcher)
        {
            _awarenessWidgetUnitOfWork = awarenessWidgetUnitOfWork;
            _alertAuthorization = alertAuthorization;
            _alertSearchInformationParser = alertSearchInformationParser;
            _awarenessSentProvider = awarenessSentProvider;
            _searchExecutor = searchExecutor;
            _sourceListSearcher = sourceListSearcher;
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
            _alertSearchInformationParser.SubSiteCode = subSiteCode;
            _awarenessSentProvider.SubSiteCode = subSiteCode;
            _sourceListSearcher.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _alertSearchInformationParser.UiCultureCode = uiCultureCode;
            _awarenessSentProvider.UiCultureCode = uiCultureCode;
            _sourceListSearcher.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the information of newly added documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the newly added documents information.
        /// </returns>
        public AwarenessNewDocumentsResponse GetInformationOfNewlyAddedDocuments(AwarenessNewDocumentsRequest request)
        {
            if (!_alertAuthorization.AuthorizeAlertAccess(request.UserId, new List<int> { request.AlertId }, AlertAuthorizationMode.Access)) return null;
            var alertInfo = _awarenessWidgetUnitOfWork.AlertRepository.GetAlertDetailByAlertIdAndUserId(request.AlertId, request.UserId);
            if (alertInfo == null) return null;
            var response = new AwarenessNewDocumentsResponse();
            var alertDateForUnsentDocument = alertInfo.CriteriaModifiedOn.HasValue && alertInfo.CriteriaModifiedOn.Value > alertInfo.DateCreated ? alertInfo.CriteriaModifiedOn.Value : alertInfo.DateCreated;
            alertDateForUnsentDocument = alertInfo.LastSearchDate.HasValue && alertInfo.LastSearchDate.Value > alertDateForUnsentDocument ? alertInfo.LastSearchDate.Value : alertDateForUnsentDocument;
            if (alertInfo.SendAlertEmail)
            {
                var latestViewDetails = _awarenessWidgetUnitOfWork.AwarenessSentRepository.GetLatestViewId(request.UserId, request.AlertId);
                var lastTimeChecked = latestViewDetails != null && !string.IsNullOrWhiteSpace(latestViewDetails.ViewId)
                    ? _awarenessSentProvider.GetAwarenessLastTimeChecked(latestViewDetails.ViewId)
                    : _awarenessSentProvider.GetOldAwarenessLastTimeChecked(request.UserId, request.AlertId);

                lastTimeChecked = lastTimeChecked?.AddMilliseconds(1);
                response.NewDocumentsSinceDate = lastTimeChecked.HasValue && lastTimeChecked.Value > alertDateForUnsentDocument ? lastTimeChecked.Value : alertDateForUnsentDocument;
               response.Count = GetNewlyAddedDocumentsCount(request, alertInfo, true);
            }
            else
            {
                if (alertInfo.LastSearchDate.HasValue)
                {
                    response.NewDocumentsSinceDate = alertInfo.LastSearchDate.Value;
                }
                else
                {
                    if (alertInfo.CriteriaModifiedOn.HasValue && alertInfo.CriteriaModifiedOn.Value > alertInfo.DateCreated)
                    {
                        response.NewDocumentsSinceDate = alertInfo.CriteriaModifiedOn.Value;
                    }
                    else
                    {
                        response.NewDocumentsSinceDate = alertInfo.DateCreated;
                    }
                }
                response.Count = GetNewlyAddedDocumentsCount(request, alertInfo, false);
            }
            return response;
        }

        /// <summary>
        /// Gets the newly added documents count.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="isNewSinceAlertSentMode">if set to <c>true</c> [is new since alert sent mode].</param>
        /// <returns>
        /// Returns newly added documents count
        /// </returns>
        private int GetNewlyAddedDocumentsCount(AwarenessNewDocumentsRequest request, AlertDTO alertInfo, bool isNewSinceAlertSentMode)
        {
            var documentCount = 0;
            if (string.Equals(alertInfo.SearchType, SearchType.SourceAndCatalog))
            {
                var searchResponse = _sourceListSearcher.Search(GenerateSourceListRequest(request.UserId, request.AlertId, isNewSinceAlertSentMode));
                if (searchResponse != null && searchResponse.NumberFound > 0)
                {
                    documentCount = searchResponse.NumberFound;
                }
            }
            else
            {
                var searchResponse = _searchExecutor.Execute(GenerateSearchRequest(request.UserId, request.AlertId, isNewSinceAlertSentMode));
                if (searchResponse != null && searchResponse.Count > 0)
                {
                    documentCount = searchResponse.Count;
                }
            }
            return documentCount;
        }

        /// <summary>
        /// Generates the search request.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="isNewSinceLastAlertSentMode">The is new since last alert sent mode.</param>
        /// <returns>
        /// returns search request
        /// </returns>
        private static SearchRequest GenerateSearchRequest(int userId, int alertId, bool isNewSinceLastAlertSentMode)
        {
            var request = new SearchRequest
            {
                UserId = userId,
                Rows = 0,
                StartOffset = 0,
                AlertSearch = new AlertSearch
                {
                    AlertId = alertId,
                    ExecutionMode = isNewSinceLastAlertSentMode ? AwarenessExecutionMode.NewSinceLastAlertSent : AwarenessExecutionMode.New,
                    IsCallFromPhp = true
                },
                SearchOption = new SearchOption
                {
                    IncludeSearchTypeInUrl = true,
                    PreventAlternativePublications = true,
                    PreventGrouping = true,
                    PreventDocumentLinks = true,
                    PreventLogging = true,
                    PreventNavigation = true,
                    PreventScenarioSearch = true,
                    PreventLastSearchUpdate = true
                }
            };
            if (!isNewSinceLastAlertSentMode)
            {
                request.AlertSearch.Days = 1;
            }
            return request;
        }

        /// <summary>
        /// Generates the source list request.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="isNewSinceLastAlertSentMode">if set to <c>true</c> [is new since last alert sent mode].</param>
        /// <returns>
        /// Returns source list request
        /// </returns>
        private static SourceListRequest GenerateSourceListRequest(int userId, int alertId, bool isNewSinceLastAlertSentMode)
        {
            var request = new SourceListRequest
            {
                UserId = userId,
                Rows = 0,
                StartOffset = 0,
                AlertId = alertId,
                ExecutionMode = isNewSinceLastAlertSentMode ? AwarenessExecutionMode.NewSinceLastAlertSent : AwarenessExecutionMode.New,
                PreventLastSearchUpdate = true,
                InitiatedFrom = RequestInitiator.PersonalHomepage
            };
            return request;
        }

        #endregion
    }
}
