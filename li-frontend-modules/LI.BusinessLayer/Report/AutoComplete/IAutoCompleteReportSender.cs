using LI.Model.BusinessModel.Reports.AutoComplete;

namespace LI.BusinessLayer.Report.AutoComplete
{
    /// <summary>
    /// Interface for the automatic complete report sender.
    /// </summary>
    public interface IAutoCompleteReportSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the automatic complete report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendAutoCompleteReport(AutoCompleteReportRequest request);

        /// <summary>
        /// Sends the total clicks report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendTotalClicksReport(AutoCompleteReportRequest request);

        /// <summary>
        /// Sends the position clicked histogram report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendPositionClickedHistogramReport(AutoCompleteReportRequest request);

        /// <summary>
        /// Sends the unique users report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendUniqueUsersReport(AutoCompleteReportRequest request);

        /// <summary>
        /// Sends the total keystrokes saved report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendTotalKeystrokesSavedReport(AutoCompleteReportRequest request);

        #endregion
    }
}
