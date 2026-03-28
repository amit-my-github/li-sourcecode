using LI.Model.BusinessModel.Reports.CatalogUsage;

namespace LI.BusinessLayer.Report.CatalogUsage
{
    /// <summary>
    /// Interface for the catalog usage report chart provider.
    /// </summary>
    public interface ICatalogUsageReportChartProvider : IBusinessBase
    {

        /// <summary>
        /// Gets the catalog usage chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns usage report response
        /// </returns>
        CatalogUsageReportResponse GetChart(CatalogUsageReportRequest request);

    }
}
