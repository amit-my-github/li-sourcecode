using NewExportRequest = LI.Model.BusinessModel.Reports.SourceUsage.ExportRequest;

namespace LI.BusinessLayer.Report.SourceUsage
{
    /// <summary>
    /// Interface for the source usage report excel generator.
    /// </summary>
    public interface ISourceUsageReportExcelGenerator : IBusinessBase
    {
        /// <summary>
        /// Exports the specified source usage report request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        byte[] Export(NewExportRequest request);
    }
}
