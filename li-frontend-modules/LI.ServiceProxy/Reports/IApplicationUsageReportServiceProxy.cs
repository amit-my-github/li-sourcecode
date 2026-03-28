using LI.Model.BusinessModel.Reports;
namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Interface application usage report service proxy.
    /// </summary>
    public interface IApplicationUsageReportServiceProxy : IServiceProxyBase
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

        /// <summary>
        /// Sends the application usage report.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        void SendApplicationUsageReport(ApplicationUsageReportRequest applicationUsageReportRequest);
    }
}
