using LI.Model.BusinessModel.Reports;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Interface user visit usage report service proxy.
    /// </summary>
    public interface IUserVisitReportServiceProxy : IServiceProxyBase
    {
        /// <summary>
        /// Exports the specified application usage report request.
        /// </summary>
        /// <param name="userVisitReportRequest">The application usage report request.</param>
        /// <returns></returns>
        byte[] Export(UserVisitReportRequest userVisitReportRequest);

        /// <summary>
        /// Gets the chart.
        /// </summary>
        /// <param name="userVisitReportRequest">The user visit report request.</param>
        /// <returns></returns>
        VisitUsageReportData GetChart(UserVisitReportRequest userVisitReportRequest);

        /// <summary>
        /// Gets the drill down.
        /// </summary>
        /// <param name="userVisitReportRequest">The user visit report request.</param>
        /// <returns></returns>
        VisitUsageReportData GetDrilldown(UserVisitReportRequest userVisitReportRequest);
    }
}
