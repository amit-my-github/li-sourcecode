using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.SourceUsage
{
    /// <summary>
    /// Chart class
    /// </summary>
    public class Chart : BusinessBase, IChart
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
        /// Initializes a new instance of the <see cref="Chart"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="queryGenerator">The query generator.</param>
        /// <param name="chartResultParser">The chart result parser.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        public Chart(string subSiteCode, ISolrSearcher solrSearcher, IQueryGenerator queryGenerator, IChartResultParser chartResultParser, IAppUserRoleRepository appUserRoleRepository)
        {
            SubSiteCode = subSiteCode;
            _solrSearcher = solrSearcher;
            _queryGenerator = queryGenerator;
            _chartResultParser = chartResultParser;
            _appUserRoleRepository = appUserRoleRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="requestData">The request data..</param>
        /// <returns>
        /// Returns data for generating chart
        /// </returns>
        public SourceUsageReportData GetChartData(SourceUsageReportRequest requestData)
        {
            if (requestData == null)
            {
                return null;
            }
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var query = _queryGenerator.Generate(requestData);
            var filterQueries = ReportUtility.GetChartPeriodQuery(requestData.ReportPeriod);
            if (filterQueries != null && filterQueries.Count > 0)
            {
                ((List<ISolrQuery>)query.FilterQueries).AddRange(filterQueries);
            }
            query.Facet = new FacetParameters { Facets = ReportUtility.GetChartFacets(requestData.ReportPeriod) };
            SetSolrShards(query, requestData.UserId);
            var result = _solrSearcher.Search(solrConfiguration, query);
            if (result?.JsonFacet != null)
            {
                var usageReportRequest = new UsageReportRequest
                {
                    StartDate = requestData.StartDate,
                    EndDate = requestData.EndDate,
                    ReportPeriod = requestData.ReportPeriod,
                };
                return _chartResultParser.ParseSourceUsage(result, usageReportRequest, requestData.IsPublisher);
            }
            return null;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns data for generating chart
        /// </returns>
        public SourceUsageReportData GetChartData(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest request)
        {
            SourceUsageReportData reportData = null;
            if (request != null)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var query = _queryGenerator.Generate(request);
                query.FilterQueries.AddRange(ReportUtility.GetChartPeriodQuery(request.ReportPeriod));
                query.Facet = new FacetParameters { Facets = ReportUtility.GetChartFacetsForSearch(request.ReportPeriod, request.IsApplyUniqueUser) };
                SetSolrShards(query, request.UserId);
                var result = _solrSearcher.Search(solrConfiguration, query);
                if (result?.JsonFacet != null)
                {
                    reportData = _chartResultParser.ParseSourceUsage(result, request);
                }
            }
            return reportData;
        }

        /// <summary>
        /// Gets the total usages per segment chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the usages segment data
        /// </returns>
        public ICollection<SegmentChartData> GetTotalUsagesPerSegmentChartData(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest request)
        {
            if (request == null)
            {
                return new List<SegmentChartData>();
            }
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var query = _queryGenerator.Generate(request);
            query.FilterQueries.AddRange(new List<ISolrQuery> { new SolrHasValueQuery(AppUsageIndex.CustomerSegmentUnit) });
            query.Facet = new FacetParameters { Facets = GetChartFacetsForCustomerSegment() };
            SetSolrShards(query, request.UserId);
            var result = _solrSearcher.Search(solrConfiguration, query);
            return _chartResultParser.ParseSegmentReport(result);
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