using LI.Core.Solr.Field;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// Fill empty facet class
    /// </summary>
    public class EmptyFacetFiller : BusinessBase, IEmptyFacetFiller
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="EmptyFacetFiller"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public EmptyFacetFiller(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Fills the empty periods.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>
        /// Result after filling empty facets
        /// </returns>
        public List<JsonFacetBucket> FillEmptySubFacets(FillEmptyFacetRequest request)
        {
            var startPoint = 0;
            int endPoint = 0;
            var facetData = new List<JsonFacetBucket>();
            if (request != null)
            {
                if (string.Equals(request.ChildType, AppUsageIndex.Quarter, StringComparison.OrdinalIgnoreCase))
                {
                    startPoint = GetQuarterStartPointEndPoint(request, out endPoint);
                }
                else if (string.Equals(request.ChildType, AppUsageIndex.Month, StringComparison.OrdinalIgnoreCase))
                {
                    startPoint = GetMonthStartPointEndPoint(request, out endPoint);
                }
                else if (string.Equals(request.ChildType, AppUsageIndex.Week, StringComparison.OrdinalIgnoreCase))
                {
                    startPoint = GetWeekStartPointEndPoint(request, out endPoint);
                }
            }
            if (startPoint != 0 && endPoint != 0)
            {
                for (var i = startPoint; i <= endPoint; i++)
                {
                    var pivotitem = new JsonFacetBucket { Value = i.ToString(CultureInfo.InvariantCulture), Count = 0 };
                    facetData.Add(pivotitem);
                }
            }
            return facetData;
        }

        /// <summary>
        /// Refills the facets.
        /// </summary>
        /// <param name="startPoint">The start point.</param>
        /// <param name="endPoint">The end point.</param>
        /// <param name="key">The key.</param>
        /// <param name="facets">The facets.</param>
        /// <param name="periodData">The period data.</param>
        /// <param name="parentData">The parent data.</param>
        /// <param name="pivotFields">The pivot fields.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "3")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "5")]
        public ICollection<JsonFacetBucket> RefillFacets(int startPoint, int endPoint, string key, Dictionary<string, JsonFacet> facets, Dictionary<string, int> periodData, Dictionary<string, int> parentData, string pivotFields)
        {
            var revisedData = new List<JsonFacetBucket>();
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
                            if (arrPivots.Contains(AppUsageIndex.Quarter))
                            {
                                subFacet = GetEmptyFacet(AppUsageIndex.Quarter, current, periodData, parentData);
                            }
                            else if (arrPivots.Contains(AppUsageIndex.Month))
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
            return revisedData;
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
            facet.Buckets = FillEmptySubFacets(request);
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
                foreach (var key in facet.Keys)
                {
                    if (string.Equals(key, AppUsageIndex.Quarter, StringComparison.OrdinalIgnoreCase) || string.Equals(key, AppUsageIndex.Month, StringComparison.OrdinalIgnoreCase) || string.Equals(key, AppUsageIndex.Week, StringComparison.OrdinalIgnoreCase))
                    {
                        var revisedData = new List<JsonFacetBucket>();
                        var newfacet = new JsonFacet();
                        int startPoint;
                        int endPoint;
                        switch (key)
                        {
                            case AppUsageIndex.Quarter:
                                startPoint = ReportUtility.GetQuarterStartPointEndPoint(parentValue, periodData, out endPoint);
                                revisedData.AddRange(RefillFacets(startPoint, endPoint, key, facet, periodData, parentData, null));
                                break;
                            case AppUsageIndex.Month:
                                startPoint = ReportUtility.GetMonthStartPointEndPoint(parentValue, periodData, out endPoint);
                                revisedData.AddRange(RefillFacets(startPoint, endPoint, key, facet, periodData, parentData, null));
                                break;
                            case AppUsageIndex.Week:
                                startPoint = ReportUtility.GetWeekStartPointEndPoint(parentValue, periodData, out endPoint);
                                revisedData.AddRange(RefillFacets(startPoint, endPoint, key, facet, periodData, parentData, null));
                                break;
                        }
                        newfacet.Buckets = revisedData;
                        facetPivotsNew.Add(key, newfacet);
                    }
                    else
                    {
                        facetPivotsNew.Add(key, facet[key]);
                    }
                }
            }
            facet = facetPivotsNew;
        }

        /// <summary>
        /// Gets the week start point end point.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="endPoint">The end point.</param>
        /// <returns>
        /// Start and end point for week
        /// </returns>
        private static int GetWeekStartPointEndPoint(FillEmptyFacetRequest request, out int endPoint)
        {
            int startPoint;
            if (request.ParentValue == request.PeriodData[ReportUtility.StartYear])
            {
                startPoint = request.PeriodData[ReportUtility.StartWeek];
                endPoint = Core.Globalization.Calendar.WeekInYear(request.ParentValue);
            }
            else if (request.ParentValue == request.PeriodData[ReportUtility.EndYear])
            {
                startPoint = 1;
                endPoint = request.PeriodData[ReportUtility.EndWeek];
            }
            else
            {
                startPoint = 1;
                endPoint = Core.Globalization.Calendar.WeekInYear(request.ParentValue);
            }
            return startPoint;
        }

        /// <summary>
        /// Gets the month start point end point.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="endPoint">The end point.</param>
        /// <returns>
        /// Start and end point for month
        /// </returns>
        private static int GetMonthStartPointEndPoint(FillEmptyFacetRequest request, out int endPoint)
        {
            int startPoint;
            if (request.ParentValue == request.PeriodData[ReportUtility.StartYear])
            {
                startPoint = request.PeriodData[ReportUtility.StartMonth];
                endPoint = 12;
            }
            else if (request.ParentValue == request.PeriodData[ReportUtility.EndYear])
            {
                startPoint = 1;
                endPoint = request.PeriodData[ReportUtility.EndMonth];
            }
            else
            {
                startPoint = 1;
                endPoint = 12;
            }
            return startPoint;
        }

        /// <summary>
        /// Gets the quarter start point end point.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="endPoint">The end point.</param>
        /// <returns>
        /// Start and end point for quarter
        /// </returns>
        private static int GetQuarterStartPointEndPoint(FillEmptyFacetRequest request, out int endPoint)
        {
            int startPoint;
            if (request.ParentValue == request.PeriodData[ReportUtility.StartYear])
            {
                startPoint = request.PeriodData[ReportUtility.StartQuarter];
                endPoint = 4;
            }
            else if (request.ParentValue == request.PeriodData[ReportUtility.EndYear])
            {
                startPoint = 1;
                endPoint = request.PeriodData[ReportUtility.EndQuarter];
            }
            else
            {
                startPoint = 1;
                endPoint = 4;
            }
            return startPoint;
        }

        #endregion
    }
}