using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.ApplicationUsage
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
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns application report chart data
        /// </returns>
        public ApplicationUsageReportData GetChartData(ApplicationUsageReportRequest request)
        {
            if (request == null || IsRequestForWebApiCrossReferenceSearchReport(request))
            {
                return null;
            }
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var query = _queryGenerator.Generate(request);
            var filterQueries = ReportUtility.GetChartPeriodQuery(request.ReportPeriod);
            if (filterQueries != null && filterQueries.Count > 0)
            {
                ((List<ISolrQuery>)query.FilterQueries).AddRange(filterQueries);
            }
            query.Facet = new FacetParameters { Facets = ReportUtility.GetChartFacets(request.ReportPeriod) };
            SetSolrShards(query, request.UserId);
            var result = _solrSearcher.Search(solrConfiguration, query);
            if (result != null && result.JsonFacet != null)
            {
                var usageReportRequest = new UsageReportRequest
                {
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    ReportPeriod = request.ReportPeriod
                };
                return _chartResultParser.Parse(result, usageReportRequest);
            }
            return null;
        }

        /// <summary>
        /// Determines whether a request of application usage report for web api cross reference search usage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        ///   <c>true</c> if request of application usage report for web api cross reference search usage; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsRequestForWebApiCrossReferenceSearchReport(ApplicationUsageReportRequest request)
        {
            return !string.IsNullOrWhiteSpace(request?.SearchTypeName) && request.SearchTypeName.Equals(ReportSearchType.CrossReferenceType, StringComparison.OrdinalIgnoreCase) && request.ApplicationId == Core.Common.Constants.ApplicationId.Api;
        }

        /// <summary>
        /// Sets the solr shards.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        private void SetSolrShards(QueryBuilder queryBuilder, int loggedInUserId)
        {
            var userRoles = _appUserRoleRepository.GetUserRolesByUserId(loggedInUserId);
            if (userRoles.Contains(UserRole.LegalIntelligenceAdministrator))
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