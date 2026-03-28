using LI.Model.BusinessModel.Reports.GeneralReport;
using LI.SolrClient.Results;

namespace LI.BusinessLayer.Report.General
{
    /// <summary>
    /// Interface for general report result parser class.
    /// </summary>
    public interface IGeneralReportResultParser : IBusinessBase
    {

        /// <summary>
        /// Parses the search report.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns></returns>
        GeneralReportData ParseGeneralReport(SolrResult result, GeneralReportRequest requestData);

    }
}
