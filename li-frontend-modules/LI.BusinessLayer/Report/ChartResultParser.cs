using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// Chart result parser class
    /// </summary>
    public class ChartResultParser : BusinessBase, IChartResultParser
    {
        #region Member variables

        /// <summary>
        /// The empty facet filler
        /// </summary>
        private readonly IEmptyFacetFiller _emptyFacetFiller;

        /// <summary>
        /// The hyphen
        /// </summary>
        private const string Hyphen = "-";

        /// <summary>
        /// The zero
        /// </summary>
        private const string Zero = "0";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ChartResultParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="emptyFacetFiller">The empty facet filler.</param>
        public ChartResultParser(string subSiteCode, IEmptyFacetFiller emptyFacetFiller)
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
        /// Parses the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Result for chart
        /// </returns>
        public ApplicationUsageReportData Parse(SolrResult result, UsageReportRequest requestData)
        {
            if (requestData == null)
            {
                return null;
            }
            if (result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                var jsonFacetResult = result.JsonFacet.Facets;
                FillEmptyPeriods(ref jsonFacetResult, requestData.StartDate.Date, requestData.EndDate.Date, requestData.ReportPeriod);
                return GenerateApplicationUsageReportChartData(jsonFacetResult, requestData.ReportPeriod, false);
            }
            return null;
        }

        /// <summary>
        /// Parses the user visit.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns></returns>
        public VisitUsageReportData ParseUserVisit(SolrResult result, UsageReportRequest requestData)
        {
            if (requestData == null)
            {
                return null;
            }
            if (result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                var jsonFacetResult = result.JsonFacet.Facets;
                FillEmptyPeriods(ref jsonFacetResult, requestData.StartDate.Date, requestData.EndDate.Date, requestData.ReportPeriod);
                return GenerateUserVisitReportChartData(jsonFacetResult, requestData.ReportPeriod, false);
            }
            return null;
        }

        /// <summary>
        /// Parses the user visit.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <returns>Return the user visit </returns>
        public VisitUsageReportData ParseUserVisit(SolrResult result, Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest request)
        {
            VisitUsageReportData reportData = null;
            if (request != null && result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                var isPreviousYearOption = !string.IsNullOrWhiteSpace(request.ReportOption) && request.ReportOption.Equals(SearchReportGroup.PreviousYear);
                var jsonFacetResultString = isPreviousYearOption ? Newtonsoft.Json.JsonConvert.SerializeObject(result.JsonFacet.Facets) : string.Empty;
                var jsonFacetResult = result.JsonFacet.Facets;
                FillEmptyPeriods(ref jsonFacetResult, request.StartDate.Date, request.EndDate.Date, request.ReportPeriod);
                reportData = GenerateUserVisitReportChartData(jsonFacetResult, request.ReportPeriod, false);
                if (isPreviousYearOption)
                {
                    var jsonFacetResultForPreviousYear = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, JsonFacet>>(jsonFacetResultString);
                    var previousStartDate = request.StartDate.AddYears(-1);
                    var previousEndDate = request.EndDate.AddYears(-1);
                    FillEmptyPeriods(ref jsonFacetResultForPreviousYear, previousStartDate.Date, previousEndDate.Date, request.ReportPeriod);
                    var previousSearchReportData = GenerateUserVisitReportChartData(jsonFacetResultForPreviousYear, request.ReportPeriod, false);
                    reportData.PreviousYearChartData.AddRange(previousSearchReportData.UniqueUserData);
                }
            }
            return reportData;
        }

        /// <summary>
        /// Parses the source usage.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="isPublisher">The isPublisher bit.</param>
        /// <returns>
        /// List of data for chart
        /// </returns>
        public SourceUsageReportData ParseSourceUsage(SolrResult result, UsageReportRequest requestData, bool isPublisher)
        {
            if (requestData == null)
            {
                return null;
            }
            if (result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                var jsonFacetResult = result.JsonFacet.Facets;
                FillEmptyPeriods(ref jsonFacetResult, requestData.StartDate.Date, requestData.EndDate.Date, requestData.ReportPeriod);
                return GenerateSourceUsageReportChartData(jsonFacetResult, requestData.ReportPeriod, false, isPublisher);
            }
            return null;
        }

        /// <summary>
        /// Parses the source usage.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Source usage report data
        /// </returns>
        public SourceUsageReportData ParseSourceUsage(SolrResult result, Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest request)
        {
            SourceUsageReportData reportData = null;
            if (request != null && result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                var isPreviousYearOption = !string.IsNullOrWhiteSpace(request.ReportOption) && request.ReportOption.Equals(SearchReportGroup.PreviousYear);
                var jsonFacetResultString = isPreviousYearOption ? Newtonsoft.Json.JsonConvert.SerializeObject(result.JsonFacet.Facets) : string.Empty;
                var jsonFacetResult = result.JsonFacet.Facets;
                FillEmptyPeriods(ref jsonFacetResult, request.StartDate.Date, request.EndDate.Date, request.ReportPeriod);
                reportData = GenerateSourceUsageReportChartData(jsonFacetResult, request.ReportPeriod, request.IsApplyUniqueUser);
                if (isPreviousYearOption)
                {
                    var jsonFacetResultForPreviousYear = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, JsonFacet>>(jsonFacetResultString);
                    var previousStartDate = request.StartDate.AddYears(-1);
                    var previousEndDate = request.EndDate.AddYears(-1);
                    FillEmptyPeriods(ref jsonFacetResultForPreviousYear, previousStartDate.Date, previousEndDate.Date, request.ReportPeriod);
                    var previousSearchReportData = GenerateSourceUsageReportChartData(jsonFacetResultForPreviousYear, request.ReportPeriod, request.IsApplyUniqueUser);
                    reportData.PreviousYearChartData.AddRange(request.IsApplyUniqueUser ? previousSearchReportData.UniqueUsers : previousSearchReportData.Charts);
                }
            }
            return reportData;
        }

        /// <summary>
        /// Parses source usage drill down the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="isPublisher">If Publisher then return true otherwise false</param>
        /// <returns>
        /// List of data for chart
        /// </returns>
        public SourceUsageReportData ParseSourceUsageDrilldown(SolrResult result, string reportPeriod, bool isPublisher)
        {
            if (result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                var jsonFacetResult = result.JsonFacet.Facets;
                return GenerateSourceUsageReportChartData(jsonFacetResult, reportPeriod, true, isPublisher);
            }
            return null;
        }

        /// <summary>
        /// Parses the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Result for chart
        /// </returns>
        public ApplicationUsageReportData ParseDrilldown(SolrResult result, string reportPeriod)
        {
            if (result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                var jsonFacetResult = result.JsonFacet.Facets;
                return GenerateApplicationUsageReportChartData(jsonFacetResult, reportPeriod, true);
            }
            return null;
        }

        /// <summary>
        /// Parses the user visit drilldown.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns></returns>
        public VisitUsageReportData ParseUserVisitDrilldown(SolrResult result, string reportPeriod)
        {
            if (result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                var jsonFacetResult = result.JsonFacet.Facets;
                return GenerateUserVisitReportChartData(jsonFacetResult, reportPeriod, true);
            }
            return null;
        }

        /// <summary>
        /// Parses the segment report.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns the segment data
        /// </returns>
        public ICollection<SegmentChartData> ParseSegmentReport(SolrResult result)
        {
            return result != null && result.JsonFacet != null && result.JsonFacet.Count > 0 ? GetSegmentWiseChartData(result.JsonFacet.Facets) : new List<SegmentChartData>();
        }

        /// <summary>
        /// Gets the segment wise chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <returns>
        /// Returns the segment data
        /// </returns>
        private static ICollection<SegmentChartData> GetSegmentWiseChartData(Dictionary<string, JsonFacet> facetPivots)
        {
            var segmentChartData = new List<SegmentChartData> { new SegmentChartData { ParentKey = string.Empty, Name = AppUsageIndex.CustomerSegmentUnit, Key = "0.0" } };
            foreach (var facetCustomerSegmentItem in facetPivots[AppUsageIndex.CustomerSegmentUnit].Buckets)
            {
                if (facetCustomerSegmentItem.Count > 0)
                {
                    segmentChartData.Add(new SegmentChartData { ParentKey = "0.0", Name = facetCustomerSegmentItem.Value, Key = ReplaceValue(facetCustomerSegmentItem.Value), Count = facetCustomerSegmentItem.Count });
                }
                if (facetCustomerSegmentItem.SubFacets != null && facetCustomerSegmentItem.SubFacets.Count > 0)
                {
                    var item = facetCustomerSegmentItem;
                    foreach (var customerSegmentItem in facetCustomerSegmentItem.SubFacets.Keys.SelectMany(customerSegment => item.SubFacets[customerSegment].Buckets))
                    {
                        if (customerSegmentItem.Count > 0)
                        {
                            segmentChartData.Add(new SegmentChartData { ParentKey = ReplaceValue(facetCustomerSegmentItem.Value), Name = customerSegmentItem.Value, Key = ReplaceValue(customerSegmentItem.Value), Count = customerSegmentItem.Count });
                        }
                    }
                }
            }
            return segmentChartData;
        }

        /// <summary>
        /// Replaces the value.
        /// </summary>
        /// <param name="val">The value.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string ReplaceValue(string val)
        {
            return val.Replace(" ", "").Replace("\"", "").Replace("/", "").ToLower(CultureInfo.CurrentCulture);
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
                foreach (var key in facets.Keys)
                {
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
            }
            facets = facetNew;
        }

        /// <summary>
        /// Generates the application usage report chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="timeInterval">The time interval.</param>
        /// <param name="isParseDrilldown">If parse request is for drill down set true else false.</param>
        /// <returns>
        /// Returns List of data to generate chart
        /// </returns>
        private static ApplicationUsageReportData GenerateApplicationUsageReportChartData(Dictionary<string, JsonFacet> facetPivots, string timeInterval, bool isParseDrilldown)
        {
            var data = GetTotalAndUniqueUserData(facetPivots, timeInterval);
            var reportData = GetApplicationUsageChartData(data, timeInterval, isParseDrilldown);
            return reportData;
        }

        /// <summary>
        /// Generates the user visit usage report chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="timeInterval">The time interval.</param>
        /// <param name="isParseDrilldown">if set to <c>true</c> [is parse drilldown].</param>
        /// <returns></returns>
        private static VisitUsageReportData GenerateUserVisitReportChartData(Dictionary<string, JsonFacet> facetPivots, string timeInterval, bool isParseDrilldown)
        {
            var data = GetTotalAndUniqueUserData(facetPivots, timeInterval);
            var reportData = GetUserVisitChartData(data, timeInterval, isParseDrilldown);
            return reportData;
        }

        /// <summary>
        /// Generates the source usage report chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="timeInterval">The time interval.</param>
        /// <param name="isParseDrilldown">If parse request is for drill down set true else false.</param>
        /// <param name="isPublisher">If true then publisher user otherwise not.</param>
        /// <returns>
        /// Returns List of data to generate chart
        /// </returns>
        private static SourceUsageReportData GenerateSourceUsageReportChartData(Dictionary<string, JsonFacet> facetPivots, string timeInterval, bool isParseDrilldown, bool isPublisher)
        {
            var data = GetTotalAndUniqueUserData(facetPivots, timeInterval);
            var reportData = GetSourceUsageChartData(data, timeInterval, isParseDrilldown, isPublisher);
            return reportData;
        }

        /// <summary>
        /// Generates the source usage report chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="timeInterval">The time interval.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <returns>
        /// Returns List of data to generate chart
        /// </returns>
        private static SourceUsageReportData GenerateSourceUsageReportChartData(Dictionary<string, JsonFacet> facetPivots, string timeInterval, bool isApplyUniqueUser)
        {
            var data = GetBaseChartData(facetPivots, timeInterval, isApplyUniqueUser);
            var reportData = GetSourceUsageChartData(data, timeInterval, false, false);
            return reportData;
        }


        /// <summary>
        /// Gets the base chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="timeInterval">The time interval.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <returns>
        /// Returns base count with unique user count data based on report option.
        /// </returns>
        private static List<Dictionary<string, string>> GetBaseChartData(Dictionary<string, JsonFacet> facetPivots, string timeInterval, bool isApplyUniqueUser)
        {
            var chartData = new List<Dictionary<string, string>>();
            if ((facetPivots != null) && facetPivots.Count > 0)
            {
                chartData.AddRange(timeInterval.Equals(AppUsageIndex.Year, StringComparison.CurrentCultureIgnoreCase) ? ReportUtility.GetYearWiseChartData(facetPivots) : GetPeriodWiseChartData(facetPivots, isApplyUniqueUser));
            }
            return chartData;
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
            if ((facetPivots != null) && facetPivots.Count > 0)
            {
                chartData.AddRange(timeInterval.Equals(AppUsageIndex.Year, StringComparison.CurrentCultureIgnoreCase) ? ReportUtility.GetYearWiseChartData(facetPivots) : GetPeriodWiseChartData(facetPivots, true));
            }
            return chartData;
        }

        /// <summary>
        /// Gets the period wise chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <returns>
        /// Period wise total and unique user count data
        /// </returns>
        private static List<Dictionary<string, string>> GetPeriodWiseChartData(Dictionary<string, JsonFacet> facetPivots, bool isApplyUniqueUser)
        {

            var totalCount = new Dictionary<string, string>();
            var uniqueUserCount = new Dictionary<string, string>();
            foreach (var facetKey in facetPivots.Keys)
            {
                if ((facetPivots[facetKey].Buckets == null) || facetPivots[facetKey].Buckets.Count <= 0) continue;
                foreach (var facetYearItem in facetPivots[facetKey].Buckets)
                {
                    if ((facetYearItem.SubFacets == null) || facetYearItem.SubFacets.Count <= 0) continue;
                    var item = facetYearItem;
                    foreach (var period in facetYearItem.SubFacets.Keys.SelectMany(user => item.SubFacets[user].Buckets))
                    {
                        ProcessForTotalCount(period, totalCount, facetYearItem);
                        ProcessForUniqueUserCount(isApplyUniqueUser, period, uniqueUserCount, facetYearItem);
                    }
                }
            }
            var chartData = new List<Dictionary<string, string>> { totalCount, uniqueUserCount };
            return chartData;
        }

        /// <summary>
        /// Processes for total count.
        /// </summary>
        /// <param name="period">The period.</param>
        /// <param name="totalCount">The total count.</param>
        /// <param name="facetYearItem">The facet year item.</param>
        private static void ProcessForTotalCount(JsonFacetBucket period, IDictionary<string, string> totalCount, JsonFacetBucket facetYearItem)
        {
            var periodCount = period.Count > 0 ? period.Count.ToString(CultureInfo.InvariantCulture) : Zero;
            totalCount.Add(string.Concat(facetYearItem.Value, Hyphen, period.Value != null ? period.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') : Zero), periodCount);
        }

        /// <summary>
        /// Processes for unique user count.
        /// </summary>
        /// <param name="includeUniqueUserCount">if set to <c>true</c> [include unique user count].</param>
        /// <param name="period">The period.</param>
        /// <param name="uniqueUserCount">The unique user count.</param>
        /// <param name="facetYearItem">The facet year item.</param>
        private static void ProcessForUniqueUserCount(bool includeUniqueUserCount, JsonFacetBucket period, IDictionary<string, string> uniqueUserCount, JsonFacetBucket facetYearItem)
        {
            if (includeUniqueUserCount)
            {
                var periodCount = period.SubFacets != null && period.SubFacets.ContainsKey(AppUsageIndex.UniqueUsers) && period.Count > 0 ? period.SubFacets[AppUsageIndex.UniqueUsers].Value.ToString() : Zero;
                uniqueUserCount.Add(string.Concat(facetYearItem.Value, Hyphen, period.Value != null ? period.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') : Zero), periodCount);
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="chartData">The chart data.</param>
        /// <param name="period">The period.</param>
        /// <param name="isParseDrilldown">If parse request is for drill down set true else false.</param>
        /// <returns>
        /// Returns report data for charts
        /// </returns>
        private static ApplicationUsageReportData GetApplicationUsageChartData(List<Dictionary<string, string>> chartData, string period, bool isParseDrilldown)
        {
            var applicationUsageReportData = new ApplicationUsageReportData();
            var drillDown = 0;
            var reportName = string.Empty;
            var isDrilldown = true;
            if (period.Equals(AppUsageIndex.Week, StringComparison.OrdinalIgnoreCase))
            {
                drillDown = 1;
                reportName = ReportPeriod.Week;
                if (!isParseDrilldown)
                {
                    isDrilldown = false;
                }
            }
            else if (period.Equals(AppUsageIndex.Month, StringComparison.OrdinalIgnoreCase))
            {
                drillDown = 2;
                reportName = ReportPeriod.Month;
            }
            else if (period.Equals(AppUsageIndex.Quarter, StringComparison.OrdinalIgnoreCase))
            {
                drillDown = 3;
                reportName = ReportPeriod.Quarter;
            }
            else if (period.Equals(AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase))
            {
                drillDown = 4;
                reportName = ReportPeriod.Year;
            }
            var years = chartData[0].Select(item => item.Key).ToList();
            var chartDatas = chartData[0].Select(item => new ChartData
            {
                Name = item.Key,
                Count = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture),
                Drilldown = item.Value != Zero && isDrilldown,
                Level = drillDown
            }).ToList();
            var uniqueUserchartData = chartData[1].Select(item => new ChartData
            {
                Name = item.Key,
                Count = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture),
                Drilldown = item.Value != Zero && isDrilldown,
                Level = drillDown
            }).ToList();
            applicationUsageReportData.UniqueUserData.AddRange(uniqueUserchartData);
            applicationUsageReportData.ChartData.AddRange(chartDatas);
            applicationUsageReportData.Years.AddRange(years);
            applicationUsageReportData.TotalSearchType = reportName;
            return applicationUsageReportData;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="chartData">The chart data.</param>
        /// <param name="period">The period.</param>
        /// <param name="isParseDrilldown">If parse request is for drill down set true else false.</param>
        /// <returns>
        /// Returns report data for charts
        /// </returns>
        private static VisitUsageReportData GetUserVisitChartData(List<Dictionary<string, string>> chartData, string period, bool isParseDrilldown)
        {
            var userVisitReportData = new VisitUsageReportData();
            var drillDown = 0;
            var reportName = string.Empty;
            var isDrilldown = true;
            if (period.Equals(AppUsageIndex.Week, StringComparison.OrdinalIgnoreCase))
            {
                drillDown = 1;
                reportName = ReportPeriod.Week;
                if (!isParseDrilldown)
                {
                    isDrilldown = false;
                }
            }
            else if (period.Equals(AppUsageIndex.Month, StringComparison.OrdinalIgnoreCase))
            {
                drillDown = 2;
                reportName = ReportPeriod.Month;
            }
            else if (period.Equals(AppUsageIndex.Quarter, StringComparison.OrdinalIgnoreCase))
            {
                drillDown = 3;
                reportName = ReportPeriod.Quarter;
            }
            else if (period.Equals(AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase))
            {
                drillDown = 4;
                reportName = ReportPeriod.Year;
            }
            var years = chartData[0].Select(item => item.Key).ToList();
            var chartDatas = chartData[0].Select(item => new ChartData
            {
                Name = item.Key,
                Count = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture),
                Drilldown = item.Value != Zero && isDrilldown,
                Level = drillDown
            }).ToList();
            var uniqueUserchartData = chartData[1].Select(item => new ChartData
            {
                Name = item.Key,
                Count = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture),
                Drilldown = item.Value != Zero && isDrilldown,
                Level = drillDown
            }).ToList();
            userVisitReportData.UniqueUserData.AddRange(uniqueUserchartData);
            userVisitReportData.ChartData.AddRange(chartDatas);
            userVisitReportData.Years.AddRange(years);
            userVisitReportData.TotalSearchType = reportName;
            return userVisitReportData;
        }

        /// <summary>
        /// Gets the source usage chart data.
        /// </summary>
        /// <param name="chartData">The chart data.</param>
        /// <param name="period">The period.</param>
        /// <param name="isParseDrilldown">If parse request is for drill down set true else false.</param>
        /// <param name="isPublisher">If true then publisher user otherwise not.</param>
        /// <returns>
        /// Returns report data for charts
        /// </returns>
        private static SourceUsageReportData GetSourceUsageChartData(List<Dictionary<string, string>> chartData, string period, bool isParseDrilldown, bool isPublisher)
        {
            var sourceUsageReportData = new SourceUsageReportData();
            var drillDown = 0;
            var reportName = string.Empty;
            var isDrilldown = true;
            if (period.Equals(AppUsageIndex.Week, StringComparison.OrdinalIgnoreCase))
            {
                drillDown = 1;
                reportName = ReportPeriod.Week;
                if (!isParseDrilldown)
                {
                    isDrilldown = false;
                }
            }
            else if (period.Equals(AppUsageIndex.Month, StringComparison.OrdinalIgnoreCase))
            {
                drillDown = 2;
                reportName = ReportPeriod.Month;
            }
            else if (period.Equals(AppUsageIndex.Quarter, StringComparison.OrdinalIgnoreCase))
            {
                drillDown = 3;
                reportName = ReportPeriod.Quarter;
                if (isPublisher) { isDrilldown = false; }
            }
            else if (period.Equals(AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase))
            {
                drillDown = 4;
                reportName = ReportPeriod.Year;
            }
            var years = chartData[0].Select(item => item.Key).ToList();
            var chartDatas = chartData[0].Select(item => new ChartData
            {
                Name = item.Key,
                Count = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture),
                Drilldown = item.Value != Zero && isDrilldown,
                Level = drillDown
            }).ToList();
            var uniqueUserchartData = chartData[1].Select(item => new ChartData
            {
                Name = item.Key,
                Count = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture),
                Drilldown = item.Value != Zero && isDrilldown,
                Level = drillDown
            }).ToList();
            sourceUsageReportData.UniqueUsers = uniqueUserchartData;
            sourceUsageReportData.Charts = chartDatas;
            sourceUsageReportData.Years = years;
            sourceUsageReportData.TotalSearchType = reportName;
            return sourceUsageReportData;
        }

        #endregion
    }
}