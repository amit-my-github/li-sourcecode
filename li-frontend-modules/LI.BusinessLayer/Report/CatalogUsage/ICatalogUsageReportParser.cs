using LI.Model.BusinessModel.Reports.CatalogUsage;
using LI.SolrClient.Results;

namespace LI.BusinessLayer.Report.CatalogUsage
{
    /// <summary>
    /// Interface for the catalog usage report parser.
    /// </summary>
    public interface ICatalogUsageReportParser : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Parses the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        CatalogUsageReportResponse Parse(SolrResult result, CatalogUsageReportRequest request);

        #endregion
    }
}
