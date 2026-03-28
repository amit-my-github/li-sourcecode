using LI.BusinessLayer.Report.SourceUsage;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// Export Result parser.
    /// </summary>
    public class ExportResultParser : BusinessBase, IExportResultParser
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ChartResultParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public ExportResultParser(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Result for export
        /// </returns>
        public ExportReportData Parse(SolrResult result)
        {
            var exportReportData = new ExportReportData();
            if (result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                var facetPivot = result.JsonFacet.Facets;
                foreach (var item in facetPivot)
                {
                    var exportDatas = new List<ExportData>();
                    var parentPivotData = new Dictionary<string, string>();
                    if (facetPivot.Any())
                    {
                        var facet = new Dictionary<string, JsonFacet> { { item.Key, item.Value } };
                        GetFacets(facet, item.Key, parentPivotData, exportDatas);
                    }
                    if (item.Key == string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}{4}", AppUsageIndex.Year, ",", AppUsageIndex.Week, ",", AppUsageIndex.SearchTypeId))
                    {
                        exportReportData.WeeklyData = exportDatas;
                    }
                    if (item.Key == string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}{4}", AppUsageIndex.Year, ",", AppUsageIndex.Month, ",", AppUsageIndex.SearchTypeId))
                    {
                        exportReportData.MonthlyData = exportDatas;
                    }
                    if (item.Key == string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}{4}", AppUsageIndex.Year, ",", AppUsageIndex.Quarter, ",", AppUsageIndex.SearchTypeId))
                    {
                        exportReportData.QuarterlyData = exportDatas;
                    }
                    if (item.Key == string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", AppUsageIndex.Year, ",", AppUsageIndex.SearchTypeId))
                    {
                        exportReportData.YearlyData = exportDatas;
                    }
                }

                return exportReportData;
            }
            return null;
        }

        /// <summary>
        /// Parses the specified source usage result.
        /// </summary>
        /// <param name="solrResult">The solr result.</param>
        /// <param name="exportRequestData">The export request data.</param>
        /// <returns>
        /// List of data for export source usage
        /// </returns>
        public SourceUsageReportExportData ParseSourceUsage(SolrResult solrResult, ExportRequest exportRequestData)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                var exportReportData = new SourceUsageReportExportData();
                var sourceUsageExportDatas = new Dictionary<string, Dictionary<string, List<SourceReportExportData>>>();
                if (solrResult?.JsonFacet != null)
                {
                    var facetPivot = solrResult.JsonFacet.Facets;
                    foreach (var facet in facetPivot)
                    {
                        var parentPivotData = new Dictionary<string, string>();
                        var sourceUsageExportData = new Dictionary<string, List<SourceReportExportData>>();
                        if (facetPivot[facet.Key].Buckets.Count > 0)
                        {
                            GetFacetsForSourceReportExport(facet, sourceUsageExportData, parentPivotData, exportRequestData);
                        }
                        sourceUsageExportDatas.Add(facet.Key, sourceUsageExportData);
                    }
                    exportReportData.SourceUsageExportData = sourceUsageExportDatas;
                    return exportReportData;
                }
                return null;
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Debug("SourceUsageLog - [ParseSourceUsage]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Gets the facets.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <param name="subType">Type of the sub.</param>
        /// <param name="parentPivotData">The parent pivot data.</param>
        /// <param name="exportDatas">The export datas.</param>
        private void GetFacets(Dictionary<string, JsonFacet> facet, string subType, Dictionary<string, string> parentPivotData, List<ExportData> exportDatas)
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
                    if ((subFacets == null) || subFacets.Count <= 0) continue;
                    if (!subFacets.ContainsKey(AppUsageIndex.UniqueUsers))
                    {
                        GetFacets(subFacets, key, parentPivotData, exportDatas);
                    }
                    else
                    {
                        ReportUtility.FillReportData(parentPivotData, facetItem, exportDatas, subType);
                    }
                }
            }
        }

        /// <summary>
        /// Gets the facets for source report export.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <param name="resultData">The result data.</param>
        /// <param name="parentPivotData">The parent pivot data.</param>
        /// <param name="exportRequestData">The export request data.</param>
        private void GetFacetsForSourceReportExport(KeyValuePair<string, JsonFacet> facet, Dictionary<string, List<SourceReportExportData>> resultData, Dictionary<string, string> parentPivotData, ExportRequest exportRequestData)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                if (facet.Value.Buckets.Count > 0)
                {
                    var key = facet.Key;
                    foreach (var facetItem in facet.Value.Buckets)
                    {
                        if (facet.Key.Contains(","))
                        {
                            if (exportRequestData.IsPublicationTitleAvailable)
                            {
                                key = AppUsageIndex.CompanyId;
                            }
                            else if (exportRequestData.IsSingleCompanySelectedWithMultipleDepartment)
                            {
                                key = facet.Key.Contains(AppUsageIndex.Department) ? AppUsageIndex.Department : DepartmentType.NoDepartment;
                            }
                            else
                            {
                                key = AppUsageIndex.Year;
                            }
                        }
                        if (parentPivotData.ContainsKey(key))
                        {
                            parentPivotData[key] = facetItem.Value;
                        }
                        else
                        {
                            parentPivotData.Add(key, facetItem.Value);
                        }
                        if (facetItem.SubFacets != null)
                        {
                            var subFacets = facetItem.SubFacets.FirstOrDefault();
                            if (!string.IsNullOrWhiteSpace(subFacets.Key))
                            {
                                if (string.Equals(subFacets.Key, AppUsageIndex.UniqueUsers, StringComparison.OrdinalIgnoreCase))
                                {
                                    FillSourceReportData(resultData, parentPivotData, facetItem, exportRequestData);
                                }
                                else
                                {
                                    GetFacetsForSourceReportExport(subFacets, resultData, parentPivotData, exportRequestData);
                                }
                            }
                            else
                            {
                                FillSourceReportData(resultData, parentPivotData, facetItem, exportRequestData);
                            }
                        }
                    }
                }
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Debug("SourceUsageLog - [GetFacetsForSourceReportExport]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Fills the source report data.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="parentPivotData">The parent pivot data.</param>
        /// <param name="facetItem">The facet item.</param>
        /// <param name="exportRequestData">The export request data.</param>
        private static void FillSourceReportData(Dictionary<string, List<SourceReportExportData>> resultData, IReadOnlyDictionary<string, string> parentPivotData, JsonFacetBucket facetItem, ExportRequest exportRequestData)
        {
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            try
            {
                var userView = UniqueUserViewCount(facetItem);
                int totalView = facetItem.Count;
                var key = GetFacetKey(parentPivotData, exportRequestData);
                var matchKey = CheckDuplicateKey(resultData, key);
                if (!string.IsNullOrWhiteSpace(matchKey))
                {
                    var matchingResultData = resultData[matchKey].Find(item => item.Year == parentPivotData[parentPivotData.ElementAt(0).Key] && item.Period == parentPivotData[parentPivotData.ElementAt(1).Key]);
                    if (exportRequestData.IsPublicationTitleAvailable || exportRequestData.IsSingleCompanySelectedWithMultipleDepartment)
                    {
                        var selectedpubisherAndPublicationTitle = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", parentPivotData[AppUsageIndex.Publisher].Trim(), TextSymbol.StringSeparatorSpecialPlusMinus, parentPivotData[AppUsageIndex.DocumentSource].Trim());
                        matchingResultData = resultData[matchKey].Find(item => item.Year == parentPivotData[parentPivotData.ElementAt(1).Key] && item.Period == parentPivotData[parentPivotData.ElementAt(2).Key] && string.Equals(item.PublisherAndPublicationTitle, selectedpubisherAndPublicationTitle, StringComparison.OrdinalIgnoreCase));
                    }
                    if (matchingResultData != null)
                    {
                        matchingResultData.TotalViewCount = matchingResultData.TotalViewCount + totalView;
                        matchingResultData.UniqueUserViewCount = matchingResultData.UniqueUserViewCount + userView;
                    }
                    else
                    {
                        resultData[matchKey].Add(new SourceReportExportData
                        {
                            Year = exportRequestData.IsPublicationTitleAvailable || (exportRequestData.IsSingleCompanySelectedWithMultipleDepartment && parentPivotData.ContainsKey(AppUsageIndex.Department)) ? parentPivotData[parentPivotData.ElementAt(1).Key] : parentPivotData[parentPivotData.ElementAt(0).Key],
                            Period = exportRequestData.IsPublicationTitleAvailable || (exportRequestData.IsSingleCompanySelectedWithMultipleDepartment && parentPivotData.ContainsKey(AppUsageIndex.Department)) ? parentPivotData[parentPivotData.ElementAt(2).Key] : parentPivotData[parentPivotData.ElementAt(1).Key],
                            TotalViewCount = totalView,
                            UniqueUserViewCount = userView,
                            PublisherAndPublicationTitle = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", parentPivotData[AppUsageIndex.Publisher].Trim(), TextSymbol.StringSeparatorSpecialPlusMinus, parentPivotData[AppUsageIndex.DocumentSource].Trim())
                        });
                    }
                }
                else
                {
                    var list = new List<SourceReportExportData>
                {
                    new SourceReportExportData
                    {
                        Year = exportRequestData.IsPublicationTitleAvailable || (exportRequestData.IsSingleCompanySelectedWithMultipleDepartment && parentPivotData.ContainsKey(AppUsageIndex.Department)) ? parentPivotData[parentPivotData.ElementAt(1).Key] : parentPivotData[parentPivotData.ElementAt(0).Key],
                        Period = exportRequestData.IsPublicationTitleAvailable || (exportRequestData.IsSingleCompanySelectedWithMultipleDepartment && parentPivotData.ContainsKey(AppUsageIndex.Department)) ? parentPivotData[parentPivotData.ElementAt(2).Key] : parentPivotData[parentPivotData.ElementAt(1).Key],
                        TotalViewCount = totalView,
                        UniqueUserViewCount = userView,
                        PublisherAndPublicationTitle = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", parentPivotData[AppUsageIndex.Publisher].Trim(), TextSymbol.StringSeparatorSpecialPlusMinus, parentPivotData[AppUsageIndex.DocumentSource].Trim())
                    }
                };
                    resultData.Add(key, list);
                }
                if (exportRequestData.IsPublicationTitleAvailable)
                {
                    FillResultDataForTotalUsageCount(resultData, parentPivotData, totalView, userView);
                }
            }
            finally
            {
                timer.Stop();
                ApplicationLogManager.Logger.Debug("SourceUsageLog - [FillSourceReportData]: " + timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Uniques the user view count.
        /// </summary>
        /// <param name="facetItem">The facet item.</param>
        /// <returns>
        /// Returns Int32
        /// </returns>
        private static int UniqueUserViewCount(JsonFacetBucket facetItem)
        {
            int userView;
            var subfacet = facetItem.SubFacets;
            if ((subfacet != null) && subfacet.Count > 0)
            {
                userView = Convert.ToInt32(subfacet.First().Value.Value, CultureInfo.InvariantCulture);
            }
            else
            {
                userView = 0;
            }
            return userView;
        }

        /// <summary>
        /// Gets the facet key.
        /// </summary>
        /// <param name="parentPivotData">The parent pivot data.</param>
        /// <param name="exportRequestData">The export request data.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string GetFacetKey(IReadOnlyDictionary<string, string> parentPivotData, ExportRequest exportRequestData)
        {
            var key = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", parentPivotData[AppUsageIndex.Publisher].Trim(), TextSymbol.StringSeparatorSpecialPlusMinus, parentPivotData[AppUsageIndex.DocumentSource].Trim());
            if (exportRequestData.IsPublicationTitleAvailable)
            {
                key = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}{4}", parentPivotData[AppUsageIndex.CompanyId], TextSymbol.StringSeparatorSpecialPlusMinus, parentPivotData[AppUsageIndex.Publisher].Trim(), TextSymbol.StringSeparatorSpecialPlusMinus, parentPivotData[AppUsageIndex.DocumentSource].Trim());
            }
            else if (exportRequestData.IsSingleCompanySelectedWithMultipleDepartment)
            {
                key = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}{4}", parentPivotData.ContainsKey(AppUsageIndex.Department) ? parentPivotData[AppUsageIndex.Department] : "-geen-", TextSymbol.StringSeparatorSpecialPlusMinus, parentPivotData[AppUsageIndex.Publisher].Trim(), TextSymbol.StringSeparatorSpecialPlusMinus, parentPivotData[AppUsageIndex.DocumentSource].Trim());
            }
            return key;
        }

        /// <summary>
        /// Fills the result data for total usage count.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="parentPivotData">The parent pivot data.</param>
        /// <param name="totalView">The total view.</param>
        /// <param name="userView">The user view.</param>
        private static void FillResultDataForTotalUsageCount(Dictionary<string, List<SourceReportExportData>> resultData, IReadOnlyDictionary<string, string> parentPivotData, int totalView, int userView)
        {
            string totalUsageCountKey = CompanyFilterType.AllCompanies;
            var matchKey = CheckDuplicateKey(resultData, totalUsageCountKey);
            if (!string.IsNullOrWhiteSpace(matchKey))
            {
                var data = resultData[matchKey].Find(item => item.Year == parentPivotData[parentPivotData.ElementAt(1).Key] && item.Period == parentPivotData[parentPivotData.ElementAt(2).Key]);
                if (data != null)
                {
                    data.TotalViewCount = data.TotalViewCount + totalView;
                    data.UniqueUserViewCount = data.UniqueUserViewCount + userView;
                }
                else
                {
                    resultData[matchKey].Add(new SourceReportExportData
                    {
                        Year = parentPivotData[parentPivotData.ElementAt(1).Key],
                        Period = parentPivotData[parentPivotData.ElementAt(2).Key],
                        TotalViewCount = totalView,
                        UniqueUserViewCount = userView
                    });
                }
            }
            else
            {
                var list = new List<SourceReportExportData>
                {
                    new SourceReportExportData
                    {
                        Year = parentPivotData[parentPivotData.ElementAt(1).Key],
                        Period = parentPivotData[parentPivotData.ElementAt(2).Key],
                        TotalViewCount = totalView,
                        UniqueUserViewCount = userView,
                    }
                };
                resultData.Add(totalUsageCountKey, list);
            }
        }

        /// <summary>
        /// Checks the duplicate key.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="key">The key.</param>
        /// <returns></returns>
        private static string CheckDuplicateKey(Dictionary<string, List<SourceReportExportData>> resultData, string key)
        {
            if ((resultData != null) && resultData.Count > 0 && (key != null))
            {
                var match = (from item in resultData where string.Equals(item.Key, key, StringComparison.OrdinalIgnoreCase) select item).FirstOrDefault();
                if (match.Key != null)
                {
                    return match.Key;
                }
            }
            return string.Empty;
        }

        #endregion

    }
}
