using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Report.ApplicationUsage
{
    /// <summary>
    /// Interface for the export.
    /// </summary>
    public interface IExport : IBusinessBase
    {

        /// <summary>
        /// Gets the application data to export.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns application usage data to export</returns>
        ExportReportData GetApplicationDataToExport(ApplicationUsageReportRequest requestData);
    }
}