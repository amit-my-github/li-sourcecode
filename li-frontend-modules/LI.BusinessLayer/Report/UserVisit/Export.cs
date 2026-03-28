using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.UserVisit
{
    /// <summary>
    /// Export class
    /// </summary>
    public class Export : BusinessBase, IExport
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
        /// The export result parser
        /// </summary>
        private readonly IExportUserVisitResultParser _exportResultParser;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Export"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="queryGenerator">The query generator.</param>
        /// <param name="exportResultParser">The export result parser.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        public Export(string subSiteCode, ISolrSearcher solrSearcher, IQueryGenerator queryGenerator, IExportUserVisitResultParser exportResultParser, IAppUserRoleRepository appUserRoleRepository)
        {
            _solrSearcher = solrSearcher;
            _queryGenerator = queryGenerator;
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
            _exportResultParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the export data for Segment.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns usage data to export
        /// </returns>
        public UserVisitReportExportData GetExportDataForSegment(ExportRequest requestData)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeoutForSourceUsageReportExport);
            if (requestData == null) return null;
            var query = _queryGenerator.Generate(requestData.UserVisitReportRequest);
            query.Facet = new FacetParameters { Facets = GetFacets(!string.Equals(requestData.UserVisitReportRequest.ReportPeriod, AppUsageIndex.Week, StringComparison.OrdinalIgnoreCase)) };
            SetSolrShards(query, requestData.UserVisitReportRequest.UserId);
            var result = _solrSearcher.Search(solrConfiguration, query);
            if (result == null || result.JsonFacet == null) return null;
            return _exportResultParser.ParseVisitUsage(result, requestData);
        }

        /// <summary>
        /// Gets the export data for Segment with all departments.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns usage report export data
        /// </returns>
        public UserVisitReportExportData GetExportDataForSegmentWithAllDepartments(ExportRequest requestData)
        {
            if (requestData == null) return null;
           var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeoutForSourceUsageReportExport);
            var query = _queryGenerator.Generate(requestData.UserVisitReportRequest);
            requestData.UserVisitReportRequest.DepartmentName = DepartmentType.All;
            query.Facet = new FacetParameters { Facets = GetFacets(!string.Equals(requestData.UserVisitReportRequest.ReportPeriod, AppUsageIndex.Week, StringComparison.OrdinalIgnoreCase)) };
            SetSolrShards(query, requestData.UserVisitReportRequest.UserId);
            var result = _solrSearcher.Search(solrConfiguration, query);
            if (result == null || result.JsonFacet == null) return null;
            return _exportResultParser.ParseVisitUsage(result, requestData);
        }

        /// <summary>
        /// Gets the facets.
        /// </summary>
        /// <param name="isMonthReport">true if month report otherwise false</param>
        /// <returns>
        /// Returns facets
        /// </returns>
        private List<ISolrFacet> GetFacets(bool isMonthReport)
        {
            var facets = new List<ISolrFacet>();
            if (isMonthReport)
            {
                facets.Add(GetFacetPeriodWise(AppUsageIndex.Month));
                facets.Add(GetFacetForYear());
            }
            else
            {
                facets.Add(GetFacetPeriodWise(AppUsageIndex.Week));
            }
            return facets;
        }

        /// <summary>
        /// Gets the facet period wise.
        /// </summary>
        /// <param name="timePeriod">The time period.</param>
        /// <returns>
        /// Facet according to time period
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        private ISolrFacet GetFacetPeriodWise(string timePeriod)
        {
            return new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
            {
                TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year),
                SubFacet = SubFacet(timePeriod)
            };
        }

        /// <summary>
        /// Subs the facet.
        /// </summary>
        /// <param name="timePeriod">The time period.</param>
        /// <returns>
        /// Returns Solr json facet
        /// </returns>
        private static SolrJsonFacet SubFacet(string timePeriod)
        {
            return new SolrJsonFacet(timePeriod, JsonFacetType.Terms)
            {
                TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(timePeriod),
                SubFacet = new SolrJsonFacet(AppUsageIndex.CustomerSegment, JsonFacetType.Terms)
                {
                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.CustomerSegment),
                    SubFacet = ReportUtility.GetUniqueUserFacet()
                }
            };
        }

        /// <summary>
        /// Gets the facet for year.
        /// </summary>
        /// <returns>
        /// Facet for year with unique user
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        private ISolrFacet GetFacetForYear()
        {
            return new SolrJsonFacet(AppUsageIndex.Year + "," + AppUsageIndex.UniqueUsers, JsonFacetType.Terms)
            {
                TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year),
                SubFacet = GetSubFacetForYear()
            };
        }

        /// <summary>
        /// Gets the sub facet for year.
        /// </summary>
        /// <returns>
        /// Returns Solr json facet
        /// </returns>
        private static SolrJsonFacet GetSubFacetForYear()
        {
            return new SolrJsonFacet(AppUsageIndex.CustomerSegment, JsonFacetType.Terms)
            {
                TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.CustomerSegment),
                SubFacet = ReportUtility.GetUniqueUserFacet()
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