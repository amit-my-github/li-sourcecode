using LI.Model.BusinessModel.Reports.AutoComplete;
using LI.SolrClient.Results;

namespace LI.BusinessLayer.Report.AutoComplete
{
    /// <summary>
    /// Interface for the i result parser.
    /// </summary>
    public interface IResultParser : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Parses the total clicks report.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        AutoCompleteReportData ParseTotalClicksReport(SolrResult result, AutoCompleteReportRequest requestData);

        /// <summary>
        /// Parses the position clicked histogram report.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        AutoCompleteReportData ParsePositionClickedHistogramReport(SolrResult result, AutoCompleteReportRequest request);

        /// <summary>
        /// Parses the unique users report.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        AutoCompleteReportData ParseUniqueUsersReport(SolrResult result, AutoCompleteReportRequest requestData);

        /// <summary>
        /// Parses the total keystrokes saved result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        AutoCompleteReportData ParseTotalKeystrokesSavedResult(SolrResult result, AutoCompleteReportRequest request);

        #endregion
    }
}
