using LI.Model.BusinessModel.Reports.CatalogUsage;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Interface for catalog usage report service proxy.
    /// </summary>
    public interface ICatalogUsageReportServiceProxy : IServiceProxyBase
    {
        /// <summary>
        /// Gets the catalog usage chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Catalog usage report response
        /// </returns>
        CatalogUsageReportResponse GetChart(CatalogUsageReportRequest request);

        /// <summary>
        /// Sends the catalog usage report data.
        /// </summary>
        /// <param name="catalogUsageReportRequest">The catalog usage report request.</param>
        void SendCatalogUsageReportData(CatalogUsageReportRequest catalogUsageReportRequest);
    }
}
