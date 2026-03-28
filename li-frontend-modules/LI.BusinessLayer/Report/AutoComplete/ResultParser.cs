using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports.AutoComplete;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.AutoComplete
{
    /// <summary>
    /// Result parser class
    /// </summary>
    public class ResultParser : BusinessBase, IResultParser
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
        private const char Zero = '0';

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ResultParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="emptyFacetFiller">The empty facet filler.</param>
        public ResultParser(string subSiteCode, IEmptyFacetFiller emptyFacetFiller)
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
        /// Parses the total clicks report.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        public AutoCompleteReportData ParseTotalClicksReport(SolrResult result, AutoCompleteReportRequest requestData)
        {
            var autoCompleteReportData = new AutoCompleteReportData();
            if (requestData != null && result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                if (!string.IsNullOrWhiteSpace(requestData.ReportOption) && string.Equals(requestData.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                {
                    var jsonFacetResultForPreviousYear = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, JsonFacet>>(Newtonsoft.Json.JsonConvert.SerializeObject(result.JsonFacet.Facets));
                    FillEmptyPeriods(ref jsonFacetResultForPreviousYear, requestData.StartDate.AddYears(-1).Date, requestData.EndDate.AddYears(-1).Date, requestData.ReportPeriod);
                    GenerateTotalClicksChartData(jsonFacetResultForPreviousYear, requestData.ReportPeriod, autoCompleteReportData, true);
                }
                var jsonFacetResult = result.JsonFacet.Facets;
                FillEmptyPeriods(ref jsonFacetResult, requestData.StartDate.Date, requestData.EndDate.Date, requestData.ReportPeriod);
                GenerateTotalClicksChartData(jsonFacetResult, requestData.ReportPeriod, autoCompleteReportData, false);
            }
            return autoCompleteReportData;
        }

        /// <summary>
        /// Parses the total keystrokes saved result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        public AutoCompleteReportData ParseTotalKeystrokesSavedResult(SolrResult result, AutoCompleteReportRequest request)
        {
            var autoCompleteReportData = new AutoCompleteReportData();
            if (request != null && result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                if (!string.IsNullOrWhiteSpace(request.ReportOption) && string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                {
                    var jsonFacetResultForPreviousYear = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, JsonFacet>>(Newtonsoft.Json.JsonConvert.SerializeObject(result.JsonFacet.Facets));
                    FillEmptyPeriods(ref jsonFacetResultForPreviousYear, request.StartDate.AddYears(-1).Date, request.EndDate.AddYears(-1).Date, request.ReportPeriod);
                    GenerateTotalKeystrokesSavedChartData(jsonFacetResultForPreviousYear, request.ReportPeriod, autoCompleteReportData, true);
                }
                var jsonFacetResult = result.JsonFacet.Facets;
                FillEmptyPeriods(ref jsonFacetResult, request.StartDate.Date, request.EndDate.Date, request.ReportPeriod);
                GenerateTotalKeystrokesSavedChartData(jsonFacetResult, request.ReportPeriod, autoCompleteReportData, false);
            }
            return autoCompleteReportData;
        }

        /// <summary>
        /// Parses the position clicked histogram report.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        public AutoCompleteReportData ParsePositionClickedHistogramReport(SolrResult result, AutoCompleteReportRequest request)
        {
            var autoCompleteReportData = new AutoCompleteReportData();
            if (request != null && result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                if (!string.IsNullOrWhiteSpace(request.ReportOption) && string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                {
                    var jsonFacetResultForPreviousYear = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, JsonFacet>>(Newtonsoft.Json.JsonConvert.SerializeObject(result.JsonFacet.Facets));
                    FillEmptyPeriods(ref jsonFacetResultForPreviousYear, request.StartDate.AddYears(-1).Date, request.EndDate.AddYears(-1).Date, request.ReportPeriod);
                    GenerateTotalClicksChartData(jsonFacetResultForPreviousYear, request.ReportPeriod, autoCompleteReportData, true);
                }
                var jsonFacetResult = result.JsonFacet.Facets;
                FillEmptyPeriods(ref jsonFacetResult, request.StartDate.Date, request.EndDate.Date, request.ReportPeriod);
                GenerateTotalClicksChartData(jsonFacetResult, request.ReportPeriod, autoCompleteReportData, false);
            }
            return autoCompleteReportData;
        }

        /// <summary>
        /// Parses the unique users report.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        public AutoCompleteReportData ParseUniqueUsersReport(SolrResult result, AutoCompleteReportRequest requestData)
        {
            var autoCompleteReportData = new AutoCompleteReportData();
            if (requestData != null && result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                if (!string.IsNullOrWhiteSpace(requestData.ReportOption) && string.Equals(requestData.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                {
                    var jsonFacetResultForPreviousYear = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, JsonFacet>>(Newtonsoft.Json.JsonConvert.SerializeObject(result.JsonFacet.Facets));
                    FillEmptyPeriods(ref jsonFacetResultForPreviousYear, requestData.StartDate.AddYears(-1).Date, requestData.EndDate.AddYears(-1).Date, requestData.ReportPeriod);
                    GenerateUniqueUsersChartData(jsonFacetResultForPreviousYear, requestData.ReportPeriod, autoCompleteReportData, true);
                }
                var jsonFacetResult = result.JsonFacet.Facets;
                FillEmptyPeriods(ref jsonFacetResult, requestData.StartDate.Date, requestData.EndDate.Date, requestData.ReportPeriod);
                GenerateUniqueUsersChartData(jsonFacetResult, requestData.ReportPeriod, autoCompleteReportData, false);
            }
            return autoCompleteReportData;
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
                        RefillFacets(periodData[ReportUtility.StartYear], periodData[ReportUtility.EndYear], revisedData, key, facets, periodData, parentData, period);
                    }
                    facet.Buckets = revisedData;
                    facetNew.Add(key, facet);
                }
            }
            facets = facetNew;
        }

        /// <summary>
        /// Refills the facets.
        /// </summary>
        /// <param name="startPoint">The start point.</param>
        /// <param name="endPoint">The end point.</param>
        /// <param name="revisedData">The revised data.</param>
        /// <param name="key">The key.</param>
        /// <param name="facets">The facets.</param>
        /// <param name="periodData">The period data.</param>
        /// <param name="parentData">The parent data.</param>
        /// <param name="pivotFields">The pivot fields.</param>
        private void RefillFacets(int startPoint, int endPoint, List<JsonFacetBucket> revisedData, string key, Dictionary<string, JsonFacet> facets, Dictionary<string, int> periodData, Dictionary<string, int> parentData, string pivotFields)
        {
            for (int current = startPoint; current <= endPoint; current++)
            {
                var compareValue = current;
                var item = facets[key].Buckets.FirstOrDefault(a => Convert.ToInt32(a.Value, CultureInfo.InvariantCulture) == compareValue);
                if (item == null)
                {
                    var pivotItem = new JsonFacetBucket { Value = current.ToString(CultureInfo.InvariantCulture), Count = 0 };
                    if (string.Equals(key, AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(pivotFields))
                    {
                        //Add blank child data
                        var arrPivots = pivotFields.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                        if (arrPivots.Length > 0)
                        {
                            var subFacet = new Dictionary<string, JsonFacet>();
                            parentData.Add(key, current);
                            if (arrPivots.Contains(AppUsageIndex.Month))
                            {
                                subFacet = GetEmptyFacet(AppUsageIndex.Month, current, periodData, parentData);
                            }
                            else if (arrPivots.Contains(AppUsageIndex.Week))
                            {
                                subFacet = GetEmptyFacet(AppUsageIndex.Week, current, periodData, parentData);
                            }
                            parentData.Remove(key);
                            pivotItem.SubFacets = subFacet;
                        }
                    }
                    revisedData.Add(pivotItem);
                }
                else
                {
                    if (item.SubFacets != null && item.SubFacets.Count > 0)
                    {
                        parentData.Add(key, Convert.ToInt32(item.Value, CultureInfo.InvariantCulture));
                        var jsonFacets = item.SubFacets;
                        FillEmptyPeriodsForSubFacet(ref jsonFacets, Convert.ToInt32(item.Value, CultureInfo.InvariantCulture), periodData, parentData);
                        item.SubFacets = jsonFacets;
                        parentData.Remove(key);
                    }
                    revisedData.Add(item);
                }
            }
        }

        /// <summary>
        /// Gets the empty facet.
        /// </summary>
        /// <param name="period">The period.</param>
        /// <param name="currentPoint">The current point.</param>
        /// <param name="periodData">The period data.</param>
        /// <param name="parentData">The parent data.</param>
        /// <returns>
        /// Return empty facets
        /// </returns>
        private Dictionary<string, JsonFacet> GetEmptyFacet(string period, int currentPoint, Dictionary<string, int> periodData, Dictionary<string, int> parentData)
        {
            var request = new FillEmptyFacetRequest
            {
                ChildType = period,
                ParentData = parentData,
                ParentValue = currentPoint,
                PeriodData = periodData
            };
            var facet = new JsonFacet();
            var subFacet = new Dictionary<string, JsonFacet>();
            facet.Buckets = _emptyFacetFiller.FillEmptySubFacets(request);
            subFacet.Add(period, facet);
            return subFacet;
        }

        /// <summary>
        /// Fills the empty periods for sub facet.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <param name="parentValue">The parent value.</param>
        /// <param name="periodData">The period data.</param>
        /// <param name="parentData">The parent data.</param>
        private void FillEmptyPeriodsForSubFacet(ref Dictionary<string, JsonFacet> facet, int parentValue, Dictionary<string, int> periodData, Dictionary<string, int> parentData)
        {
            var facetPivotsNew = new Dictionary<string, JsonFacet>();
            if (facet != null)
            {
                var key = facet.Keys.ElementAt(0);
                if (string.Equals(key, AppUsageIndex.Month, StringComparison.OrdinalIgnoreCase) || string.Equals(key, AppUsageIndex.Week, StringComparison.OrdinalIgnoreCase))
                {
                    var revisedData = new List<JsonFacetBucket>();
                    var newFacet = new JsonFacet();
                    int startPoint;
                    int endPoint;
                    switch (key)
                    {
                        case AppUsageIndex.Month:
                            startPoint = GetMonthStartPointEndPoint(parentValue, periodData, out endPoint);
                            RefillFacets(startPoint, endPoint, revisedData, key, facet, periodData, parentData, null);
                            break;
                        case AppUsageIndex.Week:
                            startPoint = GetWeekStartPointEndPoint(parentValue, periodData, out endPoint);
                            RefillFacets(startPoint, endPoint, revisedData, key, facet, periodData, parentData, null);
                            break;
                    }
                    newFacet.Buckets = revisedData;
                    facetPivotsNew.Add(key, newFacet);
                }
                else
                {
                    facetPivotsNew.Add(key, facet[key]);
                }
            }
            facet = facetPivotsNew;
        }

        /// <summary>
        /// Gets the week start point end point.
        /// </summary>
        /// <param name="parentValue">The parent value.</param>
        /// <param name="periodData">The period data.</param>
        /// <param name="endPoint">The end point.</param>
        /// <returns>
        /// Start and end period for week
        /// </returns>
        private static int GetWeekStartPointEndPoint(int parentValue, IReadOnlyDictionary<string, int> periodData, out int endPoint)
        {
            int startPoint;
            if (parentValue == periodData[ReportUtility.StartYear])
            {
                startPoint = periodData[ReportUtility.StartWeek];
                endPoint = parentValue == periodData[ReportUtility.EndYear] ? periodData[ReportUtility.EndWeek] : Core.Globalization.Calendar.WeekInYear(parentValue);
            }
            else
            {
                startPoint = 1;
                endPoint = periodData[ReportUtility.EndWeek];
            }
            return startPoint;
        }

        /// <summary>
        /// Gets the month start point end point.
        /// </summary>
        /// <param name="parentValue">The parent value.</param>
        /// <param name="periodData">The period data.</param>
        /// <param name="endPoint">The end point.</param>
        /// <returns>
        /// Start and end period for month
        /// </returns>
        private static int GetMonthStartPointEndPoint(int parentValue, IReadOnlyDictionary<string, int> periodData, out int endPoint)
        {
            int startPoint;
            if (parentValue == periodData[ReportUtility.StartYear])
            {
                startPoint = periodData[ReportUtility.StartMonth];
                endPoint = parentValue == periodData[ReportUtility.EndYear] ? periodData[ReportUtility.EndMonth] : 12;
            }
            else
            {
                startPoint = 1;
                endPoint = periodData[ReportUtility.EndMonth];
            }
            return startPoint;
        }

        /// <summary>
        /// Gets the total data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="facetKey">The facet key.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// total count according to report period
        /// </returns>
        private static List<Dictionary<string, ICollection<TotalClicksReportData>>> GetTotalData(Dictionary<string, JsonFacet> facetPivots, string facetKey, string reportPeriod)
        {
            var chartData = new List<Dictionary<string, ICollection<TotalClicksReportData>>>();
            if (facetPivots != null && facetPivots.Count > 0)
            {
                if (string.Equals(facetKey, AppUsageIndex.TotalKeystrokesSaved, StringComparison.OrdinalIgnoreCase))
                {
                    chartData.Add(string.Equals(reportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase) ? GetYearWiseTotalKeystrokeSavedChartData(facetPivots) : GetPeriodWiseTotalKeystrokeSavedChartData(facetPivots));
                }
                else
                {
                    chartData.Add(string.Equals(reportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase) ? GetYearWiseTotalClicksChartData(facetPivots) : GetPeriodWiseChartData(facetPivots));
                }
            }
            return chartData;
        }

        /// <summary>
        /// Gets the period wise chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <returns>
        /// Period wise total count data
        /// </returns>
        private static Dictionary<string, ICollection<TotalClicksReportData>> GetPeriodWiseChartData(IReadOnlyDictionary<string, JsonFacet> facetPivots)
        {
            var totalCount = new Dictionary<string, ICollection<TotalClicksReportData>>();
            foreach (var facetYearItem in facetPivots[AppUsageIndex.Year].Buckets)
            {
                var item = facetYearItem;
                foreach (var facetItem in facetYearItem.SubFacets.Keys.SelectMany(x => item.SubFacets[x].Buckets))
                {
                    var key = facetYearItem.Value + Hyphen + facetItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero);
                    var autoCompleteCategoryData = new List<TotalClicksReportData>();
                    if (facetItem.SubFacets == null || facetItem.SubFacets.Count == 0)
                    {
                        autoCompleteCategoryData.Add(new TotalClicksReportData { TotalCount = facetItem.Count, Year = item.Value, Period = facetItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero) });
                        totalCount.Add(key, autoCompleteCategoryData);
                    }
                    else
                    {
                        var categoryItem = facetItem;
                        foreach (var period in facetItem.SubFacets.Keys.SelectMany(x => categoryItem.SubFacets[x].Buckets))
                        {
                            autoCompleteCategoryData.Add(new TotalClicksReportData { Name = period.Value, TotalCount = period.Count, Year = item.Value, Period = facetItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero) });
                        }
                        totalCount.Add(key, autoCompleteCategoryData);
                    }
                }
            }
            return totalCount;
        }

        /// <summary>
        /// Gets the year wise total clicks chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <returns>
        /// The year wise total clicks chart data.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        private static Dictionary<string, ICollection<TotalClicksReportData>> GetYearWiseTotalClicksChartData(Dictionary<string, JsonFacet> facetPivots)
        {
            var getTotalClicksReportData = new Dictionary<string, ICollection<TotalClicksReportData>>();
            if (facetPivots != null && facetPivots.Count > 0)
            {
                foreach (var facetYearItem in facetPivots[AppUsageIndex.Year].Buckets)
                {
                    if (facetYearItem != null)
                    {
                        var item = facetYearItem;
                        var autoCompleteCategoryData = new List<TotalClicksReportData>();
                        foreach (var facetItem in facetYearItem.SubFacets.Keys.SelectMany(x => item.SubFacets[x].Buckets))
                        {
                            if (facetItem.SubFacets == null || facetItem.SubFacets.Count == 0)
                            {
                                autoCompleteCategoryData.Add(new TotalClicksReportData { TotalCount = facetItem.Count, Year = facetYearItem.Value, Name = facetItem.Value, Period = facetYearItem.Value != null ? facetYearItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero) : "0" });
                            }
                        }
                        getTotalClicksReportData.Add(facetYearItem.Value, autoCompleteCategoryData);
                    }
                }
            }
            return getTotalClicksReportData;
        }

        /// <summary>
        /// Gets the year wise total keystroke saved chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <returns>
        /// Returns keystrokes saved data
        /// </returns>
        private static Dictionary<string, ICollection<TotalClicksReportData>> GetYearWiseTotalKeystrokeSavedChartData(Dictionary<string, JsonFacet> facetPivots)
        {
            var getTotalClicksReportData = new Dictionary<string, ICollection<TotalClicksReportData>>();
            foreach (var facetYearItem in facetPivots[AppUsageIndex.Year].Buckets)
            {
                getTotalClicksReportData.Add(facetYearItem.Value, new List<TotalClicksReportData> { new TotalClicksReportData { Name = facetYearItem.Value, TotalKeystrokesSavedCount = (facetYearItem.SubFacets == null || facetYearItem.SubFacets.Count == 0) ? 0 : facetYearItem.SubFacets[AppUsageIndex.TotalKeystrokesSaved].Value ?? 0 } });
            }
            return getTotalClicksReportData;
        }

        /// <summary>
        /// Gets the period wise total keystroke saved chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <returns>
        /// Returns keystrokes saved data
        /// </returns>
        private static Dictionary<string, ICollection<TotalClicksReportData>> GetPeriodWiseTotalKeystrokeSavedChartData(Dictionary<string, JsonFacet> facetPivots)
        {
            var totalCount = new Dictionary<string, ICollection<TotalClicksReportData>>();
            foreach (var facetYearItem in facetPivots[AppUsageIndex.Year].Buckets)
            {
                if (facetYearItem != null)
                {
                    var item = facetYearItem;
                    foreach (var facetItem in facetYearItem.SubFacets.Keys.SelectMany(x => item.SubFacets[x].Buckets))
                    {
                        var key = facetYearItem.Value + Hyphen + (facetItem.Value != null ? facetItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero) : "0");
                        var autoCompleteCategoryData = new List<TotalClicksReportData>();
                        if (facetItem.SubFacets == null || facetItem.SubFacets.Count == 0)
                        {
                            autoCompleteCategoryData.Add(new TotalClicksReportData { Name = key, TotalKeystrokesSavedCount = 0 });
                            totalCount.Add(key, autoCompleteCategoryData);
                        }
                        else
                        {
                            autoCompleteCategoryData.Add(new TotalClicksReportData { Name = key, TotalKeystrokesSavedCount = facetItem.SubFacets[AppUsageIndex.TotalKeystrokesSaved].Value ?? 0 });
                            totalCount.Add(key, autoCompleteCategoryData);
                        }
                    }
                }
            }
            return totalCount;
        }

        /// <summary>
        /// Generates the total clicks chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="autoCompleteReportData">The automatic complete report data.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private void GenerateTotalClicksChartData(Dictionary<string, JsonFacet> facetPivots, string reportPeriod, AutoCompleteReportData autoCompleteReportData, bool isPreviousYearOption)
        {
            var data = GetTotalData(facetPivots, null, reportPeriod);
            SetAutoCompleteReportData(data, autoCompleteReportData, isPreviousYearOption);
        }

        /// <summary>
        /// Generates the total keystrokes saved chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="autoCompleteReportData">The automatic complete report data.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private static void GenerateTotalKeystrokesSavedChartData(Dictionary<string, JsonFacet> facetPivots, string reportPeriod, AutoCompleteReportData autoCompleteReportData, bool isPreviousYearOption)
        {
            var data = GetTotalData(facetPivots, AppUsageIndex.TotalKeystrokesSaved, reportPeriod);
            SetTotalKeystrokesSavedChartData(data, autoCompleteReportData, isPreviousYearOption);
        }

        /// <summary>
        /// Sets the total keystrokes saved chart data.
        /// </summary>
        /// <param name="chartData">The chart data.</param>
        /// <param name="autoCompleteReportData">The automatic complete report data.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private static void SetTotalKeystrokesSavedChartData(IReadOnlyList<Dictionary<string, ICollection<TotalClicksReportData>>> chartData, AutoCompleteReportData autoCompleteReportData, bool isPreviousYearOption)
        {
            if (isPreviousYearOption)
            {
                autoCompleteReportData.PreviousYearChartData.AddRange(chartData[0].SelectMany(item => item.Value).ToList());
            }
            else
            {
                autoCompleteReportData.ChartData.AddRange(chartData[0].SelectMany(item => item.Value).ToList());
                autoCompleteReportData.Years.AddRange(chartData[0].Select(item => item.Key).ToList());
            }
        }

        /// <summary>
        /// Sets the automatic complete report data.
        /// </summary>
        /// <param name="chartData">The chart data.</param>
        /// <param name="autoCompleteReportData">The automatic complete report data.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private void SetAutoCompleteReportData(IReadOnlyList<Dictionary<string, ICollection<TotalClicksReportData>>> chartData, AutoCompleteReportData autoCompleteReportData, bool isPreviousYearOption)
        {
            var currentChartData = chartData[0].SelectMany(item => item.Value).ToList();
            currentChartData.ForEach(x => x.Name = AutoCompleteCategoryProvider.GetCategoryText(x.Name, UiCultureCode));
            if (isPreviousYearOption)
            {
                autoCompleteReportData.PreviousYearChartData.AddRange(currentChartData);
            }
            else
            {
                autoCompleteReportData.ChartData.AddRange(currentChartData);
                autoCompleteReportData.Years.AddRange(chartData[0].Select(item => item.Key).ToList());
            }
        }

        /// <summary>
        /// Gets the unique user data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Returns the unique user data.
        /// </returns>
        private static List<Dictionary<string, ICollection<TotalClicksReportData>>> GetUniqueUserData(Dictionary<string, JsonFacet> facetPivots, string reportPeriod)
        {
            var chartData = new List<Dictionary<string, ICollection<TotalClicksReportData>>>();
            if ((facetPivots != null) && facetPivots.Count > 0)
            {
                chartData = string.Equals(reportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase) ? GetYearWiseChartData(facetPivots) : GetUniqueUserPeriodWiseChartData(facetPivots);
            }
            return chartData;
        }

        /// <summary>
        /// Gets the year wise chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <returns>
        /// Year wise total and unique user count data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        private static List<Dictionary<string, ICollection<TotalClicksReportData>>> GetYearWiseChartData(Dictionary<string, JsonFacet> facetPivots)
        {
            var getTotalClicksReportData = new Dictionary<string, ICollection<TotalClicksReportData>>();
            if (facetPivots.HasItem())
            {
                foreach (var facetYearItem in facetPivots.Keys.Where(facetKey => facetPivots[facetKey].Buckets.Count > 0).SelectMany(facetKey => facetPivots[facetKey].Buckets))
                {
                    if (facetYearItem != null)
                    {
                        var totalClicksReportData = new List<TotalClicksReportData>();
                        if (facetYearItem.SubFacets.HasItem())
                        {
                            var categoryItem = facetYearItem;
                            foreach (var period in facetYearItem.SubFacets.Keys.SelectMany(x => categoryItem.SubFacets[x].Buckets))
                            {
                                if (!period.SubFacets.HasItem())
                                {
                                    totalClicksReportData.Add(new TotalClicksReportData { Name = period.Value, TotalCount = 0, Year = facetYearItem.Value, Period = facetYearItem.Value != null ? facetYearItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero) : "0" });
                                }
                                else
                                {
                                    foreach (var uniqueUser in period.SubFacets)
                                    {
                                        totalClicksReportData.Add(new TotalClicksReportData { Name = period.Value, TotalCount = Convert.ToInt32(uniqueUser.Value.Value, CultureInfo.InvariantCulture), Year = facetYearItem.Value, Period = facetYearItem.Value != null ? facetYearItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero) : "0" });
                                    }
                                }
                            }
                            getTotalClicksReportData.Add(facetYearItem.Value, totalClicksReportData);
                        }
                        else
                        {
                            totalClicksReportData.Add(new TotalClicksReportData { TotalCount = facetYearItem.Count, Year = facetYearItem.Value, Period = facetYearItem.Value != null ? facetYearItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero) : "0" });
                            getTotalClicksReportData.Add(facetYearItem.Value, totalClicksReportData);
                        }
                    }
                }
            }
            return new List<Dictionary<string, ICollection<TotalClicksReportData>>> { getTotalClicksReportData };
        }

        /// <summary>
        /// Gets the unique user period wise chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <returns>
        /// Period wise total unique user count data
        /// </returns>
        private static List<Dictionary<string, ICollection<TotalClicksReportData>>> GetUniqueUserPeriodWiseChartData(Dictionary<string, JsonFacet> facetPivots)
        {
            var totalCount = new Dictionary<string, ICollection<TotalClicksReportData>>();
            foreach (var facetYearItem in facetPivots[AppUsageIndex.Year].Buckets)
            {
                if (facetYearItem != null)
                {
                    var item = facetYearItem;
                    foreach (var facetItem in facetYearItem.SubFacets.Keys.SelectMany(x => item.SubFacets[x].Buckets))
                    {
                        var key = facetYearItem.Value + Hyphen + facetItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero);
                        var autoCompleteCategoryData = new List<TotalClicksReportData>();
                        if (!facetItem.SubFacets.HasItem())
                        {
                            autoCompleteCategoryData.Add(new TotalClicksReportData { TotalCount = 0, Year = item.Value, Period = facetItem.Value != null ? facetItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero) : "0" });
                            totalCount.Add(key, autoCompleteCategoryData);
                        }
                        else
                        {
                            var categoryItem = facetItem;
                            foreach (var period in facetItem.SubFacets.Keys.SelectMany(x => categoryItem.SubFacets[x].Buckets))
                            {
                                if (!period.SubFacets.HasItem())
                                {
                                    autoCompleteCategoryData.Add(new TotalClicksReportData { TotalCount = 0, Year = item.Value, Period = facetItem.Value != null ? facetItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero) : "0" });
                                }
                                else
                                {
                                    foreach (var uniqueUser in period.SubFacets)
                                    {
                                        autoCompleteCategoryData.Add(new TotalClicksReportData { Name = period.Value, TotalCount = Convert.ToInt32(uniqueUser.Value.Value, CultureInfo.InvariantCulture), Year = item.Value, Period = facetItem.Value != null ? facetItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero) : "0" });
                                    }
                                }
                            }
                            totalCount.Add(key, autoCompleteCategoryData);
                        }
                    }
                }
            }
            var chartData = new List<Dictionary<string, ICollection<TotalClicksReportData>>> { totalCount };
            return chartData;
        }

        /// <summary>
        /// Generates the unique users chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="autoCompleteReportData">The automatic complete report data.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private void GenerateUniqueUsersChartData(Dictionary<string, JsonFacet> facetPivots, string reportPeriod, AutoCompleteReportData autoCompleteReportData, bool isPreviousYearOption)
        {
            var data = GetUniqueUserData(facetPivots, reportPeriod);
            SetAutoCompleteReportData(data, autoCompleteReportData, isPreviousYearOption);
        }

        #endregion
    }
}
