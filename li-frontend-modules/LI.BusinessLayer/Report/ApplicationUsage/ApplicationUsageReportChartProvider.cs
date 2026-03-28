using LI.BusinessLayer.Company;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.ApplicationUsage
{
    /// <summary>
    /// Application usage report Chart class.
    /// </summary>
    public class ApplicationUsageReportChartProvider : BusinessBase, IApplicationUsageReportChartProvider
    {
        #region Member variables

        /// <summary>
        /// The chart result parser
        /// </summary>
        private readonly IChart _chart;

        /// <summary>
        /// The company list provider
        /// </summary>
        private readonly IDrilldown _drilldown;

        /// <summary>
        /// The company list provider.
        /// </summary>
        private readonly ICompanyListProvider _companyListProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationUsageReportChartProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="chart">The chart.</param>
        /// <param name="drilldown">The drilldown.</param>
        /// <param name="companyListProvider">The company list provider.</param>
        public ApplicationUsageReportChartProvider(string subSiteCode, IChart chart, IDrilldown drilldown, ICompanyListProvider companyListProvider)
        {
            _chart = chart;
            _drilldown = drilldown;
            _companyListProvider = companyListProvider;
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
            _chart.SubSiteCode = subSiteCode;
            _drilldown.SubSiteCode = subSiteCode;
            _companyListProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _chart.UiCultureCode = uiCultureCode;
            _drilldown.UiCultureCode = uiCultureCode;
            _companyListProvider.UiCultureCode = uiCultureCode;
        }
        
        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <returns>Returns the chart data.</returns>
        public ApplicationUsageReportData GetChart(ApplicationUsageReportRequest applicationUsageReportRequest)
        {
            if (applicationUsageReportRequest == null) return null;
            if (applicationUsageReportRequest.CompanyIds == null)
            {
                var companyData = _companyListProvider.GetCompaniesByName(string.Empty, false, 0, false);
                applicationUsageReportRequest.CompanyIds = companyData.Select(item => item.CompanyId).ToList();
            }
            applicationUsageReportRequest.SearchTypeIds = ReportUtility.GetSearchIdsBySearchType(applicationUsageReportRequest.SearchTypeName);
            applicationUsageReportRequest.ReportPeriod = ReportUtility.TransformToFieldName(applicationUsageReportRequest.ReportPeriod);
            return _chart.GetChartData(applicationUsageReportRequest);
        }

        /// <summary>
        /// Gets the drilldown data.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <returns>Returns the drill down data.</returns>
        public ApplicationUsageReportData GetDrilldown(ApplicationUsageReportRequest applicationUsageReportRequest)
        {
            if (applicationUsageReportRequest == null) return null;
            if (applicationUsageReportRequest.CompanyIds == null)
            {
                var companyData = _companyListProvider.GetCompaniesByName(string.Empty, false, 0, false);
                applicationUsageReportRequest.CompanyIds = companyData.Select(item => item.CompanyId).ToList();
            }
            applicationUsageReportRequest.SearchTypeIds = ReportUtility.GetSearchIdsBySearchType(applicationUsageReportRequest.SearchTypeName);
            var missingSeries = AddMissingSeries(applicationUsageReportRequest);
            var response = _drilldown.GetDrilldownData(applicationUsageReportRequest);
            var actualSeriesData = response.UniqueUserData.Select(variable => variable.Name.Split('-')).Select(getLevel => getLevel[1]).ToList();
            var missingSeries1 = missingSeries.Except(actualSeriesData.Select(f => f)).ToList();
            var filterQueryData = applicationUsageReportRequest.FilterQueryData as List<string>;
            if (filterQueryData != null)
            {
                foreach (var item in missingSeries1)
                {

                    var chartData = new ChartData
                    {
                        Name = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", filterQueryData[0], "-", item),
                        Count = 0,
                        Drilldown = false,
                        Level = ReportUtility.GetLevel(applicationUsageReportRequest.ReportPeriod)
                    };
                    response.ChartData.Add(chartData);
                    response.UniqueUserData.Add(chartData);
                    response.Years.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", filterQueryData[0], "-", item));
                }
            }
            var applicationUsageReportData = new ApplicationUsageReportData
            {
                TotalSearchType = response.TotalSearchType
            };
            applicationUsageReportData.ChartData.AddRange(response.ChartData.OrderBy(m => m.Name).ToList());
            applicationUsageReportData.UniqueUserData.AddRange(response.UniqueUserData.OrderBy(m => m.Name).ToList());
            applicationUsageReportData.Years.AddRange(response.Years.OrderBy(m => m).ToList());
            return applicationUsageReportData;
        }

        /// <summary>
        /// Adds the missing series.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <returns>
        /// Return the missing series based on report period
        /// </returns>
        private static IEnumerable<string> AddMissingSeries(ApplicationUsageReportRequest applicationUsageReportRequest)
        {
            var expectedSeries = new List<string>();
            if (applicationUsageReportRequest.FilterQueryData != null && applicationUsageReportRequest.FilterQueryData.Any())
            {
                var actualStartDate = applicationUsageReportRequest.StartDate.Date;
                var actualEndDate = applicationUsageReportRequest.EndDate.Date;
                var periodData = GetPeriodData(actualStartDate, actualEndDate);
                switch (applicationUsageReportRequest.ReportPeriod)
                {
                    case Core.Solr.Field.AppUsageIndex.Week:
                        expectedSeries = GetWeeklyMissingData(applicationUsageReportRequest);
                        break;
                    case Core.Solr.Field.AppUsageIndex.Month:
                        expectedSeries = GetMonthlyMissingData(applicationUsageReportRequest, periodData);
                        break;
                    case Core.Solr.Field.AppUsageIndex.Quarter:
                        expectedSeries = GetQuarterlyMissingData(applicationUsageReportRequest, periodData);
                        break;
                }
            }
            return expectedSeries;
        }

        /// <summary>
        /// Gets the weekly missing data.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <returns>
        /// Return the missing series based of weekly period
        /// </returns>
        private static List<string> GetWeeklyMissingData(ApplicationUsageReportRequest applicationUsageReportRequest)
        {
            var expectedSeries = new List<string>();
            var filterQueryData = applicationUsageReportRequest.FilterQueryData as List<string>;
            if (filterQueryData != null && filterQueryData.Any())
            {
                var day = DateTime.DaysInMonth(Convert.ToInt32(filterQueryData[0], CultureInfo.InvariantCulture), Convert.ToInt32(filterQueryData[1], CultureInfo.InvariantCulture));
                var startDate = new DateTime(Convert.ToInt32(filterQueryData[0], CultureInfo.InvariantCulture), Convert.ToInt32(filterQueryData[1], CultureInfo.InvariantCulture), 1);
                var endDate = new DateTime(Convert.ToInt32(filterQueryData[0], CultureInfo.InvariantCulture), Convert.ToInt32(filterQueryData[1], CultureInfo.InvariantCulture), day);
                var startWeek = Core.Globalization.Calendar.GetWeek(startDate, DayOfWeek.Monday);
                var endWeek = Core.Globalization.Calendar.GetWeek(endDate, DayOfWeek.Monday);
                expectedSeries = GetExpectedSeries(startWeek, endWeek);
            }
            return expectedSeries;
        }


        /// <summary>
        /// Gets the monthly missing data.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <param name="periodData">The period data.</param>
        /// <returns>
        /// Return the missing series based of weekly period
        /// </returns>
        private static List<string> GetMonthlyMissingData(ApplicationUsageReportRequest applicationUsageReportRequest, Dictionary<string, int> periodData)
        {
            var expectedSeries = new List<string>();
            var filterQueryData = applicationUsageReportRequest.FilterQueryData as List<string>;
            if (filterQueryData != null && filterQueryData.Any())
            {
                var startAndEndMonths = ReportUtility.GetStartAndEndMonth(Convert.ToInt32(filterQueryData[1], CultureInfo.InvariantCulture));
                var checkStartMonth = periodData.Where(item => item.Key == "STARTMONTH" && item.Value >= startAndEndMonths.ElementAt(0)).Select(item => item.Value).FirstOrDefault();
                var checkEndMonth = periodData.Where(item => item.Key == "ENDMONTH" && item.Value <= startAndEndMonths.ElementAt(1)).Select(item => item.Value).FirstOrDefault();
                var startMonth = checkStartMonth == 0 ? startAndEndMonths.ElementAt(0) : checkStartMonth;
                var endMonth = checkEndMonth == 0 ? startAndEndMonths.ElementAt(0) : checkEndMonth;
                expectedSeries = GetExpectedSeries(startMonth, endMonth);
            }
            return expectedSeries;
        }

        /// <summary>
        /// Gets the quarterly missing data.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <param name="periodData">The period data.</param>
        /// <returns>
        /// Return the missing series based of weekly period
        /// </returns>
        private static List<string> GetQuarterlyMissingData(ApplicationUsageReportRequest applicationUsageReportRequest, Dictionary<string, int> periodData)
        {
            var expectedSeries = new List<string>();
            var startDate = new DateTime();
            var endDate = new DateTime();
            var actualStartDate = applicationUsageReportRequest.StartDate.Date;
            var actualEndDate = applicationUsageReportRequest.EndDate.Date;
            var filterQueryData = applicationUsageReportRequest.FilterQueryData as List<string>;
            if (filterQueryData != null && filterQueryData.Any())
            {
                var checkStartYear = periodData.Where(item => item.Key == "STARTYEAR" && item.Value == Convert.ToInt32(filterQueryData[0], CultureInfo.InvariantCulture)).Select(item => item.Value).FirstOrDefault();
                var checkEndYear = periodData.Where(item => item.Key == "ENDYEAR" && item.Value == Convert.ToInt32(filterQueryData[0], CultureInfo.InvariantCulture)).Select(item => item.Value).FirstOrDefault();
                if (checkStartYear != 0)
                {
                    var reviseDate = new DateTime(checkStartYear, 12, 31);
                    startDate = actualStartDate;
                    endDate = reviseDate;
                }
                if (checkEndYear != 0)
                {
                    var reviseDate = new DateTime(checkEndYear, 1, 1);
                    startDate = reviseDate;
                    endDate = actualEndDate;
                }
                var startLevel = Core.Globalization.Calendar.GetQuarter(startDate.Month);
                var endLevel = Core.Globalization.Calendar.GetQuarter(endDate.Month);
                expectedSeries = GetExpectedSeries(startLevel, endLevel);
            }
            return expectedSeries;
        }

        /// <summary>
        /// Gets the expected series.
        /// </summary>
        /// <param name="startPoint">The start point.</param>
        /// <param name="endPoint">The end point.</param>
        /// <returns>
        /// Returns the expected series.
        /// </returns>
        private static List<string> GetExpectedSeries(int startPoint, int endPoint)
        {
            var expectedSeries = new List<string>();
            for (var i = startPoint; i <= endPoint; i++)
            {
                if (i < 10)
                {
                    expectedSeries.Add("0" + Convert.ToString(i, CultureInfo.InvariantCulture));
                }
                else
                {
                    expectedSeries.Add(Convert.ToString(i, CultureInfo.InvariantCulture));
                }
            }
            return expectedSeries;
        }

        /// <summary>
        /// Gets the period data.
        /// </summary>
        /// <param name="actualStartDate">The actual start date.</param>
        /// <param name="actualEndDate">The actual end date.</param>
        /// <returns>Returns the data of year based on start and end date</returns>
        private static Dictionary<string, int> GetPeriodData(DateTime actualStartDate, DateTime actualEndDate)
        {
            return new Dictionary<string, int>
                    {
                        { "STARTYEAR", actualStartDate.Year },
                        { "ENDYEAR", actualEndDate.Year },
                        { "STARTQUATER", Core.Globalization.Calendar.GetQuarter(actualStartDate.Month) },
                        { "ENDQUATER", Core.Globalization.Calendar.GetQuarter(actualEndDate.Month) },
                        { "STARTMONTH", actualStartDate.Month }, { "ENDMONTH", actualEndDate.Month },
                        { "STARTWEEK", Core.Globalization.Calendar.GetWeek(actualStartDate, DayOfWeek.Monday) },
                        { "ENDWEEK", Core.Globalization.Calendar.GetWeek(actualEndDate, DayOfWeek.Monday) }
                    };
        }

        #endregion
    }
}
