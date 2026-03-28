using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Reports.GeneralReport;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.General
{
    /// <summary>
    /// Chart data provider class.
    /// </summary>
    public class ChartDataProvider : BusinessBase, IChartDataProvider
    {
        #region Member variables

        /// <summary>
        /// The sub-site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The chart result parser
        /// </summary>
        private readonly IGeneralReportResultParser _generalReportResultParser;

        /// <summary>
        /// The report unit of work
        /// </summary>
        private readonly IReportUnitOfWork _reportUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ChartDataProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="generalReportResultParser">The general report result parser.</param>
        /// <param name="reportUnitOfWork">The report unit of work.</param>
        public ChartDataProvider(string subSiteCode, ISubSiteInformation subSiteInformation, ISolrSearcher solrSearcher, IGeneralReportResultParser generalReportResultParser, IReportUnitOfWork reportUnitOfWork)
        {
            _subSiteInformation = subSiteInformation;
            _solrSearcher = solrSearcher;
            _generalReportResultParser = generalReportResultParser;
            _reportUnitOfWork = reportUnitOfWork;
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
            _generalReportResultParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _generalReportResultParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns data for generating chart
        /// </returns>
        public GeneralReportData GetChartData(GeneralReportRequest request)
        {
            GeneralReportData reportData = null;
            if (request != null)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var query = Generate(request);
                query.Facet = new FacetParameters { Facets = ReportUtility.GetChartFacetsForSearch(request.ReportPeriod, request.IsApplyUniqueUser) };
                SetSolrShards(query, request.UserId);
                var result = _solrSearcher.Search(solrConfiguration, query);
                if (result?.JsonFacet != null)
                {
                    reportData = _generalReportResultParser.ParseGeneralReport(result, request);
                }
            }
            return reportData;
        }

        /// <summary>
        /// Generates the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns solr query to get data</returns>
        private QueryBuilder Generate(GeneralReportRequest requestData)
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
        private List<ISolrQuery> GetFilterQueries(GeneralReportRequest requestData)
        {
            var filterQueries = new List<ISolrQuery>();
            var subSites = GetSubSites(requestData.SubSiteId);
            if (subSites.HasItem())
            {
                filterQueries.Add(ReportUtility.GetFilterQueryForSites(subSites));
            }
            if (requestData.ApplicationId.HasValue && requestData.ApplicationId.Value != 0)
            {
                filterQueries.Add(ReportUtility.GetFilterQueryForApplicationId(requestData.ApplicationId.Value));
            }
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
            filterQueries.AddRange(GetFilterQueryForEventIdsAndSearchTypeIds(requestData));
            filterQueries.AddRange(ReportUtility.GetFilterQueryForDateTimeRange(requestData.StartDate, requestData.EndDate, requestData.ReportOption));
            filterQueries.AddRange(ReportUtility.GetChartPeriodQuery(requestData.ReportPeriod));
            return filterQueries;
        }

        /// <summary>
        /// Get filters the query for search type ids.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns facet query for search types
        /// </returns>
        private static IEnumerable<ISolrQuery> GetFilterQueryForEventIdsAndSearchTypeIds(GeneralReportRequest request)
        {
            var query = new List<ISolrQuery>();
            SolrMultipleValueFieldQuery eventIdFilterQuery = null;
            SolrMultipleValueFieldQuery searchTypeIdFilterQuery = null;
            if (request.EventId.Count > 0)
            {
                eventIdFilterQuery = new SolrMultipleValueFieldQuery(AppUsageIndex.EventId, request.EventId.Select(x => x.ToString(CultureInfo.InvariantCulture)));
            }
            if (request.SearchTypeId.Count > 0)
            {
                searchTypeIdFilterQuery = new SolrMultipleValueFieldQuery(AppUsageIndex.SearchTypeId, request.SearchTypeId.Select(x => x.ToString(CultureInfo.InvariantCulture)));
            }
            query.AddRange(new List<ISolrQuery> { new SolrMultipleCriteriaQuery(new List<ISolrQuery> { eventIdFilterQuery, searchTypeIdFilterQuery }, QueryOperator.And) });
            return query;
        }

        /// <summary>
        /// Gets the sub sites.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns sub sites.
        /// </returns>
        private ICollection<string> GetSubSites(int? subSiteId)
        {
            return subSiteId.HasValue && subSiteId.Value > 0 ? new List<string> { subSiteId.Value.ToString(CultureInfo.InvariantCulture) } : _subSiteInformation.GetAllSubSites().Select(item => item.Id.ToString(CultureInfo.InvariantCulture)).ToList();
        }

        /// <summary>
        /// Sets the solr shards.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        private void SetSolrShards(QueryBuilder queryBuilder, int loggedInUserId)
        {
            var userRoles = _reportUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(loggedInUserId);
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
