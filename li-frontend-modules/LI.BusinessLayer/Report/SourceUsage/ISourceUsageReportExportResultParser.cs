using LI.Model.BusinessModel.Reports;
using LI.SolrClient.Results;
using NewExportRequest = LI.Model.BusinessModel.Reports.SourceUsage.ExportRequest;

namespace LI.BusinessLayer.Report.SourceUsage
{

    /// <summary>
    /// Interface for Source usage report export result parse 
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISourceUsageReportExportResultParser: IBusinessBase
    {
        /// <summary>
        /// Parses the specified source usage result.
        /// </summary>
        /// <param name="solrResult">The solr result.</param>
        /// <param name="exportRequestData">The export request data.</param>
        /// <returns>
        /// List of data for export source usage
        /// </returns>
        SourceUsageReportExportData ParseSourceUsage(SolrResult solrResult, NewExportRequest exportRequestData);
    }
}
