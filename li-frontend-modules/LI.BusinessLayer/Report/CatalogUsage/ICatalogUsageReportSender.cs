using LI.Model.BusinessModel.Reports.CatalogUsage;

namespace LI.BusinessLayer.Report.CatalogUsage
{
    /// <summary>
    /// Catalog usage report sender interface.
    /// </summary>
    public interface ICatalogUsageReportSender : IBusinessBase
    {
        /// <summary>
        /// Sends the catalog usage report data.
        /// </summary>
        /// <param name="catalogUsageReportRequest">The catalog usage report request.</param>
        void SendCatalogUsageReportData(CatalogUsageReportRequest catalogUsageReportRequest);

        /// <summary>
        /// Sends the catalog usage report.
        /// </summary>
        /// <param name="catalogUsageReportRequest">The catalog usage report request.</param>
        void SendCatalogUsageReport(CatalogUsageReportRequest catalogUsageReportRequest);
    }
}
