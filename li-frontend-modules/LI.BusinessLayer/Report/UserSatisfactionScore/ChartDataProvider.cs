using LI.BusinessLayer.Company;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Data.Repository.Nps;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.UserSatisfactionScore;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.UserSatisfactionScore
{
    /// <summary>
    /// Chart data provider class
    /// </summary>
    public class ChartDataProvider : BusinessBase, IChartDataProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The report unit of work
        /// </summary>
        private readonly IReportUnitOfWork _reportUnitOfWork;

        /// <summary>
        /// The result parser
        /// </summary>
        private readonly IResultParser _resultParser;

        /// <summary>
        /// The NPS feedback campaign statistic repository
        /// </summary>
        private readonly INpsFeedbackCampaignStatisticRepository _npsFeedbackCampaignStatisticRepository;

        /// <summary>
        /// The company list provider
        /// </summary>
        private readonly ICompanyListProvider _companyListProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ChartDataProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="reportUnitOfWork">The report unit of work.</param>
        /// <param name="resultParser">The result parser.</param>
        /// <param name="npsFeedbackCampaignStatisticRepository">The NPS feedback campaign statistic repository.</param>
        /// <param name="companyListProvider">The company list provider.</param>
        public ChartDataProvider(string subSiteCode, ISolrSearcher solrSearcher, IReportUnitOfWork reportUnitOfWork, IResultParser resultParser, INpsFeedbackCampaignStatisticRepository npsFeedbackCampaignStatisticRepository, ICompanyListProvider companyListProvider)
        {
            _solrSearcher = solrSearcher;
            _reportUnitOfWork = reportUnitOfWork;
            _resultParser = resultParser;
            _npsFeedbackCampaignStatisticRepository = npsFeedbackCampaignStatisticRepository;
            _companyListProvider = companyListProvider;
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
            _companyListProvider.SubSiteCode = subSiteCode;
            _resultParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _companyListProvider.UiCultureCode = uiCultureCode;
            _resultParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns data for generating chart
        /// </returns>
        public UserSatisfactionScoreData GetChartData(UserSatisfactionScoreReportRequest request)
        {
            var reportData = new UserSatisfactionScoreData();
            if (request != null)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var query = Generate(request);
                query.Facet = new FacetParameters { Facets = GetChartFacets(request.ReportPeriod) };
                SetSolrShards(query, request.UserId);
                var result = _solrSearcher.Search(solrConfiguration, query);
                if (result?.JsonFacet != null)
                {
                    reportData = _resultParser.ParseReportResult(result, request);
                }
                if (!string.IsNullOrWhiteSpace(request.ReportOption) && string.Equals(request.ReportOption, SearchReportGroup.NpsScore, StringComparison.OrdinalIgnoreCase))
                {
                    var reportPeriods = GetReportPeriod(request.StartDate, request.EndDate, request.ReportPeriod);
                    _npsFeedbackCampaignStatisticRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    var chartData = SetCompanyIds(request) ? _npsFeedbackCampaignStatisticRepository.GetNpsScoreChartData(request.StartDate, request.EndDate, request.CompanyIds, request.ReportPeriod, FeedbackCampaignCode.NPS) : null;
                    SetNpsScoreChartData(reportPeriods, chartData, reportData);
                }
            }
            return reportData;
        }

        /// <summary>
        /// Gets the report period.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Returns the report periods.
        /// </returns>
        private static ICollection<string> GetReportPeriod(DateTime startDate, DateTime endDate, string reportPeriod)
        {
            var generatedReportPeriods = new List<string>();
            if (string.Equals(reportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase))
            {
                generatedReportPeriods.AddRange(ReportUtility.GenerateYearlyReportPeriod(startDate, endDate));
            }
            if (string.Equals(reportPeriod, ReportPeriod.Month, StringComparison.OrdinalIgnoreCase))
            {
                generatedReportPeriods.AddRange(ReportUtility.GetMonthsForExport(startDate, endDate, false));
            }
            if (string.Equals(reportPeriod, ReportPeriod.Quarter, StringComparison.OrdinalIgnoreCase))
            {
                generatedReportPeriods.AddRange(ReportUtility.GetQuartersForExport(startDate, endDate, false));
            }
            if (string.Equals(reportPeriod, ReportPeriod.Week, StringComparison.OrdinalIgnoreCase))
            {
                generatedReportPeriods.AddRange(ReportUtility.GetWeeksForExport(startDate, endDate, false));
            }
            return generatedReportPeriods;
        }

        /// <summary>
        /// Sets the NPS score chart data.
        /// </summary>
        /// <param name="reportPeriods">The report periods.</param>
        /// <param name="chartData">The chart data.</param>
        /// <param name="response">The response.</param>
        private static void SetNpsScoreChartData(ICollection<string> reportPeriods, DataSet chartData, UserSatisfactionScoreData response)
        {
            if (chartData.HasData())
            {
                var npsScoreData = chartData.Tables[0].AsEnumerable();
                foreach (var query in reportPeriods)
                {
                    var data = npsScoreData.FirstOrDefault(item => string.Equals(item["ReportPeriod"].ToString(), query, StringComparison.OrdinalIgnoreCase));
                    response.NpsScoreData.Add(new ChartData { Count = data != null ? ReportUtility.GetNetPromoterScore(data) : (short)0, Name = query });
                }
            }
            else
            {
                var data = new List<ChartData>();
                reportPeriods.ToList().ForEach(x =>
                {
                    data.Add(new ChartData { Count = 0, Name = x });
                });
                response.NpsScoreData.AddRange(data);
            }
        }

        /// <summary>
        /// Generates the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns solr query to get data
        /// </returns>
        private QueryBuilder Generate(UserSatisfactionScoreReportRequest requestData)
        {
            QueryBuilder queryBuilder = null;
            if (requestData != null)
            {
                ISolrQuery solrQuery = requestData.CompanyIds.HasItem() ? new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, requestData.CompanyIds.Select(q => q.ToString(CultureInfo.InvariantCulture))) : SolrQuery.All;
                queryBuilder = new QueryBuilder(solrQuery)
                {
                    Rows = 0,
                    Start = 0,
                    FilterQueries = GetFilterQueries(requestData)
                };
            }
            return queryBuilder;
        }

        /// <summary>
        /// Gets the filter queries.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns filter list 
        /// </returns>
        private List<ISolrQuery> GetFilterQueries(UserSatisfactionScoreReportRequest requestData)
        {
            var filterQueries = new List<ISolrQuery>();
            if (requestData.CustomerSegmentIds.HasItem())
            {
                var customerSegmentNames = _reportUnitOfWork.CustomerSegmentRepository.GetCustomerSegmentNames(requestData.CustomerSegmentIds);
                if (customerSegmentNames.HasItem())
                {
                    filterQueries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.CustomerSegment, customerSegmentNames));
                }
            }
            else if (requestData.CustomerSegmentUnitIds.HasItem() && !requestData.CustomerSegmentIds.HasItem())
            {
                var customerSegmentUnitNames = _reportUnitOfWork.CustomerSegmentUnitRepository.GetCustomerSegmentUnitNames(requestData.CustomerSegmentUnitIds);
                if (customerSegmentUnitNames.HasItem())
                {
                    filterQueries.Add(new SolrMultipleValueFieldQuery(AppUsageIndex.CustomerSegmentUnit, customerSegmentUnitNames));
                }
            }
            filterQueries.Add(new SolrFieldQuery(AppUsageIndex.EventId, EventType.SearchSessionScore.ToString(CultureInfo.InvariantCulture)));
            filterQueries.AddRange(ReportUtility.GetFilterQueryForDateTimeRange(requestData.StartDate, requestData.EndDate, requestData.ReportOption));
            filterQueries.AddRange(ReportUtility.GetChartPeriodQuery(requestData.ReportPeriod));
            return filterQueries;
        }

        /// <summary>
        /// Sets the solr shards.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        private void SetSolrShards(QueryBuilder queryBuilder, int loggedInUserId)
        {
            var userRoles = _reportUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(loggedInUserId);
            if (userRoles.Contains(UserRole.LegalIntelligenceAdministrator))
            {
                var shards = SolrUrlProvider.GetLoggingIndexShards(SubSiteCode);
                if (shards.Count > 0)
                {
                    queryBuilder.ShardParameters = new ShardParameters(ShardSeparator.Combine, shards);
                }
            }
        }

        /// <summary>
        /// Gets the chart facets.
        /// </summary>
        /// <param name="facetValue">The facet value.</param>
        /// <returns>
        /// Returns facets for chart
        /// </returns>
        private static ISolrFacet[] GetChartFacets(string facetValue)
        {
            return new ISolrFacet[]
            {
                    new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
                    {
                        TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year),
                        SubFacet = !string.Equals(facetValue, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase) ? new SolrJsonFacet(facetValue, JsonFacetType.Terms) { TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(facetValue), SubFacet = GetAverageSatisfactionScoreFacet() } : GetAverageSatisfactionScoreFacet()
                    }
            };
        }

        /// <summary>
        /// Gets the average response time facet.
        /// </summary>
        /// <returns>
        /// Returns Solr json facet
        /// </returns>
        private static SolrJsonFacet GetAverageSatisfactionScoreFacet()
        {
            return new SolrJsonFacet(AppUsageIndex.AverageSatisfactionScore, JsonFacetType.Function)
            {
                SolrFunction = "avg(SatisfactionScore)"
            };
        }

        /// <summary>
        /// Sets the company ids.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true if any company exist; otherwise false.
        /// </returns>
        private bool SetCompanyIds(UserSatisfactionScoreReportRequest request)
        {
            var isCompanyExist = false;
            if (request != null)
            {
                if (!request.CompanyIds.HasItem())
                {
                    if (request.CustomerSegmentIds.HasItem())
                    {
                        var companiesUniqueIds = _companyListProvider.GetCompanyIdsByCustomerSegmentIds(request.CustomerSegmentIds);
                        if (companiesUniqueIds.HasItem())
                        {
                            request.CompanyIds.AddRange(companiesUniqueIds);
                            isCompanyExist = true;
                        }
                    }
                    else if (request.CustomerSegmentUnitIds.HasItem())
                    {
                        var companiesUniqueIds = _companyListProvider.GetCompanyIdsByCustomerSegmentUnitIds(request.CustomerSegmentUnitIds);
                        if (companiesUniqueIds.HasItem())
                        {
                            request.CompanyIds.AddRange(companiesUniqueIds);
                            isCompanyExist = true;
                        }
                    }
                    else
                    {
                        isCompanyExist = true;
                    }
                }
                else
                {
                    isCompanyExist = true;
                }
            }
            return isCompanyExist;
        }

        #endregion
    }
}
