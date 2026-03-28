using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.Search
{
    /// <summary>
    /// Search report chart provider class
    /// </summary>
    public class SearchReportChartProvider : BusinessBase, ISearchReportChartProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The query generator
        /// </summary>
        private readonly IQueryGenerator _queryGenerator;

        /// <summary>
        /// The result parser
        /// </summary>
        private readonly IResultParser _resultParser;

        /// <summary>
        /// The chart result parser
        /// </summary>
        private readonly IChartResultParser _chartResultParser;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchReportChartProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="queryGenerator">The query generator.</param>
        /// <param name="resultParser">The result parser.</param>
        /// <param name="chartResultParser">The chart result parser.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        public SearchReportChartProvider(string subSiteCode, ISolrSearcher solrSearcher, IQueryGenerator queryGenerator, IResultParser resultParser, IChartResultParser chartResultParser, IAppUserRoleRepository appUserRoleRepository)
        {
            _solrSearcher = solrSearcher;
            _queryGenerator = queryGenerator;
            _resultParser = resultParser;
            _chartResultParser = chartResultParser;
            _appUserRoleRepository = appUserRoleRepository;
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
            _queryGenerator.SubSiteCode = subSiteCode;
            _resultParser.SubSiteCode = subSiteCode;
            _chartResultParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _queryGenerator.UiCultureCode = uiCultureCode;
            _resultParser.UiCultureCode = uiCultureCode;
            _chartResultParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        public SearchReportData GetChartData(SearchReportRequest request)
        {
            if (request == null)
            {
                return new SearchReportData();
            }
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var query = _queryGenerator.Generate(request);
            query.FilterQueries.AddRange(ReportUtility.GetChartPeriodQuery(request.ReportPeriod));
            query.Facet = new FacetParameters { Facets = ReportUtility.GetChartFacetsForSearch(request.ReportPeriod, request.IsApplyUniqueUser) };
            SetSolrShards(query, request.UserId);
            var result = _solrSearcher.Search(solrConfiguration, query);
            return result?.JsonFacet != null ? _resultParser.ParseSearchReport(result, request) : new SearchReportData();
        }

        /// <summary>
        /// Gets the total searches per segment chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the search segment data
        /// </returns>
        public ICollection<SegmentChartData> GetTotalSearchesPerSegmentChartData(SearchReportRequest request)
        {
            if (request == null)
            {
                return new List<SegmentChartData>();
            }
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var query = _queryGenerator.Generate(request);
            query.FilterQueries.AddRange(GetCustomerSegmentFilters());
            query.Facet = new FacetParameters { Facets = GetChartFacetsForCustomerSegment() };
            SetSolrShards(query, request.UserId);
            var result = _solrSearcher.Search(solrConfiguration, query);
            return result?.JsonFacet != null ? _chartResultParser.ParseSegmentReport(result) : new List<SegmentChartData>();
        }

        /// <summary>
        /// Gets the frequent searches.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        public SearchReportData GetFrequentSearches(SearchReportRequest request)
        {
            if (request == null)
            {
                return new SearchReportData();
            }
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var query = _queryGenerator.Generate(request);
            var limit = Math.Min(request.DisplayLimit ?? -1, 200);
            query.Facet = new FacetParameters { Facets = new ISolrFacet[] { new SolrJsonFacet(AppUsageIndex.SearchText, JsonFacetType.Terms) { TermsFacetParameters = new JsonTermsFacetParameters(AppUsageIndex.SearchText) { Limit = limit, SortBy = "count", SortingDirection = SortingDirection.Desc } } } };
            SetSolrShards(query, request.UserId);
            var result = _solrSearcher.Search(solrConfiguration, query);
            return result?.JsonFacet != null ? _resultParser.ParseFrequentSearchReport(result) : new SearchReportData();
        }

        /// <summary>
        /// Gets the search performance report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the search report data</returns>
        public SearchReportData GetSearchPerformanceReport(SearchReportRequest request)
        {
            if (request == null)
            {
                return new SearchReportData();
            }
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var query = _queryGenerator.Generate(request);
            query.FilterQueries.AddRange(ReportUtility.GetChartPeriodQuery(request.ReportPeriod));
            query.Facet = new FacetParameters { Facets = ReportUtility.GetChartFacetsForSearchPerformance(request.ReportPeriod) };
            SetSolrShards(query, request.UserId);
            var result = _solrSearcher.Search(solrConfiguration, query);
            return result?.JsonFacet != null ? _resultParser.ParseSearchPerformanceReport(result, request) : new SearchReportData();
        }

        /// <summary>
        /// Gets the chart facets for customer segment.
        /// </summary>
        /// <returns>
        /// Returns facets for chart
        /// </returns>
        private static ISolrFacet[] GetChartFacetsForCustomerSegment()
        {
            return new ISolrFacet[]
            {
                new SolrJsonFacet(AppUsageIndex.CustomerSegmentUnit, JsonFacetType.Terms)
                {
                    TermsFacetParameters = GetJsonTermsFacetParameters(AppUsageIndex.CustomerSegmentUnit),
                    SubFacet = new SolrJsonFacet(AppUsageIndex.CustomerSegment, JsonFacetType.Terms)
                    {
                        TermsFacetParameters = GetJsonTermsFacetParameters(AppUsageIndex.CustomerSegment)
                    }
                }
            };
        }

        /// <summary>
        /// Gets the json terms facet parameters.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>
        /// Returns Json terms facet parameters
        /// </returns>
        private static JsonTermsFacetParameters GetJsonTermsFacetParameters(string facet)
        {
            return new JsonTermsFacetParameters(facet)
            {
                Limit = -1,
                SortBy = "index",
                MinCount = 1,
                SortingDirection = SortingDirection.Asc
            };
        }

        /// <summary>
        /// Gets the customer segment filters.
        /// </summary>
        /// <returns>
        /// Returns filter queries for customer segment.
        /// </returns>
        private static List<ISolrQuery> GetCustomerSegmentFilters()
        {
            var query = new List<ISolrQuery> { new SolrHasValueQuery(AppUsageIndex.CustomerSegmentUnit) };
            query.Add(new SolrHasValueQuery(AppUsageIndex.CustomerSegment));
            return query;
        }

        /// <summary>
        /// Sets the solr shards.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        private void SetSolrShards(QueryBuilder queryBuilder, int loggedInUserId)
        {
            var userRoles = _appUserRoleRepository.GetUserRolesByUserId(loggedInUserId);
            if (userRoles.Contains(Core.Common.Constants.UserRole.LegalIntelligenceAdministrator))
            {
                var shards = SolrUrlProvider.GetLoggingIndexShards(SubSiteCode);
                if (shards.Count > 0)
                {
                    queryBuilder.ShardParameters = new ShardParameters(ShardSeparator.Combine, shards);
                }
            }
        }

        #endregion
    }
}
