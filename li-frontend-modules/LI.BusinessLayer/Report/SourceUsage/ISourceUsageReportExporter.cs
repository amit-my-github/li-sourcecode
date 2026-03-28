using LI.Model.BusinessModel.Reports;
using NewExportRequest = LI.Model.BusinessModel.Reports.SourceUsage.ExportRequest;

namespace LI.BusinessLayer.Report.SourceUsage
{
    /// <summary>
    /// Interface for the source usage report exporter.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISourceUsageReportExporter : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the export data with all departments.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Source usage report export data
        /// </returns>
        SourceUsageReportExportData GetExportDataWithAllDepartments(NewExportRequest requestData);

        /// <summary>
        /// Gets the export data for publisher.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns source usage data to export
        /// </returns>
        SourceUsageReportExportData GetExportDataForPublisher(NewExportRequest requestData);

        #endregion
    }
}
