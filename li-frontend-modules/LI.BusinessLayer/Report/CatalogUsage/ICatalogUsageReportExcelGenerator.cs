using LI.Model.BusinessModel.Reports.CatalogUsage;

namespace LI.BusinessLayer.Report.CatalogUsage
{
    /// <summary>
    /// Catalog usage report excel generator interface.
    /// </summary>
    public interface ICatalogUsageReportExcelGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the catalog usage report data.
        /// </summary>
        /// <param name="catalogUsageReportRequest">The catalog usage report request.</param>
        /// <param name="catalogUsageReportResponse">The catalog usage report response.</param>
        /// <param name="isTotalUsageReport">if total usage report, is set to True.</param>
        /// <returns>
        /// Returns catalog usage report data.
        /// </returns>
        byte[] GetCatalogUsageReportData(CatalogUsageReportRequest catalogUsageReportRequest, CatalogUsageReportResponse catalogUsageReportResponse, bool isTotalUsageReport);

        #endregion
    }
}
