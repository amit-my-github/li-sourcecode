using LI.BusinessLayer.Report.UserVisit;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports;
using LI.Resources.Localization;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// Export user visit result parser class.
    /// </summary>
    public class ExportUserVisitResultParser : BusinessBase, IExportUserVisitResultParser
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ChartResultParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public ExportUserVisitResultParser(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified user visit result.
        /// </summary>
        /// <param name="solrResult">The solr result.</param>
        /// <param name="exportRequestData">The export request data.</param>
        /// <returns>
        /// List of data for export user visit
        /// </returns>
        public UserVisitReportExportData ParseVisitUsage(SolrResult solrResult, ExportRequest exportRequestData)
        {
            var exportReportData = new UserVisitReportExportData();
            var userVisitExportDatas = new List<Dictionary<string, List<VisitReportExportData>>>();
            if (solrResult != null && solrResult.JsonFacet != null)
            {
                var facetPivot = solrResult.JsonFacet.Facets;
                foreach (var facet in facetPivot)
                {
                    var parentPivotData = new Dictionary<string, string>();
                    var userVisitExportData = new Dictionary<string, List<VisitReportExportData>>();
                    if (facetPivot[facet.Key].Buckets.Count > 0)
                    {
                        GetFacetsForUserVisitReportExport(facet, userVisitExportData, parentPivotData, exportRequestData);
                    }
                    userVisitExportDatas.Add(userVisitExportData);
                }
                exportReportData.UserVisitExportData = userVisitExportDatas;
                return exportReportData;
            }
            return null;
        }

        /// <summary>
        /// Gets the facets for user visit report export.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <param name="resultData">The result data.</param>
        /// <param name="parentPivotData">The parent pivot data.</param>
        /// <param name="exportRequestData">The export request data.</param>
        private void GetFacetsForUserVisitReportExport(KeyValuePair<string, JsonFacet> facet, Dictionary<string, List<VisitReportExportData>> resultData, Dictionary<string, string> parentPivotData, ExportRequest exportRequestData)
        {
            if (facet.Value.Buckets.Count > 0)
            {
                var key = facet.Key;
                foreach (var facetItem in facet.Value.Buckets)
                {
                    if (facet.Key.Contains(","))
                    {
                        var departmentKey = facet.Key.Contains(AppUsageIndex.Department) ? AppUsageIndex.Department : DepartmentType.NoDepartment;
                        key = exportRequestData.IsSingleCompanySelectedWithMultipleDepartment ? departmentKey : AppUsageIndex.Year;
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
                                FillUserVisitReportData(resultData, parentPivotData, facetItem, exportRequestData);
                            }
                            else
                            {
                                GetFacetsForUserVisitReportExport(subFacets, resultData, parentPivotData, exportRequestData);
                                GetFacetsForMissingUserVisitReportExport(subFacets, resultData, parentPivotData, exportRequestData);
                            }
                        }
                        else
                        {
                            FillUserVisitReportData(resultData, parentPivotData, facetItem, exportRequestData);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the facets for missing user visit report export.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <param name="resultData">The result data.</param>
        /// <param name="parentPivotData">The parent pivot data.</param>
        /// <param name="exportRequestData">The export request data.</param>
        private void GetFacetsForMissingUserVisitReportExport(KeyValuePair<string, JsonFacet> facet, Dictionary<string, List<VisitReportExportData>> resultData, Dictionary<string, string> parentPivotData, ExportRequest exportRequestData)
        {
            if (facet.Value.Missing != null)
            {
                var key = facet.Key;

                if (facet.Key.Contains(","))
                {
                    var departmentKey = facet.Key.Contains(AppUsageIndex.Department) ? AppUsageIndex.Department : DepartmentType.NoDepartment;
                    key = exportRequestData.IsSingleCompanySelectedWithMultipleDepartment ? departmentKey : AppUsageIndex.Year;
                }
                if (parentPivotData.ContainsKey(key))
                {
                    parentPivotData[key] = "--" + TextResourceManager.GetResource(TextResourceKeys.UserVisitExportReportNone, UiCultureCode) + "--";
                }
                else
                {
                    if (facet.Value.Missing.Value != null)
                    {
                        parentPivotData.Add(key, facet.Value.Missing.Value);
                    }
                }
                if (facet.Value.Missing.SubFacets != null)
                {
                    var subFacets = facet.Value.Missing.SubFacets.FirstOrDefault();
                    if (!string.IsNullOrWhiteSpace(subFacets.Key))
                    {
                        if (string.Equals(subFacets.Key, AppUsageIndex.UniqueUsers, StringComparison.OrdinalIgnoreCase))
                        {
                            FillUserVisitReportData(resultData, parentPivotData, facet.Value.Missing, exportRequestData);
                        }
                        else
                        {
                            GetFacetsForUserVisitReportExport(subFacets, resultData, parentPivotData, exportRequestData);
                        }
                    }
                    else
                    {
                        FillUserVisitReportData(resultData, parentPivotData, facet.Value.Missing, exportRequestData);
                    }
                }

            }
        }

        /// <summary>
        /// Fills the user visit report data.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="parentPivotData">The parent pivot data.</param>
        /// <param name="facetItem">The facet item.</param>
        /// <param name="exportRequestData">The export request data.</param>
        private static void FillUserVisitReportData(Dictionary<string, List<VisitReportExportData>> resultData, IReadOnlyDictionary<string, string> parentPivotData, JsonFacetBucket facetItem, ExportRequest exportRequestData)
        {
            var userView = UniqueUserViewCount(facetItem);
            var totalView = facetItem.Count;
            var key = parentPivotData.ContainsKey("CustomerSegment") ? GetFacetKey(parentPivotData, exportRequestData) : ReportVisit.Geen;
            var matchKey = CheckDuplicateKey(resultData, key);
            var request = new VisitReportExportRequest { ParentPivotData = parentPivotData, TotalViewCount = totalView, TotalUserViewCount = userView, ExportData = exportRequestData, MatchKey = matchKey };
            if (resultData.Count > 0 && resultData.ContainsKey(ReportVisit.Geen) && parentPivotData.Count == 1)
            {
                AddMissingSegment(request, resultData);
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(matchKey))
                {
                    AddSegment(request, resultData);
                }
                else
                {
                    var list = new List<VisitReportExportData>();
                    var visitReportExportData = new VisitReportExportData
                    {
                        Year = (exportRequestData.IsSingleCompanySelectedWithMultipleDepartment && parentPivotData.ContainsKey("Department")) ? parentPivotData[parentPivotData.ElementAt(1).Key] : parentPivotData[parentPivotData.ElementAt(0).Key],
                        TotalViewCount = totalView,
                        UniqueUserViewCount = userView,
                        SegmentName = parentPivotData.ContainsKey("CustomerSegment") ? parentPivotData["CustomerSegment"].Trim() : ReportVisit.Geen
                    };
#pragma warning disable IDE0045 // Convert to conditional expression
                    if (parentPivotData.Count == 1)
                    {
                        visitReportExportData.Period = parentPivotData.ContainsKey("CustomerSegment") ? parentPivotData["CustomerSegment"].Trim() : ReportVisit.Geen;
                    }
                    else
                    {
                        visitReportExportData.Period = (exportRequestData.IsSingleCompanySelectedWithMultipleDepartment && parentPivotData.ContainsKey("Department")) ? parentPivotData[parentPivotData.ElementAt(2).Key] : parentPivotData[parentPivotData.ElementAt(1).Key];
                    }
#pragma warning restore IDE0045 // Convert to conditional expression
                    list.Add(visitReportExportData);
                    resultData.Add(key, list);
                }
            }
        }

        /// <summary>
        /// Adds the segment.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="visitReportExportData"></param>
        private static void AddSegment(VisitReportExportRequest request, Dictionary<string, List<VisitReportExportData>> visitReportExportData)
        {
            var matchingResultData = visitReportExportData[request.MatchKey].Find(item => item.Year == request.ParentPivotData[request.ParentPivotData.ElementAt(0).Key] && item.Period == request.ParentPivotData[request.ParentPivotData.ElementAt(1).Key]);
            if (request.ExportData.IsSingleCompanySelectedWithMultipleDepartment)
            {
                var selectedSegment = request.ParentPivotData.ContainsKey("CustomerSegment") ? request.ParentPivotData["CustomerSegment"].Trim() : ReportVisit.Geen;
                matchingResultData = visitReportExportData[request.MatchKey].Find(item => item.Year == request.ParentPivotData[request.ParentPivotData.ElementAt(1).Key] && item.Period == request.ParentPivotData[request.ParentPivotData.ElementAt(2).Key] && string.Equals(item.SegmentName, selectedSegment, StringComparison.OrdinalIgnoreCase));
            }
            if (matchingResultData != null)
            {
                matchingResultData.TotalViewCount += request.TotalViewCount;
                matchingResultData.UniqueUserViewCount += request.TotalUserViewCount;
            }
            else
            {
                visitReportExportData[request.MatchKey].Add(new VisitReportExportData
                {
                    Year = (request.ExportData.IsSingleCompanySelectedWithMultipleDepartment && request.ParentPivotData.ContainsKey("Department")) ? request.ParentPivotData[request.ParentPivotData.ElementAt(1).Key] : request.ParentPivotData[request.ParentPivotData.ElementAt(0).Key],
                    Period = (request.ExportData.IsSingleCompanySelectedWithMultipleDepartment && request.ParentPivotData.ContainsKey("Department")) ? request.ParentPivotData[request.ParentPivotData.ElementAt(2).Key] : request.ParentPivotData[request.ParentPivotData.ElementAt(1).Key],
                    TotalViewCount = request.TotalViewCount,
                    UniqueUserViewCount = request.TotalUserViewCount,
                    SegmentName = request.ParentPivotData.ContainsKey("CustomerSegment") ? string.Format(CultureInfo.InvariantCulture, "{0}", request.ParentPivotData["CustomerSegment"].Trim()) : ReportVisit.Geen
                });
            }
        }

        /// <summary>
        /// Adds the missing segment.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="visitReportExportData">The visit report export data.</param>
        private static void AddMissingSegment(VisitReportExportRequest request, Dictionary<string, List<VisitReportExportData>> visitReportExportData)
        {
            var key = request.ParentPivotData.ContainsKey("CustomerSegment") ? GetFacetKey(request.ParentPivotData, request.ExportData) : ReportVisit.Geen;
            var matchingResultData = visitReportExportData[key].Find(item => item.Year == request.ParentPivotData[request.ParentPivotData.ElementAt(0).Key] && item.Period == request.ParentPivotData[request.ParentPivotData.ElementAt(1).Key]);
            if (matchingResultData == null)
            {
                visitReportExportData[key].Add(new VisitReportExportData
                {
                    Year = (request.ExportData.IsSingleCompanySelectedWithMultipleDepartment && request.ParentPivotData.ContainsKey("Department")) ? request.ParentPivotData[request.ParentPivotData.ElementAt(1).Key] : request.ParentPivotData[request.ParentPivotData.ElementAt(0).Key],
                    Period = request.ParentPivotData.ContainsKey("CustomerSegment") ? string.Format(CultureInfo.InvariantCulture, "{0}", request.ParentPivotData["CustomerSegment"].Trim()) : ReportVisit.Geen,
                    TotalViewCount = request.TotalViewCount,
                    UniqueUserViewCount = request.TotalUserViewCount,
                    SegmentName = request.ParentPivotData.ContainsKey("CustomerSegment") ? string.Format(CultureInfo.InvariantCulture, "{0}", request.ParentPivotData["CustomerSegment"].Trim()) : ReportVisit.Geen
                });
            }
        }

        /// <summary>
        /// Uniques the user view count.
        /// </summary>
        /// <param name="facetItem">The facet item.</param>
        /// <returns>
        /// Returns Int32
        /// </returns>
        [ExcludeFromCodeCoverage]
        private static int UniqueUserViewCount(JsonFacetBucket facetItem)
        {
            var userView = 0;
            var subfacet = facetItem.SubFacets;
            if (subfacet != null && subfacet.Count > 0)
            {
                userView = Convert.ToInt32(subfacet.First().Value.Value, CultureInfo.InvariantCulture);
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
            var key = string.Format(CultureInfo.InvariantCulture, "{0}", parentPivotData["CustomerSegment"].Trim());
            if (exportRequestData.IsSingleCompanySelectedWithMultipleDepartment)
            {
                key = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", parentPivotData.ContainsKey("Department") ? parentPivotData["Department"] : "-geen-", TextSymbol.StringSeparatorSpecialPlusMinus, parentPivotData["CustomerSegment"].Trim());
            }

            return key;

        }

        /// <summary>
        /// Checks the duplicate key.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="key">The key.</param>
        /// <returns></returns>
        private static string CheckDuplicateKey(Dictionary<string, List<VisitReportExportData>> resultData, string key)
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