using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;

namespace LI.BusinessLayer.Report.ApplicationUsage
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
        /// The _export result parser
        /// </summary>
        private readonly IExportResultParser _exportResultParser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceUsage.Export" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="queryGenerator">The query generator.</param>
        /// <param name="exportResultParser">The export result parser.</param>
        public Export(string subSiteCode, ISolrSearcher solrSearcher, IQueryGenerator queryGenerator, IExportResultParser exportResultParser)
        {
            _solrSearcher = solrSearcher;
            _queryGenerator = queryGenerator;
            _exportResultParser = exportResultParser;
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
        /// Gets the application data to export.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns application usage data to export
        /// </returns>
        public ExportReportData GetApplicationDataToExport(ApplicationUsageReportRequest requestData)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var query = _queryGenerator.Generate(requestData);
            query.Facet = new FacetParameters { Facets = GetFacets() };
            var result = _solrSearcher.Search(solrConfiguration, query);
            if (result != null && result.JsonFacet != null)
            {
                return _exportResultParser.Parse(result);
            }
            return null;
        }

        /// <summary>
        /// Gets the facets.
        /// </summary>
        /// <returns>
        /// Returns facets 
        /// </returns>
        private static ISolrFacet[] GetFacets()
        {
            return new ISolrFacet[]
                {
                    GetFacetTimePeriodWise(AppUsageIndex.Week),
                    GetFacetTimePeriodWise(AppUsageIndex.Month),
                    GetFacetTimePeriodWise(AppUsageIndex.Quarter),
                    GetFacetTimePeriodWise(AppUsageIndex.Year)
                };
        }

        /// <summary>
        /// Gets the facet time period wise.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Returns facet period wise
        /// </returns>
        private static SolrJsonFacet GetFacetTimePeriodWise(string reportPeriod)
        {
            if (string.Equals(reportPeriod, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase))
            {
                return new SolrJsonFacet(AppUsageIndex.Year + "," + AppUsageIndex.SearchTypeId, JsonFacetType.Terms)
                 {
                     TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year),
                     SubFacet = new SolrJsonFacet(AppUsageIndex.SearchTypeId, JsonFacetType.Terms)
                        {
                            TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.SearchTypeId),
                            SubFacet = ReportUtility.GetUniqueUserFacet()
                        }
                 };
            }

            return new SolrJsonFacet(AppUsageIndex.Year + "," + reportPeriod + "," + AppUsageIndex.SearchTypeId, JsonFacetType.Terms)
                 {
                     TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.Year),
                     SubFacet = new SolrJsonFacet(reportPeriod, JsonFacetType.Terms)
                         {
                             TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(reportPeriod),
                             SubFacet = new SolrJsonFacet(AppUsageIndex.SearchTypeId, JsonFacetType.Terms)
                                {
                                    TermsFacetParameters = ReportUtility.GetJsonTermsFacetParameters(AppUsageIndex.SearchTypeId),
                                    SubFacet = ReportUtility.GetUniqueUserFacet()
                                }
                         }
                 };
        }

        #endregion
    }
}