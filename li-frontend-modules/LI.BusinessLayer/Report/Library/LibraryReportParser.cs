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

namespace LI.BusinessLayer.Report.Library
{
    /// <summary>
    /// Library report parser class.
    /// </summary>
    public class LibraryReportParser : BusinessBase, ILibraryReportParser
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
        public LibraryReportParser(string subSiteCode, IEmptyFacetFiller emptyFacetFiller)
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
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Library report data
        /// </returns>
        public LibraryReportData Parse(SolrResult result, Model.BusinessModel.Reports.Library.LibraryReportRequest request)
        {
            LibraryReportData reportData = null;
            if (request != null && result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                reportData = new LibraryReportData();
                if (!string.IsNullOrWhiteSpace(request.ReportOption) && string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                {
                    var jsonFacetResultForPreviousYear = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, JsonFacet>>(Newtonsoft.Json.JsonConvert.SerializeObject(result.JsonFacet.Facets));
                    FillEmptyPeriods(ref jsonFacetResultForPreviousYear, request.StartDate.AddYears(-1).Date, request.EndDate.AddYears(-1).Date, request.ReportPeriod);
                    GenerateLibraryReportChartData(jsonFacetResultForPreviousYear, request.ReportPeriod, reportData, true);
                }
                var jsonFacetResult = result.JsonFacet.Facets;
                FillEmptyPeriods(ref jsonFacetResult, request.StartDate.Date, request.EndDate.Date, request.ReportPeriod);
                GenerateLibraryReportChartData(jsonFacetResult, request.ReportPeriod, reportData, false);
            }
            return reportData;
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
        /// Generates the library report chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="libraryReportData">The library report data.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private static void GenerateLibraryReportChartData(Dictionary<string, JsonFacet> facetPivots, string reportPeriod, LibraryReportData libraryReportData, bool isPreviousYearOption)
        {
            var data = GetBaseChartData(facetPivots, reportPeriod);
            SetLibraryChartData(data, libraryReportData, isPreviousYearOption);
        }

        /// <summary>
        /// Gets the base chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Returns base count with unique user count data based on report option.
        /// </returns>
        private static List<Dictionary<string, string>> GetBaseChartData(Dictionary<string, JsonFacet> facetPivots, string reportPeriod)
        {
            var chartData = new List<Dictionary<string, string>>();
            if ((facetPivots != null) && facetPivots.Count > 0)
            {
                chartData.Add(string.Equals(reportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase) ? GetYearWiseTotalUsageOfLibraryBooksChartData(facetPivots) : GetPeriodWiseChartData(facetPivots));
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
        private static Dictionary<string, string> GetPeriodWiseChartData(Dictionary<string, JsonFacet> facetPivots)
        {
            var getTotalUsageOfLibraryBookCount = new Dictionary<string, string>();
            foreach (var facetKey in facetPivots.Keys)
            {
                if (facetPivots[facetKey].Buckets != null && facetPivots[facetKey].Buckets.Count > 0)
                {
                    foreach (var facetYearItem in facetPivots[facetKey].Buckets)
                    {
                        if (facetYearItem != null &&  facetYearItem.SubFacets != null && facetYearItem.SubFacets.Count > 0)
                        {
                            var item = facetYearItem;
                            foreach (var period in facetYearItem.SubFacets.Keys.SelectMany(user => item.SubFacets[user].Buckets))
                            {
                                ProcessForTotalCount(period, getTotalUsageOfLibraryBookCount, facetYearItem);
                            }
                        }
                    }
                }
            }
            return getTotalUsageOfLibraryBookCount;
        }

        /// <summary>
        /// Gets the year wise total usage of library books chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <returns>
        /// The year wise total usage of library books chart data.
        /// </returns>
        private static Dictionary<string, string> GetYearWiseTotalUsageOfLibraryBooksChartData(Dictionary<string, JsonFacet> facetPivots)
        {
            var getTotalUsageOfLibraryBookCount = new Dictionary<string, string>();
            if (facetPivots != null && facetPivots.Count > 0)
            {
                foreach (var facetYearItem in facetPivots[AppUsageIndex.Year].Buckets)
                {
                    getTotalUsageOfLibraryBookCount.Add(facetYearItem.Value, facetYearItem.Count > 0 ? facetYearItem.Count.ToString(CultureInfo.InvariantCulture) : Zero);
                }
            }
            return getTotalUsageOfLibraryBookCount ;
        }

        /// <summary>
        /// Processes for total count.
        /// </summary>
        /// <param name="period">The period.</param>
        /// <param name="getUsageOfLibraryBooks">The get usage of library books.</param>
        /// <param name="facetYearItem">The facet year item.</param>
        private static void ProcessForTotalCount(JsonFacetBucket period, IDictionary<string, string> getUsageOfLibraryBooks, JsonFacetBucket facetYearItem)
        {
            getUsageOfLibraryBooks.Add(string.Concat(facetYearItem.Value, Hyphen, period.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0')), period.Count > 0 ? period.Count.ToString(CultureInfo.InvariantCulture) : Zero);
        }

        /// <summary>
        /// Sets the library chart data.
        /// </summary>
        /// <param name="chartData">The chart data.</param>
        /// <param name="libraryReportData">The library report data.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private static void SetLibraryChartData(List<Dictionary<string, string>> chartData, LibraryReportData libraryReportData, bool isPreviousYearOption)
        {
            var chartDatas = chartData[0].Select(item => new ChartData { Name = item.Key, Count = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture) }).ToList();
            if (isPreviousYearOption)
            {
                libraryReportData.PreviousYearChartData.AddRange(chartDatas);
            }
            else
            {
                libraryReportData.Charts.AddRange(chartDatas);
                libraryReportData.Years.AddRange(chartData[0].Select(item => item.Key).ToList());
            }
        }

        #endregion
    }
}
