using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants.Report;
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
    /// Search report export
    /// </summary>
    public class SearchReportExport : BusinessBase, ISearchReportExport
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
        /// The export result parser
        /// </summary>
        private readonly IExportResultParser _exportResultParser;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchReportExport"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="queryGenerator">The query generator.</param>
        /// <param name="resultParser">The result parser.</param>
        /// <param name="exportResultParser">The export result parser.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        public SearchReportExport(string subSiteCode, ISolrSearcher solrSearcher, IQueryGenerator queryGenerator, IResultParser resultParser, IExportResultParser exportResultParser, IAppUserRoleRepository appUserRoleRepository)
        {
            _solrSearcher = solrSearcher;
            _queryGenerator = queryGenerator;
            _resultParser = resultParser;
            _exportResultParser = exportResultParser;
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
            _exportResultParser.SubSiteCode = subSiteCode;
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
            _exportResultParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the chart data to export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// List of data for export
        /// </returns>
        public ExportReport GetChartDataToExport(SearchReportRequest request)
        {
            if (request != null)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var query = _queryGenerator.Generate(request);
                query.FilterQueries.AddRange(ReportUtility.GetChartPeriodQuery(request.ReportPeriod));
                query.Facet = new FacetParameters { Facets = GetFacets(request.ReportPeriod, request.IsApplyUniqueUser) };
                SetSolrShards(query, request.UserId);
                var result = _solrSearcher.Search(solrConfiguration, query);
                if (result?.JsonFacet != null)
                {
                    return _exportResultParser.Parse(result, request);
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the frequent searches to export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        public ExportReport GetFrequentSearchesToExport(SearchReportRequest request)
        {
            if (request != null)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var query = _queryGenerator.Generate(request);
                var limit = Math.Min(request.DisplayLimit ?? -1, 200);
                query.Facet = new FacetParameters { Facets = new ISolrFacet[] { new SolrJsonFacet(AppUsageIndex.SearchText, JsonFacetType.Terms) { TermsFacetParameters = new JsonTermsFacetParameters(AppUsageIndex.SearchText) { Limit = limit, SortBy = "count", SortingDirection = SortingDirection.Desc } } } };
                SetSolrShards(query, request.UserId);
                var result = _solrSearcher.Search(solrConfiguration, query);
                if (result?.JsonFacet != null)
                {
                    var searchReportData = _resultParser.ParseFrequentSearchReport(result);
                    if (searchReportData.SearchData.HasItem())
                    {
                        var exportReport = new ExportReport();
                        exportReport.SearchData.AddRange(searchReportData.SearchData);
                        return exportReport;
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the total searches per segment chart data to export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns List of data for export
        /// </returns>
        public ExportReport GetTotalSearchesPerSegmentChartDataToExport(SearchReportRequest request)
        {
            if (request != null)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var query = _queryGenerator.Generate(request);
                query.FilterQueries.AddRange(GetCustomerSegmentFilters());
                query.Facet = new FacetParameters { Facets = GetChartFacetsForCustomerSegment() };
                SetSolrShards(query, request.UserId);
                var result = _solrSearcher.Search(solrConfiguration, query);
                if (result?.JsonFacet != null)
                {
                    return _exportResultParser.ParseTotalSearchesPerSegmentChartData(result);
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the search performance report to export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns List of data for export</returns>
        public ExportReport GetSearchPerformanceReportToExport(SearchReportRequest request)
        {
            if (request != null)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                request.IsApplySearchPerformance = true;
                var query = _queryGenerator.Generate(request);
                query.FilterQueries.AddRange(ReportUtility.GetChartPeriodQuery(request.ReportPeriod));
                query.Facet = new FacetParameters { Facets = ReportUtility.GetChartFacetsForSearchPerformance(request.ReportPeriod) };
                SetSolrShards(query, request.UserId);
                var result = _solrSearcher.Search(solrConfiguration, query);
                if (result?.JsonFacet != null)
                {
                    var searchReportData = _resultParser.ParseSearchPerformanceReport(result, request);
                    if (searchReportData.ChartData.HasItem())
                    {
                        var exportReport = new ExportReport();
                        exportReport.ExportChartData.AddRange(searchReportData.ChartData);
                        if (!string.IsNullOrWhiteSpace(request.ReportOption) && string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                        {
                            exportReport.PreviousYearExportChartData.AddRange(searchReportData.PreviousYearChartData);
                        }
                        return exportReport;
                    }
                }
            }
            return null;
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
            var query = new List<ISolrQuery> { new SolrHasValueQuery(AppUsageIndex.CustomerSegmentUnit), new SolrHasValueQuery(AppUsageIndex.CustomerSegment) };
            return query;
        }

        /// <summary>
        /// Gets the facets.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <returns>
        /// Returns facets 
        /// </returns>
        private static ISolrFacet[] GetFacets(string reportPeriod, bool isApplyUniqueUser)
        {
            return new ISolrFacet[] { GetFacetTimePeriodWise(reportPeriod, isApplyUniqueUser) };
        }

        /// <summary>
        /// Gets the facet time period wise.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <returns>
        /// Returns facet period wise
        /// </returns>
        private static SolrJsonFacet GetFacetTimePeriodWise(string reportPeriod, bool isApplyUniqueUser)
        {
#pragma warning disable IDE0046 // Convert to conditional expression
            if (string.Equals(reportPeriod, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase))
            {
                return new SolrJsonFacet(AppUsageIndex.Year + "," + AppUsageIndex.SearchTypeId, JsonFacetType.Terms)
                {
                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year),
                    SubFacet = new SolrJsonFacet(AppUsageIndex.SearchTypeId, JsonFacetType.Terms)
                    {
                        TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.SearchTypeId),
                        SubFacet = isApplyUniqueUser ? ReportUtility.GetUniqueUserFacet() : null
                    }
                };
            }
#pragma warning restore IDE0046 // Convert to conditional expression

            return new SolrJsonFacet(AppUsageIndex.Year + "," + reportPeriod + "," + AppUsageIndex.SearchTypeId, JsonFacetType.Terms)
            {
                TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year),
                SubFacet = new SolrJsonFacet(reportPeriod, JsonFacetType.Terms)
                {
                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(reportPeriod),
                    SubFacet = new SolrJsonFacet(AppUsageIndex.SearchTypeId, JsonFacetType.Terms)
                    {
                        TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.SearchTypeId),
                        SubFacet = isApplyUniqueUser ? ReportUtility.GetUniqueUserFacet() : null
                    }
                }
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
