using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Report.SourceUsage
{
    /// <summary>
    /// Interface for the export.
    /// </summary>
    public interface IExport : IBusinessBase
    {
        #region Methods
        
        /// <summary>
        /// Gets the export data for publisher.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns source usage data to export
        /// </returns>
        SourceUsageReportExportData GetExportDataForPublisher(ExportRequest requestData);

        /// <summary>
        /// Gets the export data for publisher with all departments.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Source usage report export data
        /// </returns>
        SourceUsageReportExportData GetExportDataForPublisherWithAllDepartments(ExportRequest requestData);

        #endregion
    }
}