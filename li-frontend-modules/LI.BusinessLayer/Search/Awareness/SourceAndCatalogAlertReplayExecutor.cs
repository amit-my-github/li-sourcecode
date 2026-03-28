using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Search;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using static System.FormattableString;
using Alert = LI.Model.BusinessModel.Awareness.Alert;

namespace LI.BusinessLayer.Search.Awareness
{
    /// <summary>
    /// Source and catalog Alert Replay Executor Class
    /// </summary>
    public class SourceAndCatalogAlertReplayExecutor : BusinessBase, ISourceAndCatalogAlertReplayExecutor
    {
        #region Member variables

        /// <summary>
         /// The navigation request processor
         /// </summary>
         private readonly INavigationRequestProcessor _navigationRequestProcessor;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The result parser
        /// </summary>
        private readonly IResultParser _resultParser;

        /// <summary>
        /// The alert replay
        /// </summary>
        private readonly IAlertReplay _alertReplay;

        /// <summary>
        /// The alert executor unit of work
        /// </summary>
        private readonly IAlertExecutorUnitOfWork _alertExecutorUnitOfWork;

        /// <summary>
        /// The application usage logger
        /// </summary>
        private readonly Logging.ILogger _applicationUsageLogger;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceAndCatalogAlertReplayExecutor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="navigationRequestProcessor">The navigation request processor.</param>
        /// <param name="resultParser">The result parser.</param>
        /// <param name="alertReplay">The alert replay.</param>
        /// <param name="alertExecutorUnitOfWork">The alert executor unit of work.</param>
        /// <param name="applicationLogger">The application logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        public SourceAndCatalogAlertReplayExecutor(string subSiteCode, INavigationRequestProcessor navigationRequestProcessor, IResultParser resultParser, IAlertReplay alertReplay, IAlertExecutorUnitOfWork alertExecutorUnitOfWork, Logging.ILogger applicationLogger, ISubSiteInformation subSiteInformation, ISolrSearcher solrSearcher, IAccessCodeFilterProvider accessCodeFilterProvider)
        {
            _navigationRequestProcessor = navigationRequestProcessor;
            _resultParser = resultParser;
            _alertReplay = alertReplay;
            _alertExecutorUnitOfWork = alertExecutorUnitOfWork;
            _applicationUsageLogger = applicationLogger;
            _subSiteInformation = subSiteInformation;
            _solrSearcher = solrSearcher;
            _accessCodeFilterProvider = accessCodeFilterProvider;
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
            _resultParser.SubSiteCode = subSiteCode;
            _alertReplay.SubSiteCode = subSiteCode;
            _applicationUsageLogger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _resultParser.UiCultureCode = uiCultureCode;
            _alertReplay.UiCultureCode = uiCultureCode;
            _applicationUsageLogger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns result of replay
        /// </returns>
        public SourceAndCatalogAlertReplayResponse Execute(SourceAndCatalogAlertReplayRequest request)
        {
            var response = new SourceAndCatalogAlertReplayResponse();
            if (request != null && !string.IsNullOrWhiteSpace(request.AlertSearch?.ViewId))
            {
                var alertDetail = GetAlertDetailByViewId(request.AlertSearch.ViewId);
                if (alertDetail != null)
                {
                    var userData = _alertExecutorUnitOfWork.AppUserRepository.GetBasicInformation(request.UserId);
                    if (userData != null)
                    {
                        if (HasAccess(request.UserId, userData.CompID, alertDetail))
                        {
                            SetSearchOption(request);
                            SetSearchInformation(request, alertDetail);
                            ParseNavigationSelection(request);
                            var queryBuilder = ConstructSolrQuery(request, _navigationRequestProcessor.Filters);
                            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                            ParseResult(request, response, result);
                            SetAlertDetail(request, alertDetail, response);
                            if (!(request.SearchOption != null && request.SearchOption.PreventLogging))
                            {
                                userData.UserID = request.UserId;
                                LogReplayAlertSearchAction(userData, alertDetail.AlertId);
                            }
                            response.Status = ResponseStatus.Success;
                        }
                        else
                        {
                            response.Status = ResponseStatus.NoAccess;
                        }
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <param name="result">The result.</param>
        private void ParseResult(SourceAndCatalogAlertReplayRequest request, SourceAndCatalogAlertReplayResponse response, SolrClient.Results.SolrResult result)
        {
            if (result != null)
            {
                _resultParser.Parse(result, request.UserId);
                response.Sources.AddRange(_resultParser.Sources);
                response.Breadcrumb.AddRange(_navigationRequestProcessor.Breadcrumb);
                response.Count = _resultParser.Count;
                if (!string.IsNullOrWhiteSpace(request.SearchType) && string.Equals(request.SearchType, SearchType.SourceAndCatalog, StringComparison.OrdinalIgnoreCase))
                {
                    foreach (var item in response.Sources)
                    {
                        if (string.Equals(item.ResultDocumentType, DocumentVisibility.Source, StringComparison.OrdinalIgnoreCase))
                        {
                            item.PermalinkUrl = DocumentUtility.GetSourcePermalink(item.DocumentId);
                        }
                    }
                }
                if (_resultParser.Navigation != null && _resultParser.Navigation.Count > 0)
                {
                    response.Navigation.AddRange(_resultParser.Navigation);
                }
            }
        }

        /// <summary>
        /// Gets the alert detail by view identifier.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>Returns alert detail</returns>
        private Alert GetAlertDetailByViewId(string viewId)
        {
            Alert alertDetail = null;
            var alertId = _alertReplay.GetAlertIdByViewId(viewId);
            if (alertId.HasValue)
            {
                _alertExecutorUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var data = _alertExecutorUnitOfWork.AlertRepository.GetAlertDetailForReplay(alertId.Value);
                if (data.HasData())
                {
                    alertDetail = AlertDataRowToObjectConvertor.Convert(data.Tables[0].Rows[0]);
                }
            }
            return alertDetail;
        }

        /// <summary>
        /// Determines whether the specified user has access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="alertDetail">The alert detail.</param>
        /// <returns>
        ///  True, if the specified user has access; otherwise, false.
        /// </returns>
        private bool HasAccess(int userId, int companyId, Alert alertDetail)
        {
            var access = companyId == alertDetail.CompanyId;
            if (!access)
            {
                var roles = _alertExecutorUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(userId);
                access = roles != null && roles.Contains(UserRole.LegalIntelligenceAdministrator);
            }
            return access;
        }

        /// <summary>
        /// Sets the search option.
        /// </summary>
        /// <param name="request">The request.</param>
        private static void SetSearchOption(SourceAndCatalogAlertReplayRequest request)
        {
            if (!request.SearchOption.PreventGrouping)
            {
                request.SearchOption.PreventGrouping = !string.IsNullOrWhiteSpace(request.SearchText);
            }
        }

        /// <summary>
        /// Sets the search information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        private static void SetSearchInformation(SourceAndCatalogAlertReplayRequest request, Alert alertInfo)
        {
            request.SearchType = alertInfo.SearchType;
            if (alertInfo.SearchInfo != null)
            {
                request.Sort = string.IsNullOrWhiteSpace(request.Sort) ? alertInfo.SearchInfo.SortBy : request.Sort;
            }
        }

        /// <summary>
        /// Constructs the solr query.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="filters">The filters.</param>
        /// <returns>
        /// Returns Query builder
        /// </returns>
        private QueryBuilder ConstructSolrQuery(SourceAndCatalogAlertReplayRequest request, ICollection<ISolrQuery> filters)
        {
            var extraQueries = new List<KeyValuePair<string, ISolrQuery>>();
            var solrFixedParameters = SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty);
            var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter {UserQuery = request.SearchText, QueryWithoutRanking = true, Language = UiCultureCode }, SubSiteCode);
            var query = GetQuery(queryConstructor.Query, request.Sort, extraQueries);
            var queryBuilder = new QueryBuilder(query ?? SolrQuery.All)
            {
                Start = request.StartOffset,
                Rows = request.Rows ?? ConfigurationParameter.PageSizeForSearchResults,
                Caller = SolrQueryCaller.AlertReplay,
                Fields = new[] { SearchIndex.Source, LanguageField.GetPrimaryTitleField(UiCultureCode), SearchIndex.SourceType, SearchIndex.Url, SearchIndex.SourceId, SearchIndex.IssueNumber, SearchIndex.DatePublication, SearchIndex.Publisher, LanguageField.GetSourceHfField(UiCultureCode), SearchIndex.Id, SearchIndex.SourceFc, SearchIndex.Authors, SearchIndex.DocumentVisibility, SearchIndex.SpecialFeatures, SearchIndex.IsbnIssn },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrJoinQuery(new SolrFieldQuery(AwarenessBoxIndex.ViewId, request.AlertSearch.ViewId), AwarenessBoxIndex.DocumentId, SearchIndex.Id, SolrUrlProvider.GetAwarenessBoxCollectionName(SubSiteCode)),
                    new SolrMultipleValueFieldQuery(SearchIndex.DocumentVisibility, new List<string> { DocumentVisibility.Source, DocumentVisibility.Catalog }),
                    new SolrNotQuery(new SolrMultipleValueFieldQuery(SearchIndex.Source, ExcludedSources.Sources) { Operator = QueryOperator.Or })
                },
                Facet = new FacetParameters { Facets = new List<ISolrFacet>(), MinCount = 1, Limit = -1 },
                OrderBy = SortOrderMapper.GetMapping(request.Sort, UiCultureCode)
            };
            if (extraQueries.Count > 0)
            {
                if (queryBuilder.ExtraQueries == null)
                {
                    queryBuilder.ExtraQueries = new List<KeyValuePair<string, ISolrQuery>>();
                }
                queryBuilder.ExtraQueries.AddRange(extraQueries);
            }
            if (queryBuilder.ExcludedFilterQueries == null)
            {
                queryBuilder.ExcludedFilterQueries = new List<ISolrQuery>();
            }
            queryBuilder.ExcludedFilterQueries.Add(new SolrQuery("*"));
            if (!string.IsNullOrWhiteSpace(solrFixedParameters))
            {
                queryBuilder.ParseQueryString(solrFixedParameters);
            }
            if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
            {
                SetExtraParams(queryBuilder, queryConstructor);
            }
            if (filters.HasItem())
            {
                queryBuilder.FilterQueries.AddRange(filters);
            }
            var companyId = 0;
            if (request.UserId > 0)
            {
                companyId = _alertExecutorUnitOfWork.AppUserRepository.GetCompanyId(request.UserId) ?? 0;
            }
            var accessCodeFilter = _accessCodeFilterProvider.GetFilterByUser(request.UserId, companyId);
            if (!string.IsNullOrWhiteSpace(accessCodeFilter))
            {
                queryBuilder.FilterQueries.Add(new SolrQuery(accessCodeFilter));
            }
            queryBuilder.Facet.Facets = _navigationRequestProcessor.Facets;
            return queryBuilder;
        }

        /// <summary>
        /// Sets the alert detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="response">The response.</param>
        private void SetAlertDetail(SourceAndCatalogAlertReplayRequest request, Alert alertInfo, SourceAndCatalogAlertReplayResponse response)
        {
            if (request.StartOffset != 0) return;
            response.AlertDetail = new AlertDetail
            {
                Name = alertInfo.Name,
                Note = alertInfo.Remarks,
                SearchType = alertInfo.SearchType
            };
            if (alertInfo.SearchInfo != null)
            {
                response.AlertDetail.SearchText = alertInfo.SearchInfo.SearchText;
            }
            var alertReplay = _alertReplay.GetAwarenessDetail(request.AlertSearch.ViewId);
            if (alertReplay != null)
            {
                if (alertReplay.TimeCreated == null)
                {
                    alertReplay.TimeCreated = _alertReplay.GetLatestAwarenessBoxDocumentTimeCreated(request.AlertSearch.ViewId);
                }
                if (alertReplay.TimeCreated != null)
                {
                    if (alertInfo.DateCreated > alertReplay.TimeCreated)
                    {
                        response.AlertDetail.IsAlertCriteriaChanged = true;
                    }
                    response.AlertDetail.FromDate = CultureHelper.GetShortDateTime(UiCultureCode, alertReplay.TimeCreated.Value);
                }
                if (alertReplay.TimeSent == null)
                {
                    alertReplay.TimeSent = _alertExecutorUnitOfWork.AwarenessSentRepository.GetAwarenessSent(request.AlertSearch.ViewId);
                }
                if (alertReplay.TimeSent != null)
                {
                    response.AlertDetail.AlertSent = alertReplay.TimeSent;
                }
            }
            response.AlertDetail.IsSiteChanged = !string.Equals(alertInfo.SiteCode, SubSiteCode, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Logs the replay alert search action with various parameters including alertId.
        /// </summary>
        /// <param name="appUserDTO">The application user dto.</param>
        /// <param name="alertId">The alert identifier.</param>
        private void LogReplayAlertSearchAction(AppUserDTO appUserDTO, int alertId)
        {
            var logData = new ApplicationUsageLog
            {
                EventId = EventType.AlertReplay,
                Timestamp = DateTime.Now,
                UserId = appUserDTO.UserID,
                CompanyId = appUserDTO.CompID,
                Department = appUserDTO.Department,
                FunctionArea = appUserDTO.FunctionArea,
                IsUserDataSet = true,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "AlertId={0}", alertId),
                LanguageCode = UiCultureCode
            };
            _applicationUsageLogger.LogApplicationUsage(logData);
        }
        
        /// <summary>
        /// Parses the navigation selection.
        /// </summary>
        /// <param name="request">The request.</param>
        private void ParseNavigationSelection(SourceAndCatalogAlertReplayRequest request)
        {
            _navigationRequestProcessor.UserId = request.UserId;
            _navigationRequestProcessor.NavigationRequestData.Clear();
            _navigationRequestProcessor.NavigationRequestData.AddRange(request.Filters);
            _navigationRequestProcessor.PreventFaceting = request.StartOffset != 0;
            _navigationRequestProcessor.Process();
        }

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="sortBy">The sort by.</param>
        /// <param name="extraQueries">The extra queries.</param>
        /// <returns>
        /// Returns query
        /// </returns>
        private static ISolrQuery GetQuery(string query, string sortBy, ICollection<KeyValuePair<string, ISolrQuery>> extraQueries)
        {
            var rankQuery = string.Empty;
            if (string.Equals(sortBy, SourceSortOrder.CurrentContent, StringComparison.OrdinalIgnoreCase))
            {
                rankQuery = "_query_:\"{!func}map(query($highRankSourceQ),0,0,0.00001,100)\"";
                extraQueries.Add(new KeyValuePair<string, ISolrQuery>("highRankSourceQ", new SolrFieldQuery(SearchIndex.SourceType, SourceType.Journal) && new SolrHasValueQuery(SearchIndex.IssueNumber)));
            }
            return string.IsNullOrWhiteSpace(rankQuery) ? GetQueryWithoutRanking(query) : GetQueryWithRanking(query, rankQuery);
        }

        /// <summary>
        /// Gets the query with ranking.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="rankQuery">The rank query.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        private static ISolrQuery GetQueryWithRanking(string query, string rankQuery)
        {
            return new SolrQuery(string.IsNullOrWhiteSpace(query) ? Invariant($"*:* {rankQuery}") : Invariant($"{rankQuery} {QueryOperator.And} {query}"));
        }

        /// <summary>
        /// Gets the query without ranking.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        private static ISolrQuery GetQueryWithoutRanking(string query)
        {
            return string.IsNullOrWhiteSpace(query) ? SolrQuery.All : new SolrQuery(query);
        }

        /// <summary>
        /// Sets the extra parameters.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="queryConstructor">The query constructor.</param>
        private static void SetExtraParams(QueryBuilder queryBuilder, QueryConstructor queryConstructor)
        {
            if (queryBuilder.ExtraParams == null)
            {
                queryBuilder.ExtraParams = new List<KeyValuePair<string, string>>();
            }
            if (queryConstructor?.QueryParameters?.Count > 0)
            {
                queryBuilder.ExtraParams.AddRange(queryConstructor.QueryParameters);
            }
        }

        #endregion
    }
}

