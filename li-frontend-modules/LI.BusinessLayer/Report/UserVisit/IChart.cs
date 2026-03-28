using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Report.UserVisit
{
    /// <summary>
    /// Interface for the chart.
    /// </summary>
    public interface IChart : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns user visit report chart data
        /// </returns>
        VisitUsageReportData GetChartData(UserVisitReportRequest requestData);

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns user visit report chart data
        /// </returns>
        VisitUsageReportData GetUserVisitChart(Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest requestData);

        #endregion
    }
}