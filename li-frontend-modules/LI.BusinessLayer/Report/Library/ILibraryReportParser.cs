using LI.Model.BusinessModel.Reports;
using LI.SolrClient.Results;

namespace LI.BusinessLayer.Report.Library
{
    /// <summary>
    /// Interface for the library report parser.
    /// </summary>
    public interface ILibraryReportParser : IBusinessBase
    {
        /// <summary>
        /// Parses the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <returns>Returns Library report data</returns>
        LibraryReportData Parse(SolrResult result, Model.BusinessModel.Reports.Library.LibraryReportRequest request);
    }
}
