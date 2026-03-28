using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports.Users;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Report.Users
{
    /// <summary>
    /// Users report exporter class
    /// </summary>
    public class UsersReportExporter : BusinessBase, IUsersReportExporter
    {
        #region Member variables

        /// <summary>
        /// The users report chart
        /// </summary>
        private readonly IUsersReportChart _usersReportChart;

        /// <summary>
        /// The users report excel generator
        /// </summary>
        private readonly IUsersReportExcelGenerator _usersReportExcelGenerator;

        /// <summary>
        /// The user activity metrics provider
        /// </summary>
        private readonly IUserActivityMetricsProvider _userActivityMetricsProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersReportExporter"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="usersReportChart">The users report chart.</param>
        /// <param name="usersReportExcelGenerator">The users report excel generator.</param>
        /// <param name="userActivityMetricsProvider">The user activity metrics provider.</param>
        public UsersReportExporter(string subSiteCode, IUsersReportChart usersReportChart, IUsersReportExcelGenerator usersReportExcelGenerator, IUserActivityMetricsProvider userActivityMetricsProvider)
        {
            _usersReportExcelGenerator = usersReportExcelGenerator;
            _usersReportChart = usersReportChart;
            _userActivityMetricsProvider = userActivityMetricsProvider;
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
            _usersReportExcelGenerator.SubSiteCode = subSiteCode;
            _usersReportChart.SubSiteCode = subSiteCode;
            _userActivityMetricsProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _usersReportExcelGenerator.UiCultureCode = uiCultureCode;
            _usersReportChart.UiCultureCode = uiCultureCode;
            _userActivityMetricsProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the export data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Users report export data
        /// </returns>
        public byte[] GetExportData(UsersReportRequest request)
        {
            if (request == null)
            {
                return new byte[0];
            }
            var response = _usersReportChart.GetChartData(request);
            var isPreviousYearOption = !string.IsNullOrWhiteSpace(request.ReportOption) && string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase);
            SetExportReportData(response, isPreviousYearOption);
            return _usersReportExcelGenerator.Export(request, response);
        }

        /// <summary>
        /// Gets the user activity metrics.
        /// </summary>
        /// <returns>
        /// Returns user activity metrics
        /// </returns>
        public byte[] GetUserActivityMetrics()
        {
            var userActivityMetricsSummary = _userActivityMetricsProvider.GetUserActivityMetrics(false);
            var userActivityMetricsDetails = _userActivityMetricsProvider.GetUserActivityMetrics(true);
            return userActivityMetricsSummary.HasData() || userActivityMetricsDetails.HasData()
                ? _usersReportExcelGenerator.ExportUserActivityMetrics(userActivityMetricsSummary, userActivityMetricsDetails)
                : new byte[0];
        }

        /// <summary>
        /// Sets the export report data.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>>
        private static void SetExportReportData(UsersReportResponse response, bool isPreviousYearOption)
        {
            var exportData = new List<UsersReportChartData>();
            SetExportData(response.ChartData, exportData);
            if (exportData.HasItem())
            {
                response.ChartData.Clear();
                response.ChartData.AddRange(exportData);
            }
            if (isPreviousYearOption)
            {
                exportData.Clear();
                SetExportData(response.PreviousYearChartData, exportData);
                if (exportData.HasItem())
                {
                    response.PreviousYearChartData.Clear();
                    response.PreviousYearChartData.AddRange(exportData);
                }
            }
        }

        /// <summary>
        /// Sets the export data.
        /// </summary>
        /// <param name="ChartData">The chart data.</param>
        /// <param name="exportData">The export data.</param>
        private static void SetExportData(ICollection<UsersReportChartData> ChartData, ICollection<UsersReportChartData> exportData)
        {
            var year = ""; var period = "";
            foreach (var export in ChartData)
            {
                if (string.Equals(export.Year, year, StringComparison.OrdinalIgnoreCase) && string.Equals(export.Period, period, StringComparison.OrdinalIgnoreCase))
                {
                    period = export.Period; year = export.Year;
                }
                else
                {
                    var subSiteUsers = new Dictionary<string, int>();
                    var data = new UsersReportChartData { Year = export.Year, Period = export.Period };
                    if (!string.IsNullOrEmpty(export.Name))
                    {
                        subSiteUsers = ChartData.Where(item => string.Equals(item.Year, export.Year, StringComparison.OrdinalIgnoreCase) && string.Equals(item.Period, export.Period, StringComparison.OrdinalIgnoreCase)).ToDictionary(i => i.Name, i => i.Count);
                    }
                    data.SubSiteUsers = subSiteUsers;
                    exportData.Add(data);
                    period = export.Period;
                    year = export.Year;
                }
            }
        }

        #endregion

    }
}