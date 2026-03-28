using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Report.UserVisit
{
    /// <summary>
    ///  Interface for ichart result provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IUserVisitReportChartProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="userVisitReportRequest">The user visit report request.</param>
        /// <returns>Returns the chart data.</returns>
        VisitUsageReportData GetChart(UserVisitReportRequest userVisitReportRequest);

        /// <summary>
        /// Gets the drill down data.
        /// </summary>
        /// <param name="userVisitReportRequest">The user visit report request.</param>
        /// <returns>Returns the drill down data.</returns>
        VisitUsageReportData GetDrilldown(UserVisitReportRequest userVisitReportRequest);

        /// <summary>
        /// Gets the user visit chart.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the user visit chart data.</returns>
        VisitUsageReportData GetUserVisitChart(Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest request);
    }
}
