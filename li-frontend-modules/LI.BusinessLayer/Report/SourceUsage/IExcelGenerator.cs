namespace LI.BusinessLayer.Report.SourceUsage
{
    /// <summary>
    /// Excel generator class.
    /// </summary>
    public interface IExcelGenerator : IBusinessBase
    {
        /// <summary>
        /// Exports the specified source usage report request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        byte[] Export(ExportRequest request);
    }
}
