using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;
using NewExportRequest = LI.Model.BusinessModel.Reports.SourceUsage.ExportRequest;

namespace LI.BusinessLayer.Report.SourceUsage
{
    /// <summary>
    /// Source usage report exporter class 
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISourceUsageReportExporter" />
    public class SourceUsageReportExporter : BusinessBase, ISourceUsageReportExporter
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
        /// The source usage report export result parser
        /// </summary>
        private readonly ISourceUsageReportExportResultParser _sourceUsageReportExportResultParser;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceUsageReportExporter"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="queryGenerator">The query generator.</param>
        /// <param name="sourceUsageReportExportResultParser">The source usage report export result parser.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        public SourceUsageReportExporter(string subSiteCode, ISolrSearcher solrSearcher, IQueryGenerator queryGenerator, ISourceUsageReportExportResultParser sourceUsageReportExportResultParser, IAppUserRoleRepository appUserRoleRepository)
        {
            _solrSearcher = solrSearcher;
            _queryGenerator = queryGenerator;
            _sourceUsageReportExportResultParser = sourceUsageReportExportResultParser;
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
            _sourceUsageReportExportResultParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _queryGenerator.UiCultureCode = uiCultureCode;
            _sourceUsageReportExportResultParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the export data with all departments.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Source usage report export data
        /// </returns>
        public SourceUsageReportExportData GetExportDataWithAllDepartments(NewExportRequest requestData)
        {
            if (requestData == null) { return null; }
            var totalResult = new SolrResult { JsonFacet = new JsonFacetResult { Facets = new Dictionary<string, JsonFacet>() } };
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeoutForSourceUsageReportExport);
            for (var i = 0; i < 2; i++)
            {
                var query = _queryGenerator.Generate(requestData.SourceUsageReportRequest);
                var getFilterQuery = ReportUtility.GetFilterQueryForDepartmentAndFunction(i.Equals(1) ? DepartmentType.NoDepartment : DepartmentType.All, FunctionType.All);
                if (getFilterQuery != null && getFilterQuery.Count > 0)
                {
                    query.FilterQueries.AddRange(getFilterQuery);
                }
                query.Facet = new FacetParameters { Facets = GetFacets(requestData.SourceUsageReportRequest.ReportPeriod, requestData.SourceUsageReportRequest.IsApplyUniqueUser, false, !i.Equals(1)) };
                SetSolrShards(query, requestData.SourceUsageReportRequest.UserId);
                var result = _solrSearcher.Search(solrConfiguration, query);
                totalResult.JsonFacet.Count += result.JsonFacet.Count;
                totalResult.JsonFacet.Facets.AddRange(result.JsonFacet.Facets);
            }
            var sourceUsages = _sourceUsageReportExportResultParser.ParseSourceUsage(totalResult, requestData);
            if (sourceUsages == null) return null;
            if (sourceUsages.SourceUsageExportData.Count > 1)
            {
                foreach (var item in sourceUsages.SourceUsageExportData.ElementAt(1).Value)
                {
                    AppendSourceUsageExportData(sourceUsages, item);
                }
            }
            return sourceUsages;
        }

        /// <summary>
        /// Gets the export data for publisher.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns source usage data to export
        /// </returns>
        public SourceUsageReportExportData GetExportDataForPublisher(NewExportRequest requestData)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeoutForSourceUsageReportExport);
            if (requestData == null) return null;
            var query = _queryGenerator.Generate(requestData.SourceUsageReportRequest);
            query.Facet = new FacetParameters { Facets = GetFacets(requestData.SourceUsageReportRequest.ReportPeriod, requestData.SourceUsageReportRequest.IsApplyUniqueUser, requestData.IsPublicationTitleAvailable, false) };
            SetSolrShards(query, requestData.SourceUsageReportRequest.UserId);
            var result = _solrSearcher.Search(solrConfiguration, query);
            return (result?.JsonFacet == null) ? null : _sourceUsageReportExportResultParser.ParseSourceUsage(result, requestData);
        }

        /// <summary>
        /// Gets the facets.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <param name="isPublicationTitleAvailable">if set to true it is publication title available.</param>
        /// <param name="isDepartmentWiseFacetPeriod">if set to true it is department wise facet period.</param>
        /// <returns>
        /// Returns facets
        /// </returns>
        private static List<ISolrFacet> GetFacets(string reportPeriod, bool isApplyUniqueUser, bool isPublicationTitleAvailable, bool isDepartmentWiseFacetPeriod)
        {
            return new List<ISolrFacet>
            { string.Equals(reportPeriod, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase)
                ? GetFacetForYear(isApplyUniqueUser, isPublicationTitleAvailable, isDepartmentWiseFacetPeriod)
                : GetFacetPeriodWise(reportPeriod, isApplyUniqueUser, isPublicationTitleAvailable, isDepartmentWiseFacetPeriod)
            };
        }

        /// <summary>
        /// Gets the facet period wise.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <param name="isPublicationTitleAvailable">if set to true it is publication title available.</param>
        /// <param name="isDepartmentWiseFacetPeriod">if set to true it is department wise facet period.</param>
        /// <returns>
        /// Facet according to time period
        /// </returns>
        private static ISolrFacet GetFacetPeriodWise(string reportPeriod, bool isApplyUniqueUser, bool isPublicationTitleAvailable, bool isDepartmentWiseFacetPeriod)
        {
            if (isPublicationTitleAvailable)
            {
                return new SolrJsonFacet(AppUsageIndex.CompanyId, JsonFacetType.Terms)
                {
                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.CompanyId),
                    SubFacet = new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
                    {
                        TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year),
                        SubFacet = SubFacet(reportPeriod, isApplyUniqueUser)
                    }
                };
            }
            return isDepartmentWiseFacetPeriod
                ? new SolrJsonFacet(AppUsageIndex.Department, JsonFacetType.Terms)
                {
                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Department),
                    SubFacet = new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
                    {
                        TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year),
                        SubFacet = SubFacet(reportPeriod, isApplyUniqueUser)
                    }
                }
                : new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
                {
                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year),
                    SubFacet = SubFacet(reportPeriod, isApplyUniqueUser)
                };
        }

        /// <summary>
        /// Subs the facet.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <returns>
        /// Returns Solr json facet
        /// </returns>
        private static SolrJsonFacet SubFacet(string reportPeriod, bool isApplyUniqueUser)
        {
            return new SolrJsonFacet(reportPeriod, JsonFacetType.Terms)
            {
                TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(reportPeriod),
                SubFacet = new SolrJsonFacet(AppUsageIndex.Publisher, JsonFacetType.Terms)
                {
                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Publisher),
                    SubFacet = new SolrJsonFacet(AppUsageIndex.DocumentSource, JsonFacetType.Terms)
                    {
                        TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.DocumentSource),
                        SubFacet = isApplyUniqueUser ? ReportUtility.GetUniqueUserFacet() : null
                    }
                }
            };
        }

        /// <summary>
        /// Gets the facet for year.
        /// </summary>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <param name="isPublicationTitleAvailable">if set to true it is publication title available.</param>
        /// <param name="isDepartmentWiseFacetPeriod">if set to true it is department wise facet period.</param>
        /// <returns>
        /// Facet for year with unique user
        /// </returns>
        private static ISolrFacet GetFacetForYear(bool isApplyUniqueUser, bool isPublicationTitleAvailable, bool isDepartmentWiseFacetPeriod)
        {
            if (isPublicationTitleAvailable)
            {
                return new SolrJsonFacet(AppUsageIndex.CompanyId + "," + AppUsageIndex.UniqueUsers, JsonFacetType.Terms)
                {
                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.CompanyId),
                    SubFacet = new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
                    {
                        TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year),
                        SubFacet = GetSubFacetForYear(isApplyUniqueUser)
                    }
                };
            }
            return isDepartmentWiseFacetPeriod
                ? new SolrJsonFacet(AppUsageIndex.Department + "," + AppUsageIndex.UniqueUsers, JsonFacetType.Terms)
                {
                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Department),
                    SubFacet = new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
                    {
                        TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year),
                        SubFacet = GetSubFacetForYear(isApplyUniqueUser)
                    }
                }
                : new SolrJsonFacet(AppUsageIndex.Year + "," + AppUsageIndex.UniqueUsers, JsonFacetType.Terms)
                {
                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year),
                    SubFacet = GetSubFacetForYear(isApplyUniqueUser)
                };
        }

        /// <summary>
        /// Gets the sub facet for year.
        /// </summary>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <returns>
        /// Returns Solr json facet
        /// </returns>
        private static SolrJsonFacet GetSubFacetForYear(bool isApplyUniqueUser)
        {
            return new SolrJsonFacet(AppUsageIndex.Publisher, JsonFacetType.Terms)
            {
                TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Publisher),
                SubFacet = new SolrJsonFacet(AppUsageIndex.DocumentSource, JsonFacetType.Terms)
                {
                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.DocumentSource),
                    SubFacet = isApplyUniqueUser ? ReportUtility.GetUniqueUserFacet() : null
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
        /// Appends the source usage export data.
        /// </summary>
        /// <param name="sourceUsages">The source usages.</param>
        /// <param name="item">The item.</param>
        private static void AppendSourceUsageExportData(SourceUsageReportExportData sourceUsages, KeyValuePair<string, List<SourceReportExportData>> item)
        {
            if (sourceUsages.SourceUsageExportData.ElementAt(0).Value.ContainsKey(item.Key))
            {
                var sourceUsageData = sourceUsages.SourceUsageExportData.ElementAt(0).Value[item.Key];
                sourceUsageData.AddRange(item.Value);
            }
            else
            {
                sourceUsages.SourceUsageExportData.ElementAt(0).Value.Add(item.Key, item.Value);
            }
        }

        #endregion
    }
}
