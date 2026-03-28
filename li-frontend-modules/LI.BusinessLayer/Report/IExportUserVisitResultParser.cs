using LI.BusinessLayer.Report.UserVisit;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient.Results;

namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// IExportUserVisitResultParser Interface.
    /// </summary>
    public interface IExportUserVisitResultParser : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Parses the visit usage.
        /// </summary>
        /// <param name="solrResult">The solr result.</param>
        /// <param name="exportRequestData">The export request data.</param>
        /// <returns></returns>
        UserVisitReportExportData ParseVisitUsage(SolrResult solrResult, ExportRequest exportRequestData);

        #endregion

    }
}
