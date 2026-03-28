using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Report.ApplicationUsage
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
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns list of chart data
        /// </returns>
        ApplicationUsageReportData GetChartData(ApplicationUsageReportRequest request);

        #endregion
    }
}