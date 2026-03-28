using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Report.ApplicationUsage
{
    /// <summary>
    /// Interface for ichart result provider.
    /// </summary>
    public interface IApplicationUsageReportChartProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <returns>Returns the chart data.</returns>
        ApplicationUsageReportData GetChart(ApplicationUsageReportRequest applicationUsageReportRequest);

        /// <summary>
        /// Gets the drilldown data.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <returns>Returns the drill down data.</returns>
        ApplicationUsageReportData GetDrilldown(ApplicationUsageReportRequest applicationUsageReportRequest);

    }
}
