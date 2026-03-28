using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.UserVisit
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
            _solrSearcher = solrSearcher;
            _queryGenerator = queryGenerator;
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
            _chartResultParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns user visit report chart data
        /// </returns>
        public VisitUsageReportData GetChartData(UserVisitReportRequest requestData)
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
            if (result != null && result.JsonFacet != null)
            {
                var usageReportRequest = new UsageReportRequest
                {
                    StartDate = requestData.StartDate,
                    EndDate = requestData.EndDate,
                    ReportPeriod = requestData.ReportPeriod
                };
                return _chartResultParser.ParseUserVisit(result, usageReportRequest);
            }
            return null;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns user visit report chart data
        /// </returns>
        public VisitUsageReportData GetUserVisitChart(Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest requestData)
        {
            if (requestData == null)
            {
                return null;
            }
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var query = _queryGenerator.Generate(requestData);
            var filterQueries = ReportUtility.GetChartPeriodQuery(requestData.ReportPeriod);
            if (filterQueries.HasItem())
            {
                query.FilterQueries.AddRange(filterQueries);
            }
            query.Facet = new FacetParameters { Facets = ReportUtility.GetChartFacets(requestData.ReportPeriod) };
            SetSolrShards(query, requestData.UserId);
            var result = _solrSearcher.Search(solrConfiguration, query);
            return result != null && result.JsonFacet != null ? _chartResultParser.ParseUserVisit(result, requestData) : null;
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