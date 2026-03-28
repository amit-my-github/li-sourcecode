using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Report.SourceUsage
{
    /// <summary>
    /// Drill down class
    /// </summary>
    public class Drilldown : BusinessBase, IDrilldown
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

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Drilldown" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="queryGenerator">The query generator.</param>
        /// <param name="chartResultParser">The chart result parser.</param>
        public Drilldown(string subSiteCode, ISolrSearcher solrSearcher, IQueryGenerator queryGenerator, IChartResultParser chartResultParser)
        {
            _solrSearcher = solrSearcher;
            _queryGenerator = queryGenerator;
            _chartResultParser = chartResultParser;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the old drilldown data.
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
        /// Gets the drill down data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns application usage drill down data
        /// </returns>
        public SourceUsageReportData GetDrilldownData(SourceUsageReportRequest requestData)
        {
            if (requestData == null)
            {
                return null;
            }
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var query = _queryGenerator.Generate(requestData);
            var filterQueries = ReportUtility.GetFilterQueryForReportPeriod(requestData.ReportPeriod, requestData.FilterQueryData.ToList());
            if (filterQueries != null && filterQueries.Count > 0)
            {
                ((List<ISolrQuery>)query.FilterQueries).AddRange(filterQueries);
            }
            query.Facet = new FacetParameters { Facets = ReportUtility.GetDrilldownFacets(requestData.ReportPeriod) };
            var result = _solrSearcher.Search(solrConfiguration, query);
            if (result != null && result.JsonFacet != null)
            {
                return _chartResultParser.ParseSourceUsageDrilldown(result, requestData.ReportPeriod, requestData.IsPublisher);
            }
            return null;
        }

        #endregion
    }
}