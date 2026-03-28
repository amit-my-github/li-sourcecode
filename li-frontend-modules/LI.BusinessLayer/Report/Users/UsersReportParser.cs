using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Reports.Users;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.Users
{
    /// <summary>
    /// Users report parser class
    /// </summary>
    public class UsersReportParser : BusinessBase, IUsersReportParser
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

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersReportParser"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="emptyFacetFiller">The empty facet filler.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        public UsersReportParser(string subSiteCode, IEmptyFacetFiller emptyFacetFiller, ISubSiteInformation subSiteInformation)
        {
            _subSiteInformation = subSiteInformation;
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
        /// Returns Users report response
        /// </returns>
        public UsersReportResponse Parse(SolrResult result, UsersReportRequest request)
        {
            var response = new UsersReportResponse();
            if (request != null && result != null && result.JsonFacet != null && result.JsonFacet.Count > 0)
            {
                if (!string.IsNullOrWhiteSpace(request.ReportOption) && string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                {
                    var jsonFacetForPreviousYear = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, JsonFacet>>(Newtonsoft.Json.JsonConvert.SerializeObject(result.JsonFacet.Facets));
                    FillEmptyPeriods(ref jsonFacetForPreviousYear, request.StartDate.AddYears(-1).Date, request.EndDate.AddYears(-1).Date, request.ReportPeriod);
                    GenerateChartData(jsonFacetForPreviousYear, request.ReportPeriod, response, true);
                }
                var jsonFacetResult = result.JsonFacet.Facets;
                FillEmptyPeriods(ref jsonFacetResult, request.StartDate, request.EndDate, request.ReportPeriod);
                GenerateChartData(jsonFacetResult, request.ReportPeriod, response, false);
            }
            return response;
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
            }
            facets = facetNew;
        }

        /// <summary>
        /// Generates chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="response">The response.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private void GenerateChartData(Dictionary<string, JsonFacet> facetPivots, string reportPeriod, UsersReportResponse response, bool isPreviousYearOption)
        {
            var data = GetBaseChartData(facetPivots, reportPeriod);
            SetUsersChartData(data, response, isPreviousYearOption);
        }

        /// <summary>
        /// Gets the unique user data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Returns the unique users report chart data.
        /// </returns>
        private static List<Dictionary<string, ICollection<UsersReportChartData>>> GetBaseChartData(Dictionary<string, JsonFacet> facetPivots, string reportPeriod)
        {
            var chartData = new List<Dictionary<string, ICollection<UsersReportChartData>>>();
            if ((facetPivots != null) && facetPivots.Count > 0)
            {
                chartData = string.Equals(reportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase) ? GetYearWiseChartData(facetPivots) : GetPeriodWiseChartData(facetPivots);
            }
            return chartData;
        }

        /// <summary>
        /// Gets the year wise chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <returns>
        /// Year wise unique users count data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        private static List<Dictionary<string, ICollection<UsersReportChartData>>> GetYearWiseChartData(Dictionary<string, JsonFacet> facetPivots)
        {
            var getUniqueUsersReportData = new Dictionary<string, ICollection<UsersReportChartData>>();
            if (facetPivots.HasItem())
            {
                foreach (var facetYearItem in facetPivots.Keys.Where(facetKey => facetPivots[facetKey].Buckets.Count > 0).SelectMany(facetKey => facetPivots[facetKey].Buckets))
                {
                    if (facetYearItem != null)
                    {
                        var usersReportChartData = new List<UsersReportChartData>();
                        if (facetYearItem.SubFacets.HasItem())
                        {
                            var categoryItem = facetYearItem;
                            foreach (var period in facetYearItem.SubFacets.Keys.SelectMany(x => categoryItem.SubFacets[x].Buckets))
                            {
                                if (!period.SubFacets.HasItem())
                                {
                                    usersReportChartData.Add(new UsersReportChartData { Name = period.Value, Count = 0, Year = facetYearItem.Value, Period = facetYearItem.Value != null ? facetYearItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero) : "0" });
                                }
                                else
                                {
                                    foreach (var uniqueUser in period.SubFacets)
                                    {
                                        usersReportChartData.Add(new UsersReportChartData { Name = period.Value, Count = Convert.ToInt32(uniqueUser.Value.Value, CultureInfo.InvariantCulture), Year = facetYearItem.Value, Period = facetYearItem.Value != null ? facetYearItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero) : "0" });
                                    }
                                }
                            }
                            getUniqueUsersReportData.Add(facetYearItem.Value, usersReportChartData);
                        }
                        else
                        {
                            usersReportChartData.Add(new UsersReportChartData { Count = 0, Year = facetYearItem.Value, Period = facetYearItem.Value != null ? facetYearItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero) : "0" });
                            getUniqueUsersReportData.Add(facetYearItem.Value, usersReportChartData);
                        }
                    }
                }
            }
            return new List<Dictionary<string, ICollection<UsersReportChartData>>> { getUniqueUsersReportData };
        }

        /// <summary>
        /// Gets the period wise chart data.
        /// </summary>
        /// <param name="facetPivots">The facet pivots.</param>
        /// <returns>
        /// Returns the period wise chart data.
        /// </returns>
        private static List<Dictionary<string, ICollection<UsersReportChartData>>> GetPeriodWiseChartData(Dictionary<string, JsonFacet> facetPivots)
        {
            var getUniqueUsersReportData = new Dictionary<string, ICollection<UsersReportChartData>>();
            foreach (var facetYearItem in facetPivots[AppUsageIndex.Year].Buckets)
            {
                if (facetYearItem != null)
                {
                    var item = facetYearItem;
                    foreach (var facetItem in facetYearItem.SubFacets.Keys.SelectMany(x => item.SubFacets[x].Buckets))
                    {
                        var key = facetYearItem.Value + Hyphen + facetItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero);
                        var usersReportChartData = new List<UsersReportChartData>();
                        if (facetItem.SubFacets.HasItem())
                        {
                            var categoryItem = facetItem;
                            foreach (var period in facetItem.SubFacets.Keys.SelectMany(x => categoryItem.SubFacets[x].Buckets))
                            {
                                if (!period.SubFacets.HasItem())
                                {
                                    usersReportChartData.Add(new UsersReportChartData { Count = 0, Year = item.Value, Period = facetItem.Value != null ? facetItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero) : "0" });
                                }
                                else
                                {
                                    foreach (var uniqueUser in period.SubFacets)
                                    {
                                        usersReportChartData.Add(new UsersReportChartData { Name = period.Value, Count = Convert.ToInt32(uniqueUser.Value.Value, CultureInfo.InvariantCulture), Year = item.Value, Period = facetItem.Value != null ? facetItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero) : "0" });
                                    }
                                }
                            }
                            getUniqueUsersReportData.Add(key, usersReportChartData);
                        }
                        else
                        {
                            usersReportChartData.Add(new UsersReportChartData { Count = 0, Year = item.Value, Period = facetItem.Value != null ? facetItem.Value.ToString(CultureInfo.InvariantCulture).PadLeft(2, Zero) : "0" });
                            getUniqueUsersReportData.Add(key, usersReportChartData);
                        }
                    }
                }
            }
            return new List<Dictionary<string, ICollection<UsersReportChartData>>> { getUniqueUsersReportData };
        }

        /// <summary>
        /// Sets the users chart data.
        /// </summary>
        /// <param name="chartData">The chart data.</param>
        /// <param name="response">The response.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private void SetUsersChartData(IReadOnlyList<Dictionary<string, ICollection<UsersReportChartData>>> chartData, UsersReportResponse response, bool isPreviousYearOption)
        {
            var subSiteInformation = _subSiteInformation.GetAllSubSites();
            var chartDatas = chartData[0].SelectMany(item => item.Value).ToList();
            chartDatas.ForEach(x => x.Name = x.Name != null ? subSiteInformation.Where(y => y.Id.ToString(CultureInfo.InvariantCulture) == x.Name).Select(y => y.Code).FirstOrDefault() : null);
            if (isPreviousYearOption)
            {
                response.PreviousYearChartData.AddRange(chartDatas);
            }
            else
            {
                response.ChartData.AddRange(chartDatas);
                response.Years.AddRange(chartData[0].Select(item => item.Key).ToList());
            }
        }

        #endregion
    }
}
