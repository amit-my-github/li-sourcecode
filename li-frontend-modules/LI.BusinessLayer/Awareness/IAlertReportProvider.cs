using LI.Model.BusinessModel.Reports.Alert;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the alert report provider.
    /// </summary>
    public interface IAlertReportProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns alert report data
        /// </returns>
        ReportResponse GetAlerts(ReportRequest reportRequest);

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Byte array of alerts.
        /// </returns>
        byte[] Export(ReportRequest reportRequest);
    }
}
