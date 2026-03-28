namespace LI.BusinessLayer.Report.PublicationAccess
{
    /// <summary>
    /// Interface for the excel generator.
    /// </summary>
    public interface IExcelGenerator : IBusinessBase
    {
        /// <summary>
        /// Exports the report.
        /// </summary>
        /// <param name="exportReportData">The export report data.</param>
        /// <returns>Returns report data</returns>
        byte[] Export(ExportReportData exportReportData);
    }
}
