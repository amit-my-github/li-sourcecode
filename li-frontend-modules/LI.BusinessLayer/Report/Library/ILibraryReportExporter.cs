using LI.Model.BusinessModel.Reports.Library;

namespace LI.BusinessLayer.Report.Library
{
    /// <summary>
    /// Interface for the library report exporter.
    /// </summary>
    public interface ILibraryReportExporter : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the total usage of library books data to export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the total usage of library books data to export.
        /// </returns>
        byte[] GetTotalUsageOfLibraryBooksDataToExport(LibraryReportRequest request);

        #endregion
    }
}
