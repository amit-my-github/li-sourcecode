using LI.BusinessLayer.Company;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Reports;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.SourceUsage
{
    /// <summary>
    /// Source usage report chart provider class.
    /// </summary>
    public class SourceUsageReportChartProvider : BusinessBase, ISourceUsageReportChartProvider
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

        /// <summary>
        /// The publisher repository
        /// </summary>
        private readonly IPublisherRepository _publisherRepository;

        /// <summary>
        /// The startyear
        /// </summary>
        private const string Startyear = "STARTYEAR";

        /// <summary>
        /// The end year
        /// </summary>
        private const string Endyear = "ENDYEAR";

        /// <summary>
        /// The endyear
        /// </summary>
        private const string Startquater = "STARTQUATER";

        /// <summary>
        /// The endyear
        /// </summary>
        private const string Endquater = "ENDQUATER";

        /// <summary>
        /// The endyear
        /// </summary>
        private const string Startmonth = "STARTMONTH";

        /// <summary>
        /// The endyear
        /// </summary>
        private const string Startweek = "STARTWEEK";

        /// <summary>
        /// The endyear
        /// </summary>
        private const string Endweek = "ENDWEEK";

        /// <summary>
        /// The endmonth
        /// </summary>
        private const string Endmonth = "ENDMONTH";
        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceUsageReportChartProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="chart">The chart.</param>
        /// <param name="drilldown">The drilldown.</param>
        /// <param name="companyListProvider">The company list provider.</param>
        /// <param name="publisherRepository">The publisher repository.</param>
        public SourceUsageReportChartProvider(string subSiteCode, IChart chart, IDrilldown drilldown, ICompanyListProvider companyListProvider, IPublisherRepository publisherRepository)
        {
            _chart = chart;
            _drilldown = drilldown;
            _companyListProvider = companyListProvider;
            _publisherRepository = publisherRepository;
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
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>
        /// Returns the chart data.
        /// </returns>
        public SourceUsageReportData GetChart(SourceUsageReportRequest sourceUsageReportRequest)
        {
            if (sourceUsageReportRequest == null) return null;
            if (!ValidateReportProcessRequest(sourceUsageReportRequest)) return null;
            sourceUsageReportRequest.ReportPeriod = ReportUtility.TransformToFieldName(sourceUsageReportRequest.ReportPeriod);
            return _chart.GetChartData(sourceUsageReportRequest);
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Source usage report data
        /// </returns>
        public SourceUsageReportData GetChartData(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest request)
        {
            SourceUsageReportData sourceUsageReportData = null;
            if (request != null)
            {
                request.ReportPeriod = ReportUtility.TransformToFieldName(request.ReportPeriod);
                if (request.AccountManagers.Any())
                {
                    SetCompanyIdsByAccountManagers(request);
                }
                else if (!request.CompanyIds.Any())
                {
                    var companyIds = _companyListProvider.GetCompaniesByName(string.Empty, false, 0, false);
                    if (companyIds.HasItem())
                    {
                        request.CompanyIds.AddRange(companyIds.Select(item => item.CompanyId).ToList());
                    }
                }
                sourceUsageReportData = _chart.GetChartData(request);
            }
            return sourceUsageReportData;
        }

        /// <summary>
        /// Gets the drilldown data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>
        /// Returns the drill down data.
        /// </returns>
        public SourceUsageReportData GetDrilldown(SourceUsageReportRequest sourceUsageReportRequest)
        {
            if (sourceUsageReportRequest == null) return null;
            if (!ValidateReportProcessRequest(sourceUsageReportRequest)) return null;
            var missingSeries = AddMissingSeries(sourceUsageReportRequest);
            var sourceUsageReportData = _drilldown.GetDrilldownData(sourceUsageReportRequest);
            var actualSeriesData = sourceUsageReportData.UniqueUsers.Select(variable => variable.Name.Split('-')).Select(getLevel => getLevel[1]).ToList();
            var missingSeries1 = missingSeries.Except(actualSeriesData.Select(f => f)).ToList();
            var filterQueryData = sourceUsageReportRequest.FilterQueryData as List<string>;
            if (filterQueryData != null)
            {
                foreach (var item in missingSeries1)
                {
                    var chartData = new ChartData
                    {
                        Name = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", filterQueryData[0], "-", item),
                        Count = 0,
                        Drilldown = false,
                        Level = ReportUtility.GetLevel(sourceUsageReportRequest.ReportPeriod)
                    };
                    sourceUsageReportData.Charts.Add(chartData);
                    sourceUsageReportData.UniqueUsers.Add(chartData);
                    sourceUsageReportData.Years.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", filterQueryData[0], "-", item));
                }
            }
            sourceUsageReportData.Charts = sourceUsageReportData.Charts.OrderBy(m => m.Name).ToList();
            sourceUsageReportData.UniqueUsers = sourceUsageReportData.UniqueUsers.OrderBy(m => m.Name).ToList();
            sourceUsageReportData.Years = sourceUsageReportData.Years.OrderBy(m => m).ToList();
            return sourceUsageReportData;
        }

        /// <summary>
        /// Gets the total usages per segment report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the usages segment data
        /// </returns>
        public ICollection<SegmentChartData> GetTotalUsagesPerSegmentReport(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest request)
        {
            if (request == null)
            {
                return new List<SegmentChartData>();
            }
            SetCompanyIdsByAccountManagers(request);
            return _chart.GetTotalUsagesPerSegmentChartData(request);
        }

        /// <summary>
        /// Sets the company ids by account managers.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        private void SetCompanyIdsByAccountManagers(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest request)
        {
            var companyIds = _companyListProvider.GetCompanyIdsByAccountManagers(request.AccountManagers);
            if (companyIds.HasItem())
            {
                request.CompanyIds.AddRange(companyIds);
            }
        }

        /// <summary>
        /// Determines whether is publisher company valid or not.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>Returns true if exists else false</returns>
        private bool IsPublisherCompanyValid(SourceUsageReportRequest sourceUsageReportRequest)
        {
            var getCompanyIds = sourceUsageReportRequest.CompanyIds as List<int>;
            var publisherCompanyData = _companyListProvider.GetCompaniesByName(string.Empty, sourceUsageReportRequest.IsPublisher, sourceUsageReportRequest.LoggedInUserCompanyId ?? 0, true);
            return publisherCompanyData != null && publisherCompanyData.Any(item => getCompanyIds != null && item.CompanyId == getCompanyIds[0]);
        }

        /// <summary>
        /// Adds the missing series.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>
        /// Return the missing series based on report period
        /// </returns>
        private static IEnumerable<string> AddMissingSeries(SourceUsageReportRequest sourceUsageReportRequest)
        {
            var expectedSeries = new List<string>();
            if (sourceUsageReportRequest.FilterQueryData != null && sourceUsageReportRequest.FilterQueryData.Any())
            {
                var actualStartDate = sourceUsageReportRequest.StartDate.Date;
                var actualEndDate = sourceUsageReportRequest.EndDate.Date;
                var periodData = GetPeriodData(actualStartDate, actualEndDate);
                switch (sourceUsageReportRequest.ReportPeriod)
                {
                    case Core.Solr.Field.AppUsageIndex.Week:
                        expectedSeries = GetWeeklyMissingData(sourceUsageReportRequest);
                        break;
                    case Core.Solr.Field.AppUsageIndex.Month:
                        expectedSeries = GetMonthlyMissingData(sourceUsageReportRequest, periodData);
                        break;
                    case Core.Solr.Field.AppUsageIndex.Quarter:
                        expectedSeries = GetQuaterlyMissingData(sourceUsageReportRequest, periodData);
                        break;
                }
            }
            return expectedSeries;
        }

        /// <summary>
        /// Gets the weekly missing data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The application usage report request.</param>
        /// <returns>
        /// Return the missing series based of weekly period
        /// </returns>
        private static List<string> GetWeeklyMissingData(SourceUsageReportRequest sourceUsageReportRequest)
        {
            var expectedSeries = new List<string>();
            var filterQueryData = sourceUsageReportRequest.FilterQueryData as List<string>;
            if (filterQueryData != null && filterQueryData.Any())
            {
                var day = DateTime.DaysInMonth(Convert.ToInt32(filterQueryData[0], CultureInfo.InvariantCulture), Convert.ToInt32(filterQueryData[1], CultureInfo.InvariantCulture));
                var startDate = new DateTime(Convert.ToInt32(filterQueryData[0], CultureInfo.InvariantCulture), Convert.ToInt32(filterQueryData[1], CultureInfo.InvariantCulture), 1);
                var endDate = new DateTime(Convert.ToInt32(filterQueryData[0], CultureInfo.InvariantCulture), Convert.ToInt32(filterQueryData[1], CultureInfo.InvariantCulture), day);
                var startWeek = Core.Globalization.Calendar.GetWeek(startDate, DayOfWeek.Monday);
                var endWeek = Core.Globalization.Calendar.GetWeek(endDate, DayOfWeek.Monday);
                for (var i = startWeek; i <= endWeek; i++)
                {
                    expectedSeries.Add(i < 10 ? "0" + Convert.ToString(i, CultureInfo.InvariantCulture) : Convert.ToString(i, CultureInfo.InvariantCulture));
                }

            }
            return expectedSeries;
        }

        /// <summary>
        /// Gets the monthly missing data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The application usage report request.</param>
        /// <param name="periodData">The period data.</param>
        /// <returns>
        /// Return the missing series based of weekly period
        /// </returns>
        private static List<string> GetMonthlyMissingData(SourceUsageReportRequest sourceUsageReportRequest, Dictionary<string, int> periodData)
        {
            var expectedSeries = new List<string>();
            var filterQueryData = sourceUsageReportRequest.FilterQueryData as List<string>;
            if (filterQueryData != null && filterQueryData.Any())
            {
                var startAndEndMonths = ReportUtility.GetStartAndEndMonth(Convert.ToInt32(filterQueryData[1], CultureInfo.InvariantCulture));
                var startMonth = startAndEndMonths.ElementAt(0);
                var endMonth = startAndEndMonths.ElementAt(1);
                var checkStartMonth = periodData.Where(item => string.Equals(item.Key, Startmonth, StringComparison.OrdinalIgnoreCase) && item.Value >= startMonth).Select(item => item.Value).FirstOrDefault();
                var checkEndMonth = periodData.Where(item => string.Equals(item.Key, Endmonth, StringComparison.OrdinalIgnoreCase) && item.Value <= endMonth).Select(item => item.Value).FirstOrDefault();
                startMonth = checkStartMonth == 0 ? startMonth : checkStartMonth;
                endMonth = checkEndMonth == 0 ? endMonth : checkEndMonth;
                for (var i = startMonth; i <= endMonth; i++)
                {
                    expectedSeries.Add(i < 10 ? "0" + Convert.ToString(i, CultureInfo.InvariantCulture) : Convert.ToString(i, CultureInfo.InvariantCulture));
                }

            }
            return expectedSeries;
        }

        /// <summary>
        /// Gets the quaterly missing data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The application usage report request.</param>
        /// <param name="periodData">The period data.</param>
        /// <returns>
        /// Return the missing series based of weekly period
        /// </returns>
        private static List<string> GetQuaterlyMissingData(SourceUsageReportRequest sourceUsageReportRequest, Dictionary<string, int> periodData)
        {
            var expectedSeries = new List<string>();
            var startDate = new DateTime();
            var endDate = new DateTime();
            var actualStartDate = sourceUsageReportRequest.StartDate.Date;
            var actualEndDate = sourceUsageReportRequest.EndDate.Date;
            var filterQueryData = sourceUsageReportRequest.FilterQueryData as List<string>;
            if (filterQueryData != null && filterQueryData.Any())
            {
                var checkStartYear = periodData.Where(item => string.Equals(item.Key, Startyear, StringComparison.OrdinalIgnoreCase) && item.Value == Convert.ToInt32(filterQueryData[0], CultureInfo.InvariantCulture)).Select(item => item.Value).FirstOrDefault();
                var checkEndYear = periodData.Where(item => string.Equals(item.Key, Endyear, StringComparison.OrdinalIgnoreCase) && item.Value == Convert.ToInt32(filterQueryData[0], CultureInfo.InvariantCulture)).Select(item => item.Value).FirstOrDefault();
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
                for (var i = startLevel; i <= endLevel; i++)
                {
                    expectedSeries.Add(i < 10 ? "0" + Convert.ToString(i, CultureInfo.InvariantCulture) : Convert.ToString(i, CultureInfo.InvariantCulture));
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
                        { Startyear, actualStartDate.Year },
                        { Endyear, actualEndDate.Year },
                        { Startquater, Core.Globalization.Calendar.GetQuarter(actualStartDate.Month) },
                        { Endquater, Core.Globalization.Calendar.GetQuarter(actualEndDate.Month) },
                        { Startmonth, actualStartDate.Month },
                        { Endmonth, actualEndDate.Month },
                        { Startweek, Core.Globalization.Calendar.GetWeek(actualStartDate, DayOfWeek.Monday) },
                        { Endweek, Core.Globalization.Calendar.GetWeek(actualEndDate, DayOfWeek.Monday) }
                    };
        }

        /// <summary>
        /// Gets the name of the publisher.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Name of publisher</returns>
        private string GetPublisherName(int? companyId)
        {
            var publisherData = _publisherRepository.GetPublisherByCompanyId(companyId ?? 0);
            return publisherData != null ? publisherData.Name : null;
        }

        /// <summary>
        /// Validates the report process request.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>
        /// Returns true if publisher company is not valid else return true.
        /// </returns>
        private bool ValidateReportProcessRequest(SourceUsageReportRequest sourceUsageReportRequest)
        {
            if (!sourceUsageReportRequest.CompanyIds.HasItem())
            {
                var companyData = _companyListProvider.GetCompaniesByName(string.Empty, sourceUsageReportRequest.IsPublisher, sourceUsageReportRequest.LoggedInUserCompanyId ?? 0, false);
                if (companyData.HasItem())
                {
                    sourceUsageReportRequest.CompanyIds = companyData.Select(item => item.CompanyId).ToList();
                }
            }
            else if (sourceUsageReportRequest.IsPublisher && !IsPublisherCompanyValid(sourceUsageReportRequest))
            {
                return false;
            }
            if (sourceUsageReportRequest.IsPublisher)
            {
                var publisherName = GetPublisherName(sourceUsageReportRequest.LoggedInUserCompanyId);
                if (!string.IsNullOrWhiteSpace(publisherName))
                {
                    sourceUsageReportRequest.Publisher = publisherName;
                    if (sourceUsageReportRequest.CompanyIds != null && sourceUsageReportRequest.CompanyIds.Count > 0)
                    {
                        if (string.Equals(publisherName, PublisherName.Sdu, StringComparison.OrdinalIgnoreCase))
                        {
                            var filterCompanies = _companyListProvider.CheckIsSduPublisherCompany(sourceUsageReportRequest.CompanyIds);
                            sourceUsageReportRequest.CompanyIds.Clear();
                            sourceUsageReportRequest.CompanyIds.AddRange(filterCompanies);
                        }
                        if (string.Equals(publisherName, PublisherName.Bju, StringComparison.OrdinalIgnoreCase))
                        {
                            var filterCompanies = _companyListProvider.CheckIsBjuPublisherCompany(sourceUsageReportRequest.CompanyIds);
                            sourceUsageReportRequest.CompanyIds.Clear();
                            sourceUsageReportRequest.CompanyIds.AddRange(filterCompanies);
                        }
                    }
                }
                if (sourceUsageReportRequest.CompanyIds == null || sourceUsageReportRequest.CompanyIds.Count == 0)
                {
                    return false;
                }
            }
            return true;
        }

        #endregion
    }
}
