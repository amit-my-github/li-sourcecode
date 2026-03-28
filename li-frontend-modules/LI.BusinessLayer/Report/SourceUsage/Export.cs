using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.SourceUsage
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
        private readonly IExportResultParser _exportResultParser;

        /// <summary>
        /// The publication title is available or not
        /// </summary>
        private bool _isPublicationTitleAvailable;

        /// <summary>
        /// The facet period is department wise or not
        /// </summary>
        private bool _isDepartmentWiseFacetPeriod;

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
        public Export(string subSiteCode, ISolrSearcher solrSearcher, IQueryGenerator queryGenerator, IExportResultParser exportResultParser, IAppUserRoleRepository appUserRoleRepository)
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
        /// Gets the export data for publisher.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns source usage data to export
        /// </returns>
        public SourceUsageReportExportData GetExportDataForPublisher(ExportRequest requestData)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            var solrTime = 0;
            try
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeoutForSourceUsageReportExport);
                if (requestData == null) return null;
                var query = _queryGenerator.Generate(requestData.SourceUsageReportRequest);
                _isPublicationTitleAvailable = requestData.IsPublicationTitleAvailable;
                query.Facet = new FacetParameters { Facets = GetFacets(requestData.SourceUsageReportRequest.ReportPeriod) };
                SetSolrShards(query, requestData.SourceUsageReportRequest.UserId);
                var result = _solrSearcher.Search(solrConfiguration, query);
                solrTime = result?.Header?.QueryTime ?? 0;
                return result?.JsonFacet == null ? null : _exportResultParser.ParseSourceUsage(result, requestData);
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Debug("SourceUsageLog - [GetExportDataForPublisher]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture) + " [SolrTime]: " + solrTime.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Gets the export data for publisher with all departments.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Source usage report export data
        /// </returns>
        public SourceUsageReportExportData GetExportDataForPublisherWithAllDepartments(ExportRequest requestData)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            var solrTime = 0;
            try
            {
                if (requestData == null) return null;
                _isDepartmentWiseFacetPeriod = true;
                _isPublicationTitleAvailable = false;
                var totalResult = new SolrResult { JsonFacet = new JsonFacetResult { Facets = new Dictionary<string, JsonFacet>() } };
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeoutForSourceUsageReportExport);
                for (var i = 0; i < 2; i++)
                {
                    if (i.Equals(1))
                    {
                        requestData.SourceUsageReportRequest.DepartmentName = DepartmentType.NoDepartment;
                        _isDepartmentWiseFacetPeriod = false;
                    }
                    var query = _queryGenerator.Generate(requestData.SourceUsageReportRequest);
                    requestData.SourceUsageReportRequest.DepartmentName = DepartmentType.All;
                    query.Facet = new FacetParameters { Facets = GetFacets(requestData.SourceUsageReportRequest.ReportPeriod) };
                    SetSolrShards(query, requestData.SourceUsageReportRequest.UserId);
                    var result = _solrSearcher.Search(solrConfiguration, query);
                    solrTime += result.Header?.QueryTime ?? 0;
                    totalResult.JsonFacet.Count = totalResult.JsonFacet.Count + result.JsonFacet.Count;
                    totalResult.JsonFacet.Facets.AddRange(result.JsonFacet.Facets);
                }
                var sourceUsages = _exportResultParser.ParseSourceUsage(totalResult, requestData);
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
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Debug("SourceUsageLog - [GetExportDataForPublisherWithAllDepartments]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture) + " [SolrTime]: " + solrTime.ToString(CultureInfo.InvariantCulture));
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

        /// <summary>
        /// Gets the facets.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Returns facets
        /// </returns>
        private List<ISolrFacet> GetFacets(string reportPeriod)
        {
            return new List<ISolrFacet>
            {
                string.Equals(reportPeriod, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase) ? GetFacetForYear() : GetFacetPeriodWise(reportPeriod)
            };
        }

        /// <summary>
        /// Gets the facet period wise.
        /// </summary>
        /// <param name="timePeriod">The time period.</param>
        /// <returns>
        /// Facet according to time period
        /// </returns>
        private ISolrFacet GetFacetPeriodWise(string timePeriod)
        {
            if (_isPublicationTitleAvailable)
            {
                return new SolrJsonFacet(AppUsageIndex.CompanyId, JsonFacetType.Terms)
                {
                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.CompanyId),
                    SubFacet = new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
                    {
                        TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year),
                        SubFacet = SubFacet(timePeriod)
                    }
                };
            }
            if (_isDepartmentWiseFacetPeriod)
            {
                return new SolrJsonFacet(AppUsageIndex.Department, JsonFacetType.Terms)
                {
                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Department),
                    SubFacet = new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
                    {
                        TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year),
                        SubFacet = SubFacet(timePeriod)
                    }
                };
            }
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
                SubFacet = new SolrJsonFacet(AppUsageIndex.Publisher, JsonFacetType.Terms)
                {
                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Publisher),
                    SubFacet = new SolrJsonFacet(AppUsageIndex.DocumentSource, JsonFacetType.Terms)
                    {
                        TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.DocumentSource),
                        SubFacet = ReportUtility.GetUniqueUserFacet()
                    }
                }
            };
        }

        /// <summary>
        /// Gets the facet for year.
        /// </summary>
        /// <returns>
        /// Facet for year with unique user
        /// </returns>
        private ISolrFacet GetFacetForYear()
        {
            if (_isPublicationTitleAvailable)
            {
                return new SolrJsonFacet(AppUsageIndex.CompanyId + "," + AppUsageIndex.UniqueUsers, JsonFacetType.Terms)
                {
                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.CompanyId),
                    SubFacet = new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
                    {
                        TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year),
                        SubFacet = GetSubFacetForYear()
                    }
                };
            }
            if (_isDepartmentWiseFacetPeriod)
            {
                return new SolrJsonFacet(AppUsageIndex.Department + "," + AppUsageIndex.UniqueUsers, JsonFacetType.Terms)
                {
                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Department),
                    SubFacet = new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
                    {
                        TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year),
                        SubFacet = GetSubFacetForYear()
                    }
                };
            }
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
            return new SolrJsonFacet(AppUsageIndex.Publisher, JsonFacetType.Terms)
            {
                TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Publisher),
                SubFacet = new SolrJsonFacet(AppUsageIndex.DocumentSource, JsonFacetType.Terms)
                {
                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.DocumentSource),
                    SubFacet = ReportUtility.GetUniqueUserFacet()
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

        #endregion
    }
}