using LI.Model.BusinessModel.Reports.AutoComplete;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Interface for the automatic complete report service proxy.
    /// </summary>
    public interface IAutoCompleteReportServiceProxy : IServiceProxyBase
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

        /// <summary>
        /// Automatics complete report export.
        /// </summary>
        /// <param name="request">The request.</param>
        void AutoCompleteReportExport(AutoCompleteReportRequest request);

        #endregion
    }
}
