using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;
using LI.SolrClient.Results;

namespace LI.BusinessLayer.Report.Search
{
    /// <summary>
    /// Interface for export result parser.
    /// </summary>
    public interface IExportResultParser : IBusinessBase
    {
        /// <summary>
        /// Parses the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// List of data for export
        /// </returns>
        ExportReport Parse(SolrResult result, SearchReportRequest request);

        /// <summary>
        /// Parses the total searches per segment chart data.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// List of data for export
        /// </returns>
        ExportReport ParseTotalSearchesPerSegmentChartData(SolrResult result);
    }
}
