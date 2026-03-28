using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports.AutoComplete;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Report.AutoComplete
{
    /// <summary>
    /// Automatic complete report chart provider class
    /// </summary>
    public class AutoCompleteReportChartProvider : BusinessBase, IAutoCompleteReportChartProvider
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
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoCompleteReportChartProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="queryGenerator">The query generator.</param>
        /// <param name="resultParser">The result parser.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        public AutoCompleteReportChartProvider(string subSiteCode, ISolrSearcher solrSearcher, IQueryGenerator queryGenerator, IResultParser resultParser, IAppUserRoleRepository appUserRoleRepository)
        {
            _solrSearcher = solrSearcher;
            _queryGenerator = queryGenerator;
            _resultParser = resultParser;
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
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        public AutoCompleteReportData GetChartData(AutoCompleteReportRequest request)
        {
            if (request == null)
            {
                return new AutoCompleteReportData();
            }
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var query = _queryGenerator.Generate(request);
            query.FilterQueries.AddRange(GetChartPeriodQuery(request.ReportPeriod, AppUsageIndex.AutoCompleteCategory));
            query.Facet = new FacetParameters { Facets = ReportUtility.GetChartFacetsForAutoComplete(request.ReportPeriod, AppUsageIndex.AutoCompleteCategory) };
            SetSolrShards(query, request.UserId);
            var result = _solrSearcher.Search(solrConfiguration, query);
            if (result?.JsonFacet == null)
            {
                return new AutoCompleteReportData();
            }
            var resultParser = _resultParser.ParseTotalClicksReport(result, request);
            var category = GetAutoCompleteReportFromSolr(solrConfiguration, AppUsageIndex.AutoCompleteCategory);
            resultParser.Categories.AddRange(category);
            return resultParser;
        }

        /// <summary>
        /// Gets the position clicked histogram chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        public AutoCompleteReportData GetPositionClickedHistogramChartData(AutoCompleteReportRequest request)
        {
            if (request == null)
            {
                return new AutoCompleteReportData();
            }
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var query = _queryGenerator.Generate(request);
            query.FilterQueries.AddRange(GetChartPeriodQuery(request.ReportPeriod, AppUsageIndex.AutoCompleteResultPosition));
            query.Facet = new FacetParameters { Facets = ReportUtility.GetChartFacetsForAutoComplete(request.ReportPeriod, AppUsageIndex.AutoCompleteResultPosition) };
            SetSolrShards(query, request.UserId);
            var result = _solrSearcher.Search(solrConfiguration, query);
            return result?.JsonFacet != null ? _resultParser.ParsePositionClickedHistogramReport(result, request) : new AutoCompleteReportData();
        }

        /// <summary>
        /// Gets the unique users report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        public AutoCompleteReportData GetUniqueUsersReport(AutoCompleteReportRequest request)
        {
            if (request == null)
            {
                return new AutoCompleteReportData();
            }
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var query = _queryGenerator.Generate(request);
            query.FilterQueries.AddRange(GetChartPeriodQuery(request.ReportPeriod, AppUsageIndex.AutoCompleteCategory));
            query.Facet = new FacetParameters { Facets = ReportUtility.GetChartFacetsForAutoCompleteUniqueUser(request.ReportPeriod, AppUsageIndex.AutoCompleteCategory) };
            SetSolrShards(query, request.UserId);
            var result = _solrSearcher.Search(solrConfiguration, query);
            if (result?.JsonFacet == null)
            {
                return new AutoCompleteReportData();
            }
            var resultParser = _resultParser.ParseUniqueUsersReport(result, request);
            var category = GetAutoCompleteReportFromSolr(solrConfiguration, AppUsageIndex.AutoCompleteCategory);
            resultParser.Categories.AddRange(category);
            return resultParser;
        }

        /// <summary>
        /// Gets the total keystrokes saved chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        public AutoCompleteReportData GetTotalKeystrokesSavedChartData(AutoCompleteReportRequest request)
        {
            AutoCompleteReportData autoCompleteReportData = null;
            if (request != null)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var query = _queryGenerator.Generate(request);
                query.FilterQueries.AddRange(GetChartPeriodQuery(request.ReportPeriod, AppUsageIndex.AutoCompleteKeystrokesSaved));
                query.Facet = new FacetParameters { Facets = ReportUtility.GetChartFacetsForAutoCompleteWithKeystrokesSaved(request.ReportPeriod) };
                SetSolrShards(query, request.UserId);
                var result = _solrSearcher.Search(solrConfiguration, query);
                if (result?.JsonFacet != null)
                {
                    autoCompleteReportData = _resultParser.ParseTotalKeystrokesSavedResult(result, request);
                }
            }
            return autoCompleteReportData;
        }

        /// <summary>
        /// Gets the chart period query.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="fieldName">Name of the field.</param>
        /// <returns>
        /// Returns filter queries for time period
        /// </returns>
        private static List<ISolrQuery> GetChartPeriodQuery(string reportPeriod, string fieldName)
        {
            return new List<ISolrQuery> { new SolrHasValueQuery(AppUsageIndex.Year), new SolrHasValueQuery(reportPeriod), new SolrHasValueQuery(fieldName) };
        }

        /// <summary>
        /// Gets the automatic complete report from solr.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="fieldName">Name of the field.</param>
        /// <returns>
        /// Returns the automatic complete report List.
        /// </returns>
        private ICollection<string> GetAutoCompleteReportFromSolr(SolrConfiguration configuration, string fieldName)
        {
            var query = _queryGenerator.GetFacetsQuery(fieldName);
            var result = _solrSearcher.Search(configuration, query);
            return ParseSearchResult(result, fieldName);
        }

        /// <summary>
        /// Parses the search result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="appUsageIndex">Index of the application usage.</param>
        /// <returns>
        /// Returns the List of the  automatic complete category from solr.
        /// </returns>
        private ICollection<string> ParseSearchResult(SolrResult result, string appUsageIndex)
        {
            var autoCompleteCategoryList = new List<string>();
            if (result != null && result.FacetFields != null && result.FacetFields.Count > 0 && result.FacetFields.ContainsKey(appUsageIndex))
            {
                var solrFacetData = result.FacetFields[appUsageIndex].Where(item => !string.IsNullOrWhiteSpace(item.Key)).ToList();
                if (solrFacetData.Any())
                {
                    autoCompleteCategoryList = solrFacetData.Select(keyValuePair => AutoCompleteCategoryProvider.GetCategoryText(keyValuePair.Key, UiCultureCode)).Distinct().ToList();
                }
            }
            return autoCompleteCategoryList;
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
