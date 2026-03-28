using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Report.UserVisit
{
    /// <summary>
    /// Interface for the export.
    /// </summary>
    public interface IExport : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Gets the export data for segment.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns user visit data to export
        /// </returns>
        UserVisitReportExportData GetExportDataForSegment(ExportRequest requestData);

        /// <summary>
        /// Gets the export data for segment with all departments.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns user visit report export data
        /// </returns>
        UserVisitReportExportData GetExportDataForSegmentWithAllDepartments(ExportRequest requestData);

        #endregion
    }
}