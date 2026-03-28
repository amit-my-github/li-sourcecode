using LI.BusinessLayer.Company;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.UserVisit
{
    /// <summary>
    ///  User Visit ReportChartProvider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IUserVisitReportChartProvider" />
    public class UserVisitReportChartProvider : BusinessBase, IUserVisitReportChartProvider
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
        /// Initializes a new instance of the <see cref="UserVisitReportChartProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="chart">The chart.</param>
        /// <param name="drilldown">The drill down.</param>
        /// <param name="companyListProvider">The company list provider.</param>
        public UserVisitReportChartProvider(string subSiteCode, IChart chart, IDrilldown drilldown, ICompanyListProvider companyListProvider)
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
        /// <param name="userVisitReportRequest">The user visit report request.</param>
        /// <returns>Returns the chart data.</returns>
        public VisitUsageReportData GetChart(UserVisitReportRequest userVisitReportRequest)
        {
            if (userVisitReportRequest == null) return null;
            if (userVisitReportRequest.CompanyIds == null)
            {
                var companyData = _companyListProvider.GetCompaniesByName(string.Empty, false, 0, false);
                userVisitReportRequest.CompanyIds = companyData.Select(item => item.CompanyId).ToList();
            }
            userVisitReportRequest.ReportPeriod = ReportUtility.TransformToFieldName(userVisitReportRequest.ReportPeriod);
            return _chart.GetChartData(userVisitReportRequest);
        }

        /// <summary>
        /// Gets the user visit chart.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the user visit chart data.</returns>
        public VisitUsageReportData GetUserVisitChart(Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest request)
        {
            if (request == null) { return null; }
            if (request.AccountManagers.HasItem())
            {
                SetCompanyIdsByAccountManagers(request);
            }
            else if (!request.CompanyIds.HasItem())
            {
                var companyIds = _companyListProvider.GetCompaniesByName(string.Empty, false, 0, false);
                if (companyIds.HasItem())
                {
                    request.CompanyIds.AddRange(companyIds.Select(item => item.CompanyId).ToList());
                }
            }
            request.ReportPeriod = ReportUtility.TransformToFieldName(request.ReportPeriod);
            return _chart.GetUserVisitChart(request);
        }

        /// <summary>
        /// Gets the drill down data.
        /// </summary>
        /// <param name="userVisitReportRequest">The user visit report request.</param>
        /// <returns>Returns the drill down data.</returns>
        public VisitUsageReportData GetDrilldown(UserVisitReportRequest userVisitReportRequest)
        {
            if (userVisitReportRequest == null) return null;
            if (userVisitReportRequest.CompanyIds == null)
            {
                var companyData = _companyListProvider.GetCompaniesByName(string.Empty, false, 0, false);
                userVisitReportRequest.CompanyIds = companyData.Select(item => item.CompanyId).ToList();
            }
            var missingSeries = AddMissingSeries(userVisitReportRequest);
            var response = _drilldown.GetDrilldownData(userVisitReportRequest);
            var actualSeriesData = response.UniqueUserData.Select(variable => variable.Name.Split('-')).Select(getLevel => getLevel[1]).ToList();
            var missingSeries1 = missingSeries.Except(actualSeriesData.Select(f => f)).ToList();
            var filterQueryData = userVisitReportRequest.FilterQueryData as List<string>;
            if (filterQueryData != null)
            {
                foreach (var item in missingSeries1)
                {
                    var chartData = new ChartData
                    {
                        Name = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", filterQueryData[0], "-", item),
                        Count = 0,
                        Drilldown = false,
                        Level = ReportUtility.GetLevel(userVisitReportRequest.ReportPeriod)
                    };
                    response.ChartData.Add(chartData);
                    response.UniqueUserData.Add(chartData);
                    response.Years.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", filterQueryData[0], "-", item));
                }
            }
            var userVisitUsageReportData = new VisitUsageReportData
            {
                TotalSearchType = response.TotalSearchType
            };
            userVisitUsageReportData.ChartData.AddRange(response.ChartData.OrderBy(m => m.Name).ToList());
            userVisitUsageReportData.UniqueUserData.AddRange(response.UniqueUserData.OrderBy(m => m.Name).ToList());
            userVisitUsageReportData.Years.AddRange(response.Years.OrderBy(m => m).ToList());
            return userVisitUsageReportData;
        }

        /// <summary>
        /// Adds the missing series.
        /// </summary>
        /// <param name="userVisitReportRequest">The user visit report request.</param>
        /// <returns>
        /// Return the missing series based on report period
        /// </returns>
        private static IEnumerable<string> AddMissingSeries(UserVisitReportRequest userVisitReportRequest)
        {
            var expectedSeries = new List<string>();
            if (userVisitReportRequest.FilterQueryData != null && userVisitReportRequest.FilterQueryData.Any())
            {
                var actualStartDate = userVisitReportRequest.StartDate.Date;
                var actualEndDate = userVisitReportRequest.EndDate.Date;
                var periodData = GetPeriodData(actualStartDate, actualEndDate);
                switch (userVisitReportRequest.ReportPeriod)
                {
                    case Core.Solr.Field.AppUsageIndex.Week:
                        expectedSeries = GetWeeklyMissingData(userVisitReportRequest);
                        break;
                    case Core.Solr.Field.AppUsageIndex.Month:
                        expectedSeries = GetMonthlyMissingData(userVisitReportRequest, periodData);
                        break;
                    case Core.Solr.Field.AppUsageIndex.Quarter:
                        expectedSeries = GetQuarterlyMissingData(userVisitReportRequest, periodData);
                        break;
                }
            }
            return expectedSeries;
        }

        /// <summary>
        /// Gets the weekly missing data.
        /// </summary>
        /// <param name="userVisitReportRequest">The user visit report request.</param>
        /// <returns>
        /// Return the missing series based of weekly period
        /// </returns>
        private static List<string> GetWeeklyMissingData(UserVisitReportRequest userVisitReportRequest)
        {
            var expectedSeries = new List<string>();
            var filterQueryData = userVisitReportRequest.FilterQueryData as List<string>;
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
        /// <param name="userVisitReportRequest">The user visit report request.</param>
        /// <param name="periodData">The period data.</param>
        /// <returns>
        /// Return the missing series based of weekly period
        /// </returns>
        private static List<string> GetMonthlyMissingData(UserVisitReportRequest userVisitReportRequest, Dictionary<string, int> periodData)
        {
            var expectedSeries = new List<string>();
            var filterQueryData = userVisitReportRequest.FilterQueryData as List<string>;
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
        /// <param name="userVisitReportRequest">The user visit report request.</param>
        /// <param name="periodData">The period data.</param>
        /// <returns>
        /// Return the missing series based of weekly period
        /// </returns>
        private static List<string> GetQuarterlyMissingData(UserVisitReportRequest userVisitReportRequest, Dictionary<string, int> periodData)
        {
            var expectedSeries = new List<string>();
            var startDate = new DateTime();
            var endDate = new DateTime();
            var actualStartDate = userVisitReportRequest.StartDate.Date;
            var actualEndDate = userVisitReportRequest.EndDate.Date;
            var filterQueryData = userVisitReportRequest.FilterQueryData as List<string>;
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

        /// <summary>
        /// Sets the company ids by account managers.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the company ids</returns>
        private void SetCompanyIdsByAccountManagers(Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest request)
        {
            var companyIds = _companyListProvider.GetCompanyIdsByAccountManagers(request.AccountManagers);
            if (companyIds.HasItem())
            {
                request.CompanyIds.AddRange(companyIds);
            }
        }

        #endregion
    }
}
