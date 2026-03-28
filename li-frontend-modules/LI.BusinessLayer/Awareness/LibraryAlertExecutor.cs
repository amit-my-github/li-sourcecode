using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Digibieb.DigibiebNavigation;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SortOrderMapper = LI.BusinessLayer.Search.Library.SortOrderMapper;

namespace LI.BusinessLayer.Awareness
{

    /// <summary>
    /// Library book searcher class
    /// </summary>
    public class LibraryAlertExecutor : BusinessBase, ISearchExecutor
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The alert executor unit of work
        /// </summary>
        private readonly IAlertExecutorUnitOfWork _alertExecutorUnitOfWork;

        /// <summary>
        /// The solr document parser
        /// </summary>
        private readonly ISolrDocumentParser _solrDocumentParser;

        /// <summary>
        /// The awareness sent provider
        /// </summary>
        private readonly IAwarenessSentProvider _awarenessSentProvider;

        /// <summary>
        /// The digibieb navigation parser
        /// </summary>
        private readonly IDigibiebNavigationParser _digibiebNavigationParser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryAlertExecutor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="alertExecutorUnitOfWork">The alert executor unit of work.</param>
        /// <param name="solrDocumentParser">The solr document parser.</param>
        /// <param name="awarenessSentProvider">The awareness sent provider.</param>
        /// <param name="digibiebNavigationParser">The digibieb navigation parser.</param>
        public LibraryAlertExecutor(string subSiteCode, ISolrSearcher solrSearcher, IAlertExecutorUnitOfWork alertExecutorUnitOfWork, ISolrDocumentParser solrDocumentParser, IAwarenessSentProvider awarenessSentProvider, IDigibiebNavigationParser digibiebNavigationParser)
        {
            _solrSearcher = solrSearcher;
            _alertExecutorUnitOfWork = alertExecutorUnitOfWork;
            _solrDocumentParser = solrDocumentParser;
            _awarenessSentProvider = awarenessSentProvider;
            _digibiebNavigationParser = digibiebNavigationParser;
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
            _solrDocumentParser.SubSiteCode = subSiteCode;
            _awarenessSentProvider.SubSiteCode = subSiteCode;
            _digibiebNavigationParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _solrDocumentParser.UiCultureCode = uiCultureCode;
            _awarenessSentProvider.UiCultureCode = uiCultureCode;
            _digibiebNavigationParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns documents based on search criteria
        /// </returns>
        public SearchResponse Execute(SearchRequest request)
        {
            var response = new SearchResponse();
            if (request == null) return response;
            ICollection<ISolrQuery> filters = new List<ISolrQuery>();
            _alertExecutorUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var alert = _alertExecutorUnitOfWork.AlertRepository.GetAlertDetailWithAccessData(request.AlertSearch.AlertId, request.UserId);
            if (alert.HasData())
            {
                var alertInfo = AlertDataRowToObjectConvertor.Convert(alert.Tables[0].Rows[0]);
                if (alertInfo != null)
                {
                    SetSearchOptionAndFilters(request, filters, alertInfo);
                    SetAlertDetail(request, response, alertInfo);
                }
            }
            var queryBuilder = ConstructSolrQuery(request, filters);
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result != null)
            {
                response.Count = result.NumberFound;
                SetDocumentParserOption();
                var documents = _solrDocumentParser.Parse(result.Documents);
                response.Documents.Clear();
                response.Documents.AddRange(documents);
                ParseNavigation(result, response);
                UpdateLastSearchDate(request);
            }
            return response;
        }

        /// <summary>
        /// Updates the last search date.
        /// </summary>
        /// <param name="request">The request.</param>
        private void UpdateLastSearchDate(SearchRequest request)
        {
            if (string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.New, StringComparison.OrdinalIgnoreCase) || string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.NewSinceLastAlertSent, StringComparison.OrdinalIgnoreCase))
            {
                _alertExecutorUnitOfWork.AlertRepository.UpdateLastSearchDate(request.AlertSearch.AlertId);
            }
        }

        /// <summary>
        /// Sets the navigation group sorting priority.
        /// </summary>
        private void SetGroupSortingPriority()
        {
            _digibiebNavigationParser.GroupSortingPriority.Add(DigibiebShopFilterType.PurchasedBooks, 1);
            _digibiebNavigationParser.GroupSortingPriority.Add(SearchIndex.Publisher, 2);
            _digibiebNavigationParser.GroupSortingPriority.Add(SearchIndex.LawArea, 3);
            _digibiebNavigationParser.GroupSortingPriority.Add(CustomNavigations.PublicationDate, 4);
            _digibiebNavigationParser.GroupSortingPriority.Add(DigibiebShopFilterType.RecentlyAdded, 5);
            _digibiebNavigationParser.GroupSortingPriority.Add(CustomNavigations.PublicationYearGroup, 6);
            _digibiebNavigationParser.GroupSortingPriority.Add(CustomNavigations.PublicationDateYear, 7);
        }

        /// <summary>
        /// Adds the publication date filter.
        /// </summary>
        /// <param name="dateCreatedOrModified">The date created or modified.</param>
        /// <param name="currentDate">The current date.</param>
        /// <param name="filters"></param>
        private static void AddPublicationDateFilter(DateTime dateCreatedOrModified, DateTime currentDate, ICollection<ISolrQuery> filters)
        {
            var minimumPublicationDate = AlertExecutor.GetMinimumDate(currentDate, ConfigurationParameter.PublicationDateLimit);
            var publicationDate = AlertExecutor.GetLatestDate(dateCreatedOrModified, minimumPublicationDate);
            if (publicationDate.HasValue)
            {
                var minimumDateAdded = AlertExecutor.GetMinimumDate(currentDate, ConfigurationParameter.DateAddedLimit);
                var dateAdded = AlertExecutor.GetLatestDate(dateCreatedOrModified, minimumDateAdded);
                if (dateAdded.HasValue)
                {
                    var queries = new List<ISolrQuery>
                    {
                        new SolrRangeQuery<SolrDate?>(SearchIndex.DatePublication, new SolrDate(publicationDate.Value.Date, true), null),
                        new SolrRangeQuery<SolrDate?>(SearchIndex.DateAdd, new SolrDate(dateAdded.Value.Date, true), null)
                    };
                    filters.Add(new SolrNoCacheQuery(new SolrMultipleCriteriaQuery(queries, QueryOperator.And)));
                }
            }
        }

        /// <summary>
        /// Sets the document parser option.
        /// </summary>
        private void SetDocumentParserOption()
        {
            _solrDocumentParser.PreventCustomTitle = true;
            _solrDocumentParser.PreventAlternativePublications = true;
            _solrDocumentParser.PreventDocumentLinks = true;
            _solrDocumentParser.IncludeSearchTypeInUrl = true;
        }

        /// <summary>
        /// Sets the extra parameters.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="queryConstructor">The query constructor.</param>
        /// <param name="request">The request.</param>
        private static void SetExtraParams(QueryBuilder queryBuilder, QueryConstructor queryConstructor, SearchRequest request)
        {
            if (queryBuilder.ExtraParams == null)
            {
                queryBuilder.ExtraParams = new List<KeyValuePair<string, string>>();
            }
            if (queryConstructor?.QueryParameters?.Count > 0)
            {
                queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("authorQuery", request.SearchText));
                queryBuilder.ExtraParams.AddRange(queryConstructor.QueryParameters);
            }
        }

        /// <summary>
        /// Sets the filters.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="filters">The filters.</param>
        /// <param name="alertInfo">The alert information.</param>
        private void SetSearchOptionAndFilters(SearchRequest request, ICollection<ISolrQuery> filters, Alert alertInfo)
        {
            if (string.IsNullOrWhiteSpace(request.SearchText))
            {
                request.SearchText = alertInfo.SearchInfo.SearchText;
            }
            if (string.IsNullOrWhiteSpace(request.Sort))
            {
                request.Sort = !string.IsNullOrWhiteSpace(alertInfo.SearchInfo.SortBy) ? alertInfo.SearchInfo.SortBy : LibrarySortOrder.SourceTitle;
            }
            if (request.Filters.HasItem())
            {
                ParseAlertFilterQuery(request.Filters, filters);
            }
            ApplyFilters(alertInfo, request.AlertSearch, request.UserId, filters);
        }

        /// <summary>
        /// Constructs the solr query.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="filters">The filters.</param>
        /// <returns>
        /// Return solr query
        /// </returns>
        private QueryBuilder ConstructSolrQuery(SearchRequest request, ICollection<ISolrQuery> filters)
        {
            var queryConstructor = new QueryConstructor();
            var solrFixedParameters = SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty);
            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = request.SearchText, QueryWithoutRanking = true, Language = UiCultureCode }, SubSiteCode);
            }

            var queryBuilder = new QueryBuilder(string.IsNullOrWhiteSpace(queryConstructor.Query) ? SolrQuery.All : new SolrMultipleCriteriaQuery(new ISolrQuery[] { new SolrQuery("_query_:\"{!lithes df=$authorField q.op=AND v=$authorQuery}\""), new SolrQuery(queryConstructor.Query) }, QueryOperator.Or))
            {
                Start = 0,
                Rows = request.Rows ?? ConfigurationParameter.PageSizeForSearchResults,
                Caller = SolrQueryCaller.LibrarySearch,
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source),
                    new SolrRangeQuery<float?>(SearchIndex.BookPrice, 0, null)
                }
            };
            if (!string.IsNullOrWhiteSpace(request.Sort))
            {
                queryBuilder.OrderBy = new List<SortOrder>();
                queryBuilder.OrderBy.AddRange(SortOrderMapper.GetMapping(request.Sort));
            }
            SetShardParameter(request, queryBuilder);
            if (!string.IsNullOrWhiteSpace(solrFixedParameters))
            {
                queryBuilder.ParseQueryString(solrFixedParameters);
            }
            if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
            {
                SetExtraParams(queryBuilder, queryConstructor, request);
            }
            if (filters.HasItem())
            {
                queryBuilder.FilterQueries.AddRange(filters);
            }
            queryBuilder.Fields = string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase) ? new[] { SearchIndex.Id, SearchIndex.Source, SearchIndex.Timestamp } : new[] { SearchIndex.Id, SearchIndex.Source, SearchIndex.Timestamp, SearchIndex.Publisher, SearchIndex.Source, SearchIndex.TitleText, SearchIndex.IsbnIssn, SearchIndex.Authors, SearchIndex.SummaryText, SearchIndex.BookPrice, SearchIndex.AccessCode };
            if (!string.Equals(request.AlertSearch.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase))
            {
                queryBuilder.Facet = new FacetParameters { Facets = new List<ISolrFacet>(), MinCount = 1, Limit = -1 };
                queryBuilder.Facet.Facets.AddRange(DigibiebNavigationUtility.GetAllNavigationFilter());
            }
            return queryBuilder;
        }

        /// <summary>
        /// Adds the date filters.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="alertSearch">The alert search.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="filters">The filters.</param>
        private void ApplyFilters(Alert alertInfo, Model.BusinessModel.Search.AlertSearch alertSearch, int userId, ICollection<ISolrQuery> filters)
        {
            var applyPurchasedFilter = false;
            var isApplyPurchasedFilterNegative = false;
            var filterData = NavigationUtility.ParseNavigation(alertInfo.FilterQueriesItem);
            if (filterData != null && filterData.Count > 0)
            {
                applyPurchasedFilter = IsApplyPurchasedBookTitles(filterData);
                isApplyPurchasedFilterNegative = IsApplyPurchasedBookTitlesNegative(filterData);
                foreach (var item in filterData.Where(item => item.Value != null))
                {
                    var filter = new List<ISolrQuery>();
                    var navigationFilter = DigibiebNavigationUtility.GetFilter(item.Value, null);
                    if (navigationFilter != null)
                    {
                        filter.Add(navigationFilter);
                    }
                    if (filter.Count > 0)
                    {
                        filters.Add(new SolrMultipleCriteriaQuery(filter, QueryOperator.Or));
                    }
                }
            }
            if (string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase))
            {
                AddFiltersForExecutionModeSelector(alertInfo, alertSearch, userId, filters, applyPurchasedFilter, isApplyPurchasedFilterNegative);
            }
            else if (string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.New, StringComparison.OrdinalIgnoreCase) || string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.Days, StringComparison.OrdinalIgnoreCase))
            {
                AddFiltersForExecutionModeNew(alertInfo, alertSearch, filters);
            }
            else if (string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.NewSinceLastAlertSent, StringComparison.OrdinalIgnoreCase))
            {
                AddFiltersForExecutionModeNewSinceLastAlertSent(alertInfo, alertSearch, userId, filters);
            }
            else if (string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.All, StringComparison.OrdinalIgnoreCase))
            {
                AddFiltersForExecutionModeShowAll(userId, filters, applyPurchasedFilter, isApplyPurchasedFilterNegative);
            }
        }

        /// <summary>
        /// Adds the filters for execution mode selector.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="alertSearch">The alert search.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="filters">The filters.</param>
        /// <param name="applyPurchasedFilter">if true then add purchased book titles filter.</param>
        /// <param name="isNegative">if set to <c>true</c> [is negative].</param>
        private void AddFiltersForExecutionModeSelector(Alert alertInfo, Model.BusinessModel.Search.AlertSearch alertSearch, int userId, ICollection<ISolrQuery> filters, bool applyPurchasedFilter, bool isNegative)
        {

            if (applyPurchasedFilter)
            {
                DateTime? lastDocumentAddedDate = _awarenessSentProvider.GetLastDocumentAddedDate(alertInfo.AlertId);
                var searchDate = lastDocumentAddedDate ?? alertSearch.LastCheckDate.Value;
                var sourcesIds = _alertExecutorUnitOfWork.BookLicenseRepository.GetPurchasedBookTitlesIds(userId, searchDate);
                if (sourcesIds.Count > 0)
                {
                    var sourceQuery = new SolrMultipleValueFieldQuery(SearchIndex.SourceId, sourcesIds.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture)));
                    filters.Add(isNegative ? new SolrMultipleCriteriaQuery(new List<ISolrQuery> { SolrQuery.All, sourceQuery.Not() }, QueryOperator.And) : (ISolrQuery)sourceQuery);
                }
                else
                {
                    filters.Add(new SolrMultipleValueFieldQuery(SearchIndex.Source, Guid.NewGuid().ToString()));
                }
            }
            else
            {
                var currentDate = DateTime.Now;
                if (alertSearch.LastCheckDate.HasValue)
                {
                    filters.Add(new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.Timestamp, new SolrDate(alertSearch.LastCheckDate.Value), null)));
                }
                AddPublicationDateFilter(alertInfo.DateCreated, currentDate, filters);
            }
        }

        /// <summary>
        /// Adds the filters for execution mode new since last alert sent.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="alertSearch">The alert search.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="filters">The filters.</param>
        private void AddFiltersForExecutionModeNewSinceLastAlertSent(Alert alertInfo, Model.BusinessModel.Search.AlertSearch alertSearch, int userId, ICollection<ISolrQuery> filters)
        {
            var currentDate = DateTime.Now;
            AwarenessSentDTO latestAwarenessSent = null;
            if (alertSearch.LastSearchDate.HasValue)
            {
                filters.Add(new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.Timestamp, new SolrDate(alertSearch.LastSearchDate.Value), null)));
            }
            else
            {
                var dateCreatedOrModified = alertInfo.CriteriaModifiedOn.HasValue && alertInfo.CriteriaModifiedOn.Value > alertInfo.DateCreated ? alertInfo.CriteriaModifiedOn.Value : alertInfo.DateCreated;
                latestAwarenessSent = _awarenessSentProvider.GetLatestViewId(userId, alertInfo.AlertId);
                var response = !string.IsNullOrWhiteSpace(latestAwarenessSent?.ViewId) ? _awarenessSentProvider.GetAwarenessLastTimeChecked(latestAwarenessSent.ViewId) : _awarenessSentProvider.GetOldAwarenessLastTimeChecked(userId, alertInfo.AlertId);
                var timeChecked = response.HasValue && response.Value > dateCreatedOrModified ? response.Value.AddMilliseconds(1) : dateCreatedOrModified;
                filters.Add(new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.Timestamp, new SolrDate(timeChecked), null)));
            }
            AddPublicationDateFilter(alertInfo.DateCreated, currentDate, filters);
            AddSentDocumentFilter(alertInfo, userId, filters, latestAwarenessSent);
        }

        /// <summary>
        /// Adds the filters for execution mode show all.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="filters">The filters.</param>
        /// <param name="applyPurchasedFilter">if true then add purchased book titles filter.</param>
        /// <param name="isNegative">if set to <c>true</c> [is negative].</param>
        private void AddFiltersForExecutionModeShowAll(int userId, ICollection<ISolrQuery> filters, bool applyPurchasedFilter, bool isNegative)
        {
            if (applyPurchasedFilter)
            {
                var sourcesIds = _alertExecutorUnitOfWork.BookLicenseRepository.GetPurchasedBookTitlesIds(userId, null);
                if (sourcesIds.Count > 0)
                {
                    var sourceQuery = new SolrMultipleValueFieldQuery(SearchIndex.SourceId, sourcesIds.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture)));
                    filters.Add(isNegative ? new SolrMultipleCriteriaQuery(new List<ISolrQuery> { SolrQuery.All, sourceQuery.Not() }, QueryOperator.And) : (ISolrQuery)sourceQuery);
                }
                else
                {
                    filters.Add(new SolrMultipleValueFieldQuery(SearchIndex.Source, Guid.NewGuid().ToString()));
                }
            }
        }

        /// <summary>
        /// Parses the alert filter query.
        /// </summary>
        /// <param name="filtersQuery">The filters.</param>
        /// <param name="filters">The filters.</param>
        private static void ParseAlertFilterQuery(ICollection<string> filtersQuery, ICollection<ISolrQuery> filters)
        {
            var groupedData = NavigationUtility.ParseNavigation(filtersQuery);
            if (groupedData != null && groupedData.Count > 0)
            {
                foreach (var item in groupedData.Where(item => item.Value != null))
                {
                    var filter = new List<ISolrQuery>();
                    var navigationFilter = DigibiebNavigationUtility.GetFilter(item.Value, null);
                    if (navigationFilter != null)
                    {
                        filter.Add(navigationFilter);
                    }
                    if (filter.Count > 0)
                    {
                        filters.Add(new SolrMultipleCriteriaQuery(filter, QueryOperator.Or));
                    }
                }
            }
        }

        /// <summary>
        /// Adds the filters for execution mode new.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="alertSearch">The alert search.</param>
        /// <param name="filters">The filters.</param>
        private static void AddFiltersForExecutionModeNew(Alert alertInfo, Model.BusinessModel.Search.AlertSearch alertSearch, ICollection<ISolrQuery> filters)
        {
            var dateAdded = DateTime.Now;
            if (string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.Days, StringComparison.OrdinalIgnoreCase) && alertSearch.Days.HasValue)
            {
                dateAdded = DateTime.Now.AddDays(alertSearch.Days.Value * -1);
            }
            else if (string.Equals(alertSearch.ExecutionMode, AwarenessExecutionMode.New, StringComparison.OrdinalIgnoreCase) && alertInfo.LastSearchDate.HasValue && alertInfo.LastSearchDate.Value != DateTime.MinValue)
            {
                dateAdded = alertInfo.LastSearchDate.Value;
            }
            filters.Add(new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.DateAdd, new SolrDate(dateAdded.Date, true), null)));
        }

        /// <summary>
        /// Determines whether apply purchased book filters or not.
        /// </summary>
        /// <param name="rawFilters">The raw filters.</param>
        /// <returns>
        /// Returns true or false.
        /// </returns>
        /// 
        private static bool IsApplyPurchasedBookTitles(IDictionary<int, ICollection<RawFilter>> rawFilters)
        {
            return rawFilters.Where(item => item.Value != null).Any(item => item.Value.Any(x => x.Field == DigibiebShopFilterType.LibraryFilter));
        }

        /// <summary>
        /// Determines whether the filter is negative or not.
        /// </summary>
        /// <param name="rawFilters">The raw filters.</param>
        /// <returns>
        /// true instance indicate the filter is negative otherwise not.
        /// </returns>
        private static bool IsApplyPurchasedBookTitlesNegative(IDictionary<int, ICollection<RawFilter>> rawFilters)
        {
            return rawFilters.Where(item => item.Value != null).Any(item => item.Value.Any(x => x.Field == DigibiebShopFilterType.LibraryFilter && x.IsNegative));
        }

        /// <summary>
        /// Adds the sent document filter.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="filters">The filters.</param>
        /// <param name="latestAwarenessSent">The latest awareness sent.</param>
        private void AddSentDocumentFilter(Alert alertInfo, int userId, ICollection<ISolrQuery> filters, AwarenessSentDTO latestAwarenessSent)
        {
            var sentItemQuery = GetSentItemQuery(latestAwarenessSent);
            filters.Add(
                new SolrJoinQuery(
                    new SolrMultipleCriteriaQuery(
                        new List<ISolrQuery>
                        {
                            new SolrFieldQuery(AwarenessBoxIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)),
                            new SolrFieldQuery(AwarenessBoxIndex.AwarenessId, alertInfo.AlertId.ToString(CultureInfo.InvariantCulture)),
                            sentItemQuery
                        }, QueryOperator.And
                    ),
                    AwarenessBoxIndex.DocumentId,
                    SearchIndex.Id,
                    SolrUrlProvider.GetAwarenessBoxCollectionName(SubSiteCode)
                )
                {
                    Negation = true,
                    Score = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrJoinScoreLocalParameter, SubSiteCode)
                }
            );
        }

        /// <summary>
        /// Gets the sent item query.
        /// </summary>
        /// <param name="latestAwarenessSent">The latest awareness sent.</param>
        /// <returns>
        /// Returns sent item query
        /// </returns>
        private static SolrMultipleCriteriaQuery GetSentItemQuery(AwarenessSentDTO latestAwarenessSent)
        {
            var multipleCriteriaQueries = new List<ISolrQuery>
            {
                new SolrMultipleCriteriaQuery(
                    new List<ISolrQuery>
                    {
                        new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert),
                        new SolrHasValueQuery(AwarenessBoxIndex.ViewId),
                        new SolrHasValueQuery(AwarenessBoxIndex.TimeSent)
                    }, QueryOperator.And)
            };
            if (latestAwarenessSent?.TimeSent != null && latestAwarenessSent.TimeSent.Value != DateTime.MinValue)
            {
                multipleCriteriaQueries.Add(new SolrMultipleCriteriaQuery(
                    new List<ISolrQuery>
                    {
                        new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert),
                        new SolrRangeQuery<SolrDate?>(AwarenessBoxIndex.TimeCreated, null, new SolrDate(latestAwarenessSent.TimeSent.Value, true))
                    }, QueryOperator.And));
            }
            return new SolrMultipleCriteriaQuery(multipleCriteriaQueries);
        }

        /// <summary>
        /// Sets the shard parameter.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="queryBuilder">The query builder.</param>
        private void SetShardParameter(SearchRequest request, QueryBuilder queryBuilder)
        {
            if (!string.Equals(request.AlertSearch?.ExecutionMode, AwarenessExecutionMode.Selector, StringComparison.OrdinalIgnoreCase)) return;
            var shards = SolrUrlProvider.GetSolrShardsForAlertProcess(SubSiteCode);
            if (shards.Count > 0)
            {
                queryBuilder.ShardParameters = new ShardParameters(ShardSeparator.LoadBalance, shards);
            }
        }

        /// <summary>
        /// Sets the alert detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <param name="alertInfo">The alert information.</param>
        private static void SetAlertDetail(SearchRequest request, SearchResponse response, Alert alertInfo)
        {
            response.AlertDetail = new Model.BusinessModel.Search.AlertDetail
            {
                Sort = request.Sort,
                Name = alertInfo.Name,
                SearchType = alertInfo.SearchType
            };
            if (alertInfo.SearchInfo != null)
            {
                response.AlertDetail.SearchText = alertInfo.SearchInfo.SearchText;
            }
        }

        /// <summary>
        /// Parses the navigation.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="response">The response.</param>
        private void ParseNavigation(SolrResult result, SearchResponse response)
        {
            if (_digibiebNavigationParser.GroupSortingPriority.Count == 0)
            {
                SetGroupSortingPriority();
            }
            var navigationParseResult = _digibiebNavigationParser.Parse(result);
            if (navigationParseResult?.NavigationGroups != null && navigationParseResult.NavigationGroups.Count > 0)
            {
                response.NavigationGroups.AddRange(Mapper.Map<ICollection<DigibiebNavigationGroup>, ICollection<NavigationGroup>>(navigationParseResult.NavigationGroups));
            }
        }

        #endregion
    }
}