using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Source
{

    /// <summary>
    /// Source And Catalog Alert Executor Class
    /// </summary>
    public class SourceAndCatalogAlertExecutor : BusinessBase, ISearchExecutor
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
        /// The source catalog filter provider
        /// </summary>
        private readonly ISourceAndCatalogAlertFilterProvider _sourceCatalogFilterProvider;

        /// <summary>
        /// The awareness sent provider
        /// </summary>
        private readonly IAwarenessSentProvider _awarenessSentProvider;

        /// <summary>
        /// The source information provider
        /// </summary>
        private readonly ISourceInformationProvider _sourceInformationProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceAndCatalogAlertExecutor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="alertExecutorUnitOfWork">The alert executor unit of work.</param>
        /// <param name="solrDocumentParser">The solr document parser.</param>
        /// <param name="sourceAndCatalogFilterProvider">The source and catalog filter provider.</param>
        /// <param name="awarenessSentProvider">The awareness sent provider.</param>
        /// <param name="sourceInformationProvider">The source information provider.</param>
        public SourceAndCatalogAlertExecutor(string subSiteCode, ISolrSearcher solrSearcher, IAlertExecutorUnitOfWork alertExecutorUnitOfWork, ISolrDocumentParser solrDocumentParser, ISourceAndCatalogAlertFilterProvider sourceAndCatalogFilterProvider, IAwarenessSentProvider awarenessSentProvider, ISourceInformationProvider sourceInformationProvider)
        {
            _solrSearcher = solrSearcher;
            _alertExecutorUnitOfWork = alertExecutorUnitOfWork;
            _solrDocumentParser = solrDocumentParser;
            _sourceCatalogFilterProvider = sourceAndCatalogFilterProvider;
            _awarenessSentProvider = awarenessSentProvider;
            _sourceInformationProvider = sourceInformationProvider;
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
            _sourceCatalogFilterProvider.SubSiteCode = subSiteCode;
            _awarenessSentProvider.SubSiteCode = subSiteCode;
            _sourceInformationProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _solrDocumentParser.UiCultureCode = uiCultureCode;
            _sourceCatalogFilterProvider.UiCultureCode = uiCultureCode;
            _awarenessSentProvider.UiCultureCode = uiCultureCode;
            _sourceInformationProvider.UiCultureCode = uiCultureCode;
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
            if (request != null)
            {
                InitializesDbConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
                var userInfo = _alertExecutorUnitOfWork.AppUserRepository.GetBasicInformation(request.UserId);
                var companyId = userInfo?.CompID ?? 0;
                var alertInfo = GetAlertInfo(request);
                var filters = _sourceCatalogFilterProvider.GetFilters(request.UserId, companyId, alertInfo, request.AlertSearch);
                SetSearchOptionAndFilters(alertInfo, request);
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
                }
            }
            return response;
        }

        /// <summary>
        /// Sets the search option and filters.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="request">The request.</param>
        private static void SetSearchOptionAndFilters(Alert alertInfo, SearchRequest request)
        {
            if (alertInfo != null)
            {
                if (string.IsNullOrWhiteSpace(request.SearchText))
                {
                    request.SearchText = alertInfo.SearchInfo.SearchText;
                }
                if (string.IsNullOrWhiteSpace(request.Sort))
                {
                    request.Sort = alertInfo.SearchInfo.SortBy;
                }
            }
        }
        
        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Retrieve alert information from database and returns alert object 
        /// </returns>
        private Alert GetAlertInfo(SearchRequest request)
        {
            var alert = new Alert();
            if (request.AlertSearch != null)
            {
                var alertInfo = _alertExecutorUnitOfWork.AlertRepository.GetAlertDetailWithAccessData(request.AlertSearch.AlertId, request.UserId);
                if (alertInfo.HasData())
                {
                    alert = AlertDataRowToObjectConvertor.Convert(alertInfo.Tables[0].Rows[0]);
                }
            }
            return alert;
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
            var queryBuilder = new QueryBuilder(string.IsNullOrWhiteSpace(queryConstructor.Query) ? SolrQuery.All : new SolrQuery(queryConstructor.Query))
            {
                Start = request.StartOffset,
                Rows = request.Rows ?? ConfigurationParameter.PageSizeForSearchResults,
                Caller = SolrQueryCaller.SourceAndCatalogSearch,
                FilterQueries = new List<ISolrQuery>(),
                OrderBy = SortOrderMapper.GetMapping(request.Sort, UiCultureCode),
                ExtraParams = new List<KeyValuePair<string, string>>()
            };
            SetShardParameter(request, queryBuilder);
            if (!string.IsNullOrWhiteSpace(solrFixedParameters))
            {
                queryBuilder.ParseQueryString(solrFixedParameters);
            }
            if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
            {
                queryBuilder.ExtraParams.AddRange(queryConstructor.QueryParameters);
            }
            if (filters.HasItem())
            {
                queryBuilder.FilterQueries.AddRange(filters);
            }
            queryBuilder.Fields = new List<string> { SearchIndex.Id, SearchIndex.DocumentVisibility, SearchIndex.Source, LanguageField.GetPrimaryTitleField(UiCultureCode), LanguageField.GetTitleTextField(UiCultureCode), LanguageField.GetSecondaryTitleField(UiCultureCode), SearchIndex.Publisher, LanguageField.GetSummaryTextField(UiCultureCode), LanguageField.GetLawAreaField(UiCultureCode), SearchIndex.IsbnIssn, SearchIndex.Authors, SearchIndex.Timestamp };
            return queryBuilder;
        }

        /// <summary>
        /// Initializes the database connection string.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        private void InitializesDbConnectionString(string connectionString)
        {
            _alertExecutorUnitOfWork.AlertRepository.ConnectionString = connectionString;
            _alertExecutorUnitOfWork.AppUserRepository.ConnectionString = connectionString;
            _alertExecutorUnitOfWork.CompanyAccessRepository.ConnectionString = connectionString;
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

        #endregion
    }
}