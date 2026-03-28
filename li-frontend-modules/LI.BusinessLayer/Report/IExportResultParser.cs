using LI.BusinessLayer.Report.SourceUsage;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient.Results;

namespace LI.BusinessLayer.Report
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
        /// <returns>
        /// List of data for export
        /// </returns>
        ExportReportData Parse(SolrResult result);

        /// <summary>
        /// Parses the specified source usage result.
        /// </summary>
        /// <param name="solrResult">The solr result.</param>
        /// <param name="exportRequestData">The export request data.</param>
        /// <returns>
        /// List of data for export source usage
        /// </returns>
        SourceUsageReportExportData ParseSourceUsage(SolrResult solrResult, ExportRequest exportRequestData);
    }
}
