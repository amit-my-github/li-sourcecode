using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.Library
{
    /// <summary>
    /// Library report chart data provider class
    /// </summary>
    public class LibraryReportChartDataProvider : BusinessBase, ILibraryReportChartDataProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The query generator
        /// </summary>
        private readonly ILibraryReportQueryGenerator _queryGenerator;

        /// <summary>
        /// The result parser
        /// </summary>
        private readonly ILibraryReportParser _resultParser;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryReportChartDataProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="queryGenerator">The query generator.</param>
        /// <param name="resultParser">The result parser.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        public LibraryReportChartDataProvider(string subSiteCode, ISolrSearcher solrSearcher, ILibraryReportQueryGenerator queryGenerator, ILibraryReportParser resultParser, IAppUserRoleRepository appUserRoleRepository)
        {
            SubSiteCode = subSiteCode;
            _solrSearcher = solrSearcher;
            _queryGenerator = queryGenerator;
            _resultParser = resultParser;
            _appUserRoleRepository = appUserRoleRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns data for generating chart
        /// </returns>
        public LibraryReportData GetChartData(Model.BusinessModel.Reports.Library.LibraryReportRequest request)
        {
            LibraryReportData reportData = null;
            if (request != null)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var query = _queryGenerator.Generate(request);
                var filterQueries = ReportUtility.GetChartPeriodQuery(request.ReportPeriod);
                if (filterQueries != null && filterQueries.Count > 0)
                {
                    ((List<ISolrQuery>)query.FilterQueries).AddRange(filterQueries);
                }
                query.Facet = new FacetParameters { Facets = ReportUtility.GetChartFacetsForSearch(request.ReportPeriod, false) };
                SetSolrShards(query, request.UserId);
                var result = _solrSearcher.Search(solrConfiguration, query);
                if (result?.JsonFacet != null)
                {
                    reportData = _resultParser.Parse(result, request);
                }
            }
            return reportData;
        }

        /// <summary>
        /// Gets the shop purchases chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Library report data
        /// </returns>
        public LibraryReportData GetShopPurchasesChartData(Model.BusinessModel.Reports.Library.LibraryReportRequest request)
        {
            LibraryReportData reportData = null;
            if (request != null)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var query = _queryGenerator.GenerateForShopPurchases(request);
                var filterQueries = ReportUtility.GetChartPeriodQuery(request.ReportPeriod);
                if (filterQueries != null && filterQueries.Count > 0)
                {
                    ((List<ISolrQuery>)query.FilterQueries).AddRange(filterQueries);
                }
                query.Facet = new FacetParameters { Facets = ReportUtility.GetChartFacetsForSearch(request.ReportPeriod, false) };
                SetSolrShards(query, request.UserId);
                var result = _solrSearcher.Search(solrConfiguration, query);
                if (result?.JsonFacet != null)
                {
                    reportData = _resultParser.Parse(result, request);
                }
            }
            return reportData;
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
