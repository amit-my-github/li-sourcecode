
namespace LI.BusinessLayer.Report.UserVisit
{
    /// <summary>
    /// Interface of Excel generator.
    /// </summary>
    public interface IExcelGenerator : IBusinessBase
    {
        /// <summary>
        /// Exports the specified source usage report request.
        /// </summary>
        /// <param name="exportRequest">The export request.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        byte[] Export(ExportRequest exportRequest);
    }
}
