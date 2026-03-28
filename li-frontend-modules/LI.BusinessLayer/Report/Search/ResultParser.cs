using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.Search
{
    /// <summary>
    /// Result parser class
    /// </summary>
    public class ResultParser : BusinessBase, IResultParser
    {
        #region Member variables

        /// <summary>
        /// The fill empty facet
        /// </summary>
        private readonly IEmptyFacetFiller _fillEmptyFacet;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ResultParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="fillEmptyFacet">The fill empty facet.</param>
        public ResultParser(string subSiteCode, IEmptyFacetFiller fillEmptyFacet)
        {
            _fillEmptyFacet = fillEmptyFacet;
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
            _fillEmptyFacet.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _fillEmptyFacet.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Parses the search report.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        public SearchReportData ParseSearchReport(SolrResult result, SearchReportRequest requestData)
        {
            var searchReportData = new SearchReportData();
            if (requestData != null && result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                if (!string.IsNullOrWhiteSpace(requestData.ReportOption) && string.Equals(requestData.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                {
                    var jsonFacetResultForPreviousYear = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, JsonFacet>>(Newtonsoft.Json.JsonConvert.SerializeObject(result.JsonFacet.Facets));
                    FillEmptyPeriods(ref jsonFacetResultForPreviousYear, requestData.StartDate.AddYears(-1).Date, requestData.EndDate.AddYears(-1).Date, requestData.ReportPeriod);
                    GenerateSearchReportChartData(jsonFacetResultForPreviousYear, requestData.ReportPeriod, requestData.IsApplyUniqueUser, searchReportData, true);
                }
                var jsonFacetResult = result.JsonFacet.Facets;
                FillEmptyPeriods(ref jsonFacetResult, requestData.StartDate.Date, requestData.EndDate.Date, requestData.ReportPeriod);
                GenerateSearchReportChartData(jsonFacetResult, requestData.ReportPeriod, requestData.IsApplyUniqueUser, searchReportData, false);
            }
            return searchReportData;
        }

        /// <summary>
        /// Parses the frequent search report.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        public SearchReportData ParseFrequentSearchReport(SolrResult result)
        {
            return result != null && result.JsonFacet != null && result.JsonFacet.Count > 0 ? GetFrequentSearches(result.JsonFacet.Facets) : new SearchReportData();
        }

        /// <summary>
        /// Parses the search performance report.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <returns>Returns the search report data.</returns>
        public SearchReportData ParseSearchPerformanceReport(SolrResult result, SearchReportRequest request)
        {
            var searchReportData = new SearchReportData();
            if (request != null && result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                if (!string.IsNullOrWhiteSpace(request.ReportOption) && string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                {
                    var jsonFacetResultForPreviousYear = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, JsonFacet>>(Newtonsoft.Json.JsonConvert.SerializeObject(result.JsonFacet.Facets));
                    FillEmptyPeriods(ref jsonFacetResultForPreviousYear, request.StartDate.AddYears(-1).Date, request.EndDate.AddYears(-1).Date, request.ReportPeriod);
                    GenerateSearchPerformanceChartData(jsonFacetResultForPreviousYear, request.ReportPeriod, searchReportData, true);
                }
                var jsonFacetResult = result.JsonFacet.Facets;
                FillEmptyPeriods(ref jsonFacetResult, request.StartDate, request.EndDate, request.ReportPeriod);
                GenerateSearchPerformanceChartData(jsonFacetResult, request.ReportPeriod, searchReportData, false);
            }
            return searchReportData;
        }

        /// <summary>
        /// Gets the frequent search.
        /// </summary>
        /// <param name="facetItems">The facet items.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        private static SearchReportData GetFrequentSearches(Dictionary<string, JsonFacet> facetItems)
        {
            var searchReportData = new SearchReportData();
            if (facetItems.TryGetValue(AppUsageIndex.SearchText, out var jsonFacet) && jsonFacet?.Buckets != null && jsonFacet.Buckets.Count > 0)
            {
                foreach (var facetItem in jsonFacet.Buckets)
                {
                    searchReportData.SearchData.Add(new SearchData { Count = facetItem.Count, SearchText = facetItem.Value });
                }
            }
            return searchReportData;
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
                        revisedData.AddRange(_fillEmptyFacet.RefillFacets(periodData[ReportUtility.StartYear], periodData[ReportUtility.EndYear], key, facets, periodData, parentData, period));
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
                chartData.AddRange(timeInterval.Equals(AppUsageIndex.Year, StringComparison.CurrentCultureIgnoreCase) ? ReportUtility.GetYearWiseChartData(facetPivots) : ReportUtility.GetPeriodWiseChartData(facetPivots));
            }
            return chartData;
        }

        /// <summary>
        /// Generates the search report chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="timeInterval">The time interval.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <param name="searchReportData">The search report data.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private static void GenerateSearchReportChartData(Dictionary<string, JsonFacet> facetPivots, string timeInterval, bool isApplyUniqueUser, SearchReportData searchReportData, bool isPreviousYearOption)
        {
            var data = GetTotalAndUniqueUserData(facetPivots, timeInterval);
            SetSearchChartData(data, isApplyUniqueUser, searchReportData, isPreviousYearOption);
        }

        /// <summary>
        /// Sets the search chart data.
        /// </summary>
        /// <param name="chartData">The chart data.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <param name="searchReportData">The search report data.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private static void SetSearchChartData(IReadOnlyList<Dictionary<string, string>> chartData, bool isApplyUniqueUser, SearchReportData searchReportData, bool isPreviousYearOption)
        {
            var chartRecords = isApplyUniqueUser ? chartData[1].Select(item => new ChartData { Name = item.Key, Count = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture) }).ToList() : chartData[0].Select(item => new ChartData { Name = item.Key, Count = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture) }).ToList();
            if (isPreviousYearOption)
            {
                searchReportData.PreviousYearChartData.AddRange(chartRecords);
            }
            else
            {
                searchReportData.UniqueUserData.AddRange(chartData[1].Select(item => new ChartData { Name = item.Key, Count = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture) }).ToList());
                searchReportData.ChartData.AddRange(chartRecords);
                searchReportData.Years.AddRange(chartData[0].Select(item => item.Key).ToList());
            }
            
        }

        /// <summary>
        /// Generates the search performance chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="searchReportData">The search report data.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private static void GenerateSearchPerformanceChartData(Dictionary<string, JsonFacet> facetPivots, string reportPeriod, SearchReportData searchReportData, bool isPreviousYearOption)
        {
            var data = GetSearchPerformanceData(facetPivots, reportPeriod);
            GetSearchPerformanceChartData(data, searchReportData, isPreviousYearOption);
        }

        /// <summary>
        /// Gets the search performance data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// total count according to report period
        /// </returns>
        private static List<Dictionary<string, string>> GetSearchPerformanceData(Dictionary<string, JsonFacet> facetPivots, string reportPeriod)
        {
            var chartData = new List<Dictionary<string, string>>();
            if (facetPivots != null && facetPivots.Count > 0)
            {
                chartData.AddRange(string.Equals(reportPeriod, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase) ? ReportUtility.GetYearWiseAverageSearchPerformanceChartData(facetPivots) : ReportUtility.GetPeriodWiseAverageSearchPerformanceChartData(facetPivots));
            }
            return chartData;
        }

        /// <summary>
        /// Gets the search performance chart data.
        /// </summary>
        /// <param name="chartData">The chart data.</param>
        /// <param name="searchReportData">The search report data.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private static void GetSearchPerformanceChartData(IReadOnlyList<Dictionary<string, string>> chartData, SearchReportData searchReportData, bool isPreviousYearOption)
        {
            var chartRecords = chartData[0].Select(item => new ChartData { Name = item.Key, Count = Convert.ToInt32(Math.Round(Convert.ToDouble(item.Value, CultureInfo.CurrentCulture)), CultureInfo.InvariantCulture) }).ToList();
            if (isPreviousYearOption)
            {
                searchReportData.PreviousYearChartData.AddRange(chartRecords);
            }
            else
            {
                searchReportData.ChartData.AddRange(chartRecords);
                searchReportData.Years.AddRange(chartData[0].Select(item => item.Key).ToList());
            }
        }

        #endregion
    }
}
