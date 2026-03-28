using LI.Model.BusinessModel.Reports.AutoComplete;

namespace LI.BusinessLayer.Report.AutoComplete
{
    /// <summary>
    /// Interface for the i automatic complete report chart provider.
    /// </summary>
    public interface IAutoCompleteReportChartProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        AutoCompleteReportData GetChartData(AutoCompleteReportRequest request);

        /// <summary>
        /// Gets the position clicked histogram chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        AutoCompleteReportData GetPositionClickedHistogramChartData(AutoCompleteReportRequest request);

        /// <summary>
        /// Gets the unique users report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        AutoCompleteReportData GetUniqueUsersReport(AutoCompleteReportRequest request);

        /// <summary>
        /// Gets the total keystrokes saved chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        AutoCompleteReportData GetTotalKeystrokesSavedChartData(AutoCompleteReportRequest request);

        #endregion
    }
}
