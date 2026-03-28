using LI.Model.BusinessModel.Reports.Alert;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Interface for the overview report proxy.
    /// </summary>
    public interface IAlertOverviewProxy : IServiceProxyBase
    {
        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns alert details
        /// </returns>
        ReportResponse GetAlerts(ReportRequest reportRequest);

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Byte array of excel file
        /// </returns>
        byte[] Export(ReportRequest reportRequest);

        /// <summary>
        /// Alerts overview report export.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        void AlertOverviewReportExport(ReportRequest reportRequest);
    }
}
