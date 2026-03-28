using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NewExportRequest = LI.Model.BusinessModel.Reports.SourceUsage.ExportRequest;

namespace LI.BusinessLayer.Report.SourceUsage
{
    /// <summary>
    /// Source usage report export result parse class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISourceUsageReportExportResultParser" />
    public class SourceUsageReportExportResultParser : BusinessBase, ISourceUsageReportExportResultParser
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceUsageReportExportResultParser"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public SourceUsageReportExportResultParser(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified source usage result.
        /// </summary>
        /// <param name="solrResult">The solr result.</param>
        /// <param name="exportRequestData">The export request data.</param>
        /// <returns>
        /// List of data for export source usage
        /// </returns>
        public SourceUsageReportExportData ParseSourceUsage(SolrResult solrResult, NewExportRequest exportRequestData)
        {
            if (solrResult?.JsonFacet == null){ return null;}
            var sourceUsageReportExportData = new SourceUsageReportExportData();
            var sourceUsageExportList = new Dictionary<string, Dictionary<string, List<SourceReportExportData>>>();
            var facetPivot = solrResult.JsonFacet.Facets;
            foreach (var facet in facetPivot)
            {
                var parentPivotData = new Dictionary<string, string>();
                var sourceUsageExportData = new Dictionary<string, List<SourceReportExportData>>();
                if (facetPivot[facet.Key].Buckets.Count > 0)
                {
                    GetFacetsForSourceReportExport(facet, sourceUsageExportData, parentPivotData, exportRequestData);
                }
                sourceUsageExportList.Add(facet.Key, sourceUsageExportData);
            }
            sourceUsageReportExportData.SourceUsageExportData = sourceUsageExportList;
            return sourceUsageReportExportData;
        }

        /// <summary>
        /// Gets the facets for source report export.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <param name="resultData">The result data.</param>
        /// <param name="parentPivotData">The parent pivot data.</param>
        /// <param name="exportRequestData">The export request data.</param>
        private static void GetFacetsForSourceReportExport(KeyValuePair<string, JsonFacet> facet, Dictionary<string, List<SourceReportExportData>> resultData, Dictionary<string, string> parentPivotData, NewExportRequest exportRequestData)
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
                        else
                        {
                            key = AppUsageIndex.Year;
                            if (exportRequestData.IsCompanySelected)
                            {
                                key = facet.Key.Contains(AppUsageIndex.Department) ? AppUsageIndex.Department : DepartmentType.NoDepartment;
                            }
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
                    else if (string.Equals(key, AppUsageIndex.DocumentSource, StringComparison.OrdinalIgnoreCase))
                    {
                        FillSourceReportData(resultData, parentPivotData, facetItem, exportRequestData);
                    }
                }
            }
        }

        /// <summary>
        /// Fills the source report data.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="parentPivotData">The parent pivot data.</param>
        /// <param name="facetItem">The facet item.</param>
        /// <param name="exportRequestData">The export request data.</param>
        private static void FillSourceReportData(Dictionary<string, List<SourceReportExportData>> resultData, IReadOnlyDictionary<string, string> parentPivotData, JsonFacetBucket facetItem, NewExportRequest exportRequestData)
        {
            var uniqueUserViewCount = exportRequestData.IsApplyUniqueUser ? UniqueUserViewCount(facetItem) : 0;
            var totalViewCount = facetItem.Count;
            var key = GetFacetKey(parentPivotData, exportRequestData);
            var matchKey = CheckDuplicateKey(resultData, key);
            if (!string.IsNullOrWhiteSpace(matchKey))
            {
                var matchingResultData = resultData[matchKey].Find(item => item.Year == parentPivotData[parentPivotData.ElementAt(0).Key] && item.Period == parentPivotData[parentPivotData.ElementAt(1).Key]);
                if (exportRequestData.IsPublicationTitleAvailable || exportRequestData.IsCompanySelected)
                {
                    var selectedPublisherAndPublicationTitle = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", parentPivotData[AppUsageIndex.Publisher].Trim(), TextSymbol.StringSeparatorSpecialPlusMinus, parentPivotData[AppUsageIndex.DocumentSource].Trim());
                    matchingResultData = resultData[matchKey].Find(item => item.Year == parentPivotData[parentPivotData.ElementAt(1).Key] && item.Period == parentPivotData[parentPivotData.ElementAt(2).Key] && string.Equals(item.PublisherAndPublicationTitle, selectedPublisherAndPublicationTitle, StringComparison.OrdinalIgnoreCase));
                }
                if (matchingResultData != null)
                {
                    matchingResultData.TotalViewCount += totalViewCount;
                    matchingResultData.UniqueUserViewCount += uniqueUserViewCount;
                }
                else
                {
                    resultData[matchKey].Add(new SourceReportExportData
                    {
                        Year = exportRequestData.IsPublicationTitleAvailable || (exportRequestData.IsCompanySelected && parentPivotData.ContainsKey(AppUsageIndex.Department)) ? parentPivotData[parentPivotData.ElementAt(1).Key] : parentPivotData[parentPivotData.ElementAt(0).Key],
                        Period = exportRequestData.IsPublicationTitleAvailable || (exportRequestData.IsCompanySelected && parentPivotData.ContainsKey(AppUsageIndex.Department)) ? parentPivotData[parentPivotData.ElementAt(2).Key] : parentPivotData[parentPivotData.ElementAt(1).Key],
                        TotalViewCount = totalViewCount,
                        UniqueUserViewCount = uniqueUserViewCount,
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
                        Year = exportRequestData.IsPublicationTitleAvailable || (exportRequestData.IsCompanySelected && parentPivotData.ContainsKey(AppUsageIndex.Department)) ? parentPivotData[parentPivotData.ElementAt(1).Key] : parentPivotData[parentPivotData.ElementAt(0).Key],
                        Period = exportRequestData.IsPublicationTitleAvailable || (exportRequestData.IsCompanySelected && parentPivotData.ContainsKey(AppUsageIndex.Department)) ? parentPivotData[parentPivotData.ElementAt(2).Key] : parentPivotData[parentPivotData.ElementAt(1).Key],
                        TotalViewCount = totalViewCount,
                        UniqueUserViewCount = uniqueUserViewCount,
                        PublisherAndPublicationTitle = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", parentPivotData[AppUsageIndex.Publisher].Trim(), TextSymbol.StringSeparatorSpecialPlusMinus, parentPivotData[AppUsageIndex.DocumentSource].Trim())
                    }
                };
                resultData.Add(key, list);
            }
            if (exportRequestData.IsPublicationTitleAvailable)
            {
                FillResultData(resultData, parentPivotData, totalViewCount, uniqueUserViewCount);
            }
        }

        /// <summary>
        /// Checks the duplicate key.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string CheckDuplicateKey(Dictionary<string, List<SourceReportExportData>> resultData, string key)
        {
            if (resultData == null || resultData.Count <= 0 || key == null)
            {
                return string.Empty;
            }
            var match = (from item in resultData where string.Equals(item.Key, key, StringComparison.OrdinalIgnoreCase) select item).FirstOrDefault();
            return match.Key ?? string.Empty;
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
            var subFacet = facetItem.SubFacets;
            return subFacet.HasItem() ? Convert.ToInt32(subFacet.First().Value.Value, CultureInfo.InvariantCulture) : 0;

        }

        /// <summary>
        /// Gets the facet key.
        /// </summary>
        /// <param name="parentPivotData">The parent pivot data.</param>
        /// <param name="exportRequestData">The export request data.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string GetFacetKey(IReadOnlyDictionary<string, string> parentPivotData, NewExportRequest exportRequestData)
        {
            var key = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", parentPivotData[AppUsageIndex.Publisher].Trim(), TextSymbol.StringSeparatorSpecialPlusMinus, parentPivotData[AppUsageIndex.DocumentSource].Trim());
            if (exportRequestData.IsPublicationTitleAvailable)
            {
                key = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}{4}", parentPivotData[AppUsageIndex.CompanyId], TextSymbol.StringSeparatorSpecialPlusMinus, parentPivotData[AppUsageIndex.Publisher].Trim(), TextSymbol.StringSeparatorSpecialPlusMinus, parentPivotData[AppUsageIndex.DocumentSource].Trim());
            }
            else if (exportRequestData.IsCompanySelected)
            {
                key = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}{4}", parentPivotData.ContainsKey(AppUsageIndex.Department) ? parentPivotData[AppUsageIndex.Department] : "-geen-", TextSymbol.StringSeparatorSpecialPlusMinus, parentPivotData[AppUsageIndex.Publisher].Trim(), TextSymbol.StringSeparatorSpecialPlusMinus, parentPivotData[AppUsageIndex.DocumentSource].Trim());
            }
            return key;
        }

        /// <summary>
        /// Fills the result data.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="parentPivotData">The parent pivot data.</param>
        /// <param name="totalViewCount">The total view count.</param>
        /// <param name="uniqueUserViewCount">The unique user view count.</param>
        private static void FillResultData(Dictionary<string, List<SourceReportExportData>> resultData, IReadOnlyDictionary<string, string> parentPivotData, int totalViewCount, int uniqueUserViewCount)
        {
            var matchKey = CheckDuplicateKey(resultData, CompanyFilterType.AllCompanies);
            if (!string.IsNullOrWhiteSpace(matchKey))
            {
                var data = resultData[matchKey].Find(item => item.Year == parentPivotData[parentPivotData.ElementAt(1).Key] && item.Period == parentPivotData[parentPivotData.ElementAt(2).Key]);
                if (data != null)
                {
                    data.TotalViewCount += totalViewCount;
                    data.UniqueUserViewCount += uniqueUserViewCount;
                }
                else
                {
                    resultData[matchKey].Add(new SourceReportExportData
                    {
                        Year = parentPivotData[parentPivotData.ElementAt(1).Key],
                        Period = parentPivotData[parentPivotData.ElementAt(2).Key],
                        TotalViewCount = totalViewCount,
                        UniqueUserViewCount = uniqueUserViewCount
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
                        TotalViewCount = totalViewCount,
                        UniqueUserViewCount = uniqueUserViewCount,
                    }
                };
                resultData.Add(CompanyFilterType.AllCompanies, list);
            }
        }

        #endregion
    }
}
