using LI.Model.BusinessModel.Reports.Search;
using LI.SolrClient.Results;

namespace LI.BusinessLayer.Report.Search
{
    /// <summary>
    /// Interface for the result parser.
    /// </summary>
    public interface IResultParser : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Parses the search report.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        SearchReportData ParseSearchReport(SolrResult result, SearchReportRequest requestData);

        /// <summary>
        /// Parses the frequent search report.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        SearchReportData ParseFrequentSearchReport(SolrResult result);

        /// <summary>
        /// Parses the search performance report.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <returns>Returns the search report data.</returns>
        SearchReportData ParseSearchPerformanceReport(SolrResult result, SearchReportRequest request);

        #endregion
    }
}
