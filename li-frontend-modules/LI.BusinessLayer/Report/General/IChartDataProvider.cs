using LI.Model.BusinessModel.Reports.GeneralReport;

namespace LI.BusinessLayer.Report.General
{
    /// <summary>
    /// Interface for chart data provider.
    /// </summary>
    public interface IChartDataProvider: IBusinessBase
    {

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns data for generating chart
        /// </returns>
        GeneralReportData GetChartData(GeneralReportRequest request);

    }
}
