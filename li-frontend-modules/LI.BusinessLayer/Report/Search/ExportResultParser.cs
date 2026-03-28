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
    /// Export Result parser.
    /// </summary>
    public class ExportResultParser : BusinessBase, IExportResultParser
    {
        #region Member variables

        /// <summary>
        /// The fill empty facet
        /// </summary>
        private readonly IEmptyFacetFiller _fillEmptyFacet;

        /// <summary>
        /// The chart result parser
        /// </summary>
        private readonly IChartResultParser _chartResultParser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportResultParser"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="fillEmptyFacet">The fill empty facet.</param>
        /// <param name="chartResultParser">The chart result parser.</param>
        public ExportResultParser(string subSiteCode, IEmptyFacetFiller fillEmptyFacet, IChartResultParser chartResultParser)
        {
            _fillEmptyFacet = fillEmptyFacet;
            _chartResultParser = chartResultParser;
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
        /// Parses the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// List of data for export
        /// </returns>
        public ExportReport Parse(SolrResult result, SearchReportRequest request)
        {
            if (result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                var exportReportData = new ExportReport();
                if (!string.IsNullOrWhiteSpace(request.ReportOption) && string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                {
                    var jsonFacetResultForPreviousYear = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, JsonFacet>>(Newtonsoft.Json.JsonConvert.SerializeObject(result.JsonFacet.Facets));
                    FillEmptyPeriods(ref jsonFacetResultForPreviousYear, request.StartDate.AddYears(-1).Date, request.EndDate.AddYears(-1).Date, request.ReportPeriod);
                    GetExportReportData(jsonFacetResultForPreviousYear, exportReportData, request.IsApplyUniqueUser, true);
                }
                var jsonFacetResult = result.JsonFacet.Facets;
                FillEmptyPeriods(ref jsonFacetResult, request.StartDate.Date, request.EndDate.Date, request.ReportPeriod);
                GetExportReportData(jsonFacetResult, exportReportData, request.IsApplyUniqueUser, false);
                return exportReportData;
            }
            return null;
        }

        /// <summary>
        /// Parses the total searches per segment chart data.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// List of data for export
        /// </returns>
        public ExportReport ParseTotalSearchesPerSegmentChartData(SolrResult result)
        {
            if (result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                var segmentChartData = _chartResultParser.ParseSegmentReport(result);
                if (segmentChartData.HasItem())
                {
                    var exportReport = new ExportReport();
                    exportReport.ExportSegmentChartData.AddRange(segmentChartData);
                    return exportReport;
                }
            }
            return null;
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
                var revisedData = new List<JsonFacetBucket>();
                if (facets[key].Buckets.Count > 0)
                {
                    revisedData.AddRange(_fillEmptyFacet.RefillFacets(periodData[ReportUtility.StartYear], periodData[ReportUtility.EndYear], key, facets, periodData, parentData, period));
                }
                facet.Buckets = revisedData;
                facetNew.Add(key, facet);
            }
            facets = facetNew;
        }

        /// <summary>
        /// Gets the export report data.
        /// </summary>
        /// <param name="facetPivot">The facet pivot.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private static void GetExportReportData(Dictionary<string, JsonFacet> facetPivot, ExportReport exportReportData, bool isApplyUniqueUser, bool isPreviousYearOption)
        {
            foreach (var item in facetPivot)
            {
                var exportData = new List<ExportData>();
                var parentPivotData = new Dictionary<string, string>();
                if (facetPivot.Any())
                {
                    var facet = new Dictionary<string, JsonFacet> { { item.Key, item.Value } };
                    GetFacets(facet, item.Key, parentPivotData, exportData, isApplyUniqueUser);
                }
                if (isApplyUniqueUser)
                {
                    if (!isPreviousYearOption)
                    {
                        exportReportData.ExportUniqueUserReportData.AddRange(exportData);
                    }
                    else
                    {
                        exportReportData.ExportPreviousYearUniqueUserReportData.AddRange(exportData);
                    }
                }
                else
                {
                    if (isPreviousYearOption)
                    {
                        exportReportData.ExportPreviousYearData.AddRange(exportData);
                    }
                    else
                    {
                        exportReportData.ExportData.AddRange(exportData);
                    }
                }
            }
        }

        /// <summary>
        /// Gets the facets.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <param name="subType">Type of the sub.</param>
        /// <param name="parentPivotData">The parent pivot data.</param>
        /// <param name="exportData">The export data.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        private static void GetFacets(Dictionary<string, JsonFacet> facet, string subType, Dictionary<string, string> parentPivotData, List<ExportData> exportData, bool isApplyUniqueUser)
        {
            foreach (var key in facet.Keys)
            {
                if (facet[key].Buckets == null || facet[key].Buckets.Count <= 0) continue;
                var newKey = key;
                foreach (var facetItem in facet[newKey].Buckets)
                {
                    if (key.Contains(","))
                    {
                        newKey = AppUsageIndex.Year;
                    }
                    if (parentPivotData.ContainsKey(newKey))
                    {
                        parentPivotData[newKey] = facetItem.Value;
                    }
                    else
                    {
                        parentPivotData.Add(newKey, facetItem.Value);
                    }
                    var subFacets = facetItem.SubFacets;
                    if ((subFacets == null) || subFacets.Count <= 0)
                    {
                        if (!isApplyUniqueUser)
                        {
                            FillReportData(parentPivotData, facetItem, exportData, subType, isApplyUniqueUser);
                        }
                        continue;
                    }
                    if (!subFacets.ContainsKey(AppUsageIndex.UniqueUsers))
                    {
                        GetFacets(subFacets, key, parentPivotData, exportData, isApplyUniqueUser);
                    }
                    else
                    {
                        FillReportData(parentPivotData, facetItem, exportData, subType, isApplyUniqueUser);
                    }
                }
            }
        }

        /// <summary>
        /// Fills the report data.
        /// </summary>
        /// <param name="parentPivotData">The parent pivot data.</param>
        /// <param name="facetItem">The facet item.</param>
        /// <param name="exportData">The export data.</param>
        /// <param name="subtype">The sub type.</param>
        /// <param name="isApplyUniqueUser">if set to true it is applied for unique user</param>
        private static void FillReportData(Dictionary<string, string> parentPivotData, JsonFacetBucket facetItem, ICollection<ExportData> exportData, string subtype, bool isApplyUniqueUser)
        {
            if ((parentPivotData != null) && parentPivotData.Count > 0 && exportData != null && facetItem != null && facetItem.Count > 0)
            {
                var exportInfo = new ExportData { Year = Convert.ToInt32(parentPivotData["Year"], CultureInfo.InvariantCulture) };
                if (subtype == AppUsageIndex.Week)
                {
                    exportInfo.Subtype = Convert.ToInt32(parentPivotData["Week"], CultureInfo.InvariantCulture);
                }
                if (subtype == AppUsageIndex.Month)
                {
                    exportInfo.Subtype = Convert.ToInt32(parentPivotData["Month"], CultureInfo.InvariantCulture);
                }
                if (subtype == AppUsageIndex.Quarter)
                {
                    exportInfo.Subtype = Convert.ToInt32(parentPivotData["Quarter"], CultureInfo.InvariantCulture);
                }
                if (parentPivotData.Keys.ContainsWithoutCase("SearchTypeID"))
                {
                    exportInfo.SearchTypeId = Convert.ToInt32(parentPivotData["SearchTypeID"], CultureInfo.InvariantCulture);
                }
                if (isApplyUniqueUser)
                {
                    exportInfo.UniqueUsers = facetItem.SubFacets.First().Value.Value;
                }
                else
                {
                    exportInfo.SearchesTotal = facetItem.Count;
                }
                exportData.Add(exportInfo);
            }
        }

        #endregion
    }
}
