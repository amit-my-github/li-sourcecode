using LI.Model.BusinessModel.Reports.Alert;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the export alert report provider.
    /// </summary>
    public interface IExportAlertReportProvider : IBusinessBase
    {
        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="reportResponse">The report request.</param>
        /// <returns>
        /// Byte array of alerts.
        /// </returns>
        byte[] Export(ReportResponse reportResponse);
    }
}
