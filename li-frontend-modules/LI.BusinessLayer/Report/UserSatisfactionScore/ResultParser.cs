using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.UserSatisfactionScore;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.UserSatisfactionScore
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
        /// Parses the report result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        public UserSatisfactionScoreData ParseReportResult(SolrResult result, UserSatisfactionScoreReportRequest requestData)
        {
            var userSatisfactionScoreData = new UserSatisfactionScoreData();
            if (requestData != null && result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                if (!string.IsNullOrWhiteSpace(requestData.ReportOption) && string.Equals(requestData.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                {
                    var jsonFacetResultForPreviousYear = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, JsonFacet>>(Newtonsoft.Json.JsonConvert.SerializeObject(result.JsonFacet.Facets));
                    FillEmptyPeriods(ref jsonFacetResultForPreviousYear, requestData.StartDate.AddYears(-1).Date, requestData.EndDate.AddYears(-1).Date, requestData.ReportPeriod);
                    GenerateReportChartData(jsonFacetResultForPreviousYear, requestData.ReportPeriod, userSatisfactionScoreData, true);
                }
                var jsonFacetResult = result.JsonFacet.Facets;
                FillEmptyPeriods(ref jsonFacetResult, requestData.StartDate.Date, requestData.EndDate.Date, requestData.ReportPeriod);
                GenerateReportChartData(jsonFacetResult, requestData.ReportPeriod, userSatisfactionScoreData, false);
            }
            return userSatisfactionScoreData;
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
        /// Gets the report data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="timeInterval">The time interval.</param>
        /// <returns>
        /// Returns chart data
        /// </returns>
        private static List<Dictionary<string, string>> GetReportData(Dictionary<string, JsonFacet> facetPivots, string timeInterval)
        {
            var chartData = new List<Dictionary<string, string>>();
            if (facetPivots != null && facetPivots.Count > 0)
            {
                chartData.AddRange(timeInterval.Equals(AppUsageIndex.Year, StringComparison.OrdinalIgnoreCase) ? GetYearWiseChartData(facetPivots) : GetPeriodWiseChartData(facetPivots));
            }
            return chartData;
        }

        /// <summary>
        /// Generates the report chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="timeInterval">The time interval.</param>
        /// <param name="userSatisfactionScoreData">The user satisfaction score data.</param>
        /// <param name="isPreviousYearOption">if set to <c>true</c> [is previous year option].</param>
        private static void GenerateReportChartData(Dictionary<string, JsonFacet> facetPivots, string timeInterval, UserSatisfactionScoreData userSatisfactionScoreData, bool isPreviousYearOption)
        {
            var data = GetReportData(facetPivots, timeInterval);
            SetChartData(data, userSatisfactionScoreData, isPreviousYearOption);
        }

        /// <summary>
        /// Sets the chart data.
        /// </summary>
        /// <param name="chartData">The chart data.</param>
        /// <param name="userSatisfactionScoreData">The user satisfaction score data.</param>
        /// <param name="isPreviousYearOption">Set to true, if it is previous year option.</param>
        private static void SetChartData(IReadOnlyList<Dictionary<string, string>> chartData, UserSatisfactionScoreData userSatisfactionScoreData, bool isPreviousYearOption)
        {
            var chartRecords = chartData[0].Select(item => new ChartData { Name = item.Key, Count = Convert.ToInt32(Math.Round(Convert.ToDouble(item.Value, CultureInfo.CurrentCulture))) }).ToList();
            if (isPreviousYearOption)
            {
                userSatisfactionScoreData.PreviousYearChartData.AddRange(chartRecords);
            }
            else
            {
                userSatisfactionScoreData.Charts.AddRange(chartRecords);
                userSatisfactionScoreData.Years.AddRange(chartData[0].Select(item => item.Key).ToList());
            }
        }

        /// <summary>
        /// Gets the period wise chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <returns>
        /// Returns period wise chart data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        private static ICollection<Dictionary<string, string>> GetPeriodWiseChartData(Dictionary<string, JsonFacet> facetPivots)
        {
            var averageSatisfactionScoreCount = new Dictionary<string, string>();
            if (facetPivots.HasItem())
            {
                foreach (var facetKey in facetPivots.Keys)
                {
                    if (!facetPivots[facetKey].Buckets.HasItem()) continue;
                    foreach (var facetYearItem in facetPivots[facetKey].Buckets)
                    {
                        if (facetYearItem.SubFacets.HasItem())
                        {
                            var item = facetYearItem;
                            foreach (var period in facetYearItem.SubFacets.Keys.SelectMany(avg => item.SubFacets[avg].Buckets))
                            {
                                averageSatisfactionScoreCount.Add(string.Concat(facetYearItem.Value, '-', period.Value != null ? period.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') : "0"), period.SubFacets.HasItem() && period.SubFacets.ContainsKey(AppUsageIndex.AverageSatisfactionScore) ? period.SubFacets[AppUsageIndex.AverageSatisfactionScore].Value.ToString() : "0");
                            }
                        }
                    }
                }
            }
            return new List<Dictionary<string, string>> { averageSatisfactionScoreCount };
        }

        /// <summary>
        /// Gets the year wise chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <returns>
        /// Returns year wise chart data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        private static ICollection<Dictionary<string, string>> GetYearWiseChartData(Dictionary<string, JsonFacet> facetPivots)
        {
            var averageSatisfactionScoreCount = new Dictionary<string, string>();
            if (facetPivots.HasItem())
            {
                foreach (var facetYearItem in facetPivots[AppUsageIndex.Year].Buckets)
                {
                    averageSatisfactionScoreCount.Add(facetYearItem.Value, facetYearItem.SubFacets[AppUsageIndex.AverageSatisfactionScore].Value.ToString());
                }
            }
            return new List<Dictionary<string, string>> { averageSatisfactionScoreCount };
        }

        #endregion
    }
}
