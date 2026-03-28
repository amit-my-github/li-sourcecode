using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.GeneralReport;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.General
{
    /// <summary>
    /// General report result parser class.
    /// </summary>
    public class GeneralReportResultParser : BusinessBase, IGeneralReportResultParser
    {

        #region Member variables

        /// <summary>
        /// The empty facet filler
        /// </summary>
        private readonly IEmptyFacetFiller _emptyFacetFiller;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralReportResultParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="emptyFacetFiller">The empty facet filler.</param>
        public GeneralReportResultParser(string subSiteCode, IEmptyFacetFiller emptyFacetFiller)
        {
            _emptyFacetFiller = emptyFacetFiller;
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
            _emptyFacetFiller.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _emptyFacetFiller.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Parses the search report.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        public GeneralReportData ParseGeneralReport(SolrResult result, GeneralReportRequest requestData)
        {
            var generalReportData = new GeneralReportData();
            if (requestData != null && result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                if (!string.IsNullOrWhiteSpace(requestData.ReportOption) && string.Equals(requestData.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                {
                    var jsonFacetResultForPreviousYear = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, JsonFacet>>(Newtonsoft.Json.JsonConvert.SerializeObject(result.JsonFacet.Facets));
                    FillEmptyPeriods(ref jsonFacetResultForPreviousYear, requestData.StartDate.AddYears(-1).Date, requestData.EndDate.AddYears(-1).Date, requestData.ReportPeriod);
                    GenerateSearchReportChartData(jsonFacetResultForPreviousYear, requestData.ReportPeriod, requestData.IsApplyUniqueUser, generalReportData, true);
                }
                var jsonFacetResult = result.JsonFacet.Facets;
                FillEmptyPeriods(ref jsonFacetResult, requestData.StartDate.Date, requestData.EndDate.Date, requestData.ReportPeriod);
                GenerateSearchReportChartData(jsonFacetResult, requestData.ReportPeriod, requestData.IsApplyUniqueUser, generalReportData, false);
            }
            return generalReportData;
        }

        /// <summary>
        /// Fills the empty periods.
        /// </summary>
        /// <param name="facets">The facets.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="period">The period.</param>
        private void FillEmptyPeriods(ref Dictionary<string, JsonFacet> facets, DateTime startDate, DateTime endDate, string period)
        {
            var facetNew = new Dictionary<string, JsonFacet>();
            var facet = new JsonFacet();
            var parentData = new Dictionary<string, int>();
            var periodData = ReportUtility.GetPeriodData(startDate, endDate);
            if (facets.Count > 0 && facets.Keys.Count > 0)
            {
                var key = facets.Keys.ElementAt(0);
                if (string.Equals(key, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase))
                {
                    var revisedData = new List<JsonFacetBucket>();
                    if (facets[key].Buckets.Count > 0)
                    {
                        revisedData.AddRange(_emptyFacetFiller.RefillFacets(periodData[ReportUtility.StartYear], periodData[ReportUtility.EndYear], key, facets, periodData, parentData, period));
                    }
                    facet.Buckets = revisedData;
                    facetNew.Add(key, facet);
                }
                else
                {
                    facetNew = facets;
                }
            }
            facets = facetNew;
        }

        /// <summary>
        /// Gets the total and unique user data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="timeInterval">The time interval.</param>
        /// <returns>
        /// total count according to report period
        /// </returns>
        private static List<Dictionary<string, string>> GetTotalAndUniqueUserData(Dictionary<string, JsonFacet> facetPivots, string timeInterval)
        {
            var chartData = new List<Dictionary<string, string>>();
            if (facetPivots != null && facetPivots.Count > 0)
            {
                chartData.AddRange(timeInterval.Equals(AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase) ? ReportUtility.GetYearWiseChartData(facetPivots) : ReportUtility.GetPeriodWiseChartData(facetPivots));
            }
            return chartData;
        }

        /// <summary>
        /// Generates the search report chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="timeInterval">The time interval.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <param name="generalReportData">The general report data.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private static void GenerateSearchReportChartData(Dictionary<string, JsonFacet> facetPivots, string timeInterval, bool isApplyUniqueUser, GeneralReportData generalReportData, bool isPreviousYearOption)
        {
            var data = GetTotalAndUniqueUserData(facetPivots, timeInterval);
            SetSearchChartData(data, isApplyUniqueUser, generalReportData, isPreviousYearOption);
        }

        /// <summary>
        /// Gets the search chart data.
        /// </summary>
        /// <param name="chartData">The chart data.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <param name="generalReportData">The general report data.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private static void SetSearchChartData(IReadOnlyList<Dictionary<string, string>> chartData, bool isApplyUniqueUser, GeneralReportData generalReportData, bool isPreviousYearOption)
        {
            var chartRecords = isApplyUniqueUser ? chartData[1].Select(item => new ChartData { Name = item.Key, Count = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture) }).ToList() : chartData[0].Select(item => new ChartData { Name = item.Key, Count = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture) }).ToList();
            if (isPreviousYearOption)
            {
                generalReportData.PreviousYearChartData.AddRange(chartRecords);
            }
            else
            {
                generalReportData.UniqueUsers.AddRange(chartData[1].Select(item => new ChartData { Name = item.Key, Count = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture) }).ToList());
                generalReportData.Charts.AddRange(chartRecords);
                generalReportData.Years.AddRange(chartData[0].Select(item => item.Key).ToList());
            }
        }

        #endregion

    }
}