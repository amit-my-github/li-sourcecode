using LI.Model.BusinessModel.Reports.Nps;

namespace LI.BusinessLayer.Report.Nps
{
    /// <summary>
    /// Interface for the NPS report chart provider.
    /// </summary>
    public interface INpsReportChartProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the NPS score chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns NPS report response
        /// </returns>
        NpsReportResponse GetNpsScoreChartData(NpsReportRequest request);

        /// <summary>
        /// Gets the NPS driver chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns NPS report response
        /// </returns>
        NpsReportResponse GetNpsDriversChart(NpsReportRequest request);

        /// <summary>
        /// Gets the NPS usage type chart.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns NPS report response
        /// </returns>
        NpsUsageTypeReportResponse GetNpsUsageTypeChart(NpsReportRequest request);

        #endregion
    }
}
