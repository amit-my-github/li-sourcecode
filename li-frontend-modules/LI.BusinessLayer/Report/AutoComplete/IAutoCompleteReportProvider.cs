using LI.Model.BusinessModel.Reports.AutoComplete;

namespace LI.BusinessLayer.Report.AutoComplete
{
    /// <summary>
    /// Interface for the automatic complete report provider.
    /// </summary>
    public interface IAutoCompleteReportProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the total clicks report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        AutoCompleteReportData GetTotalClicksReport(AutoCompleteReportRequest request);

        /// <summary>
        /// Gets the position clicked histogram report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        AutoCompleteReportData GetPositionClickedHistogramReport(AutoCompleteReportRequest request);

        /// <summary>
        /// Gets the unique users report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        AutoCompleteReportData GetUniqueUsersReport(AutoCompleteReportRequest request);

        /// <summary>
        /// Gets the total keystrokes saved report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        AutoCompleteReportData GetTotalKeystrokesSavedReportData(AutoCompleteReportRequest request);

        #endregion
    }
}
