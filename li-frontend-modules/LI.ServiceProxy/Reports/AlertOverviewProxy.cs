using LI.Model.BusinessModel.Reports.Alert;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Alert overview proxy class
    /// </summary>
    public class AlertOverviewProxy : ServiceProxyBase, IAlertOverviewProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertOverviewProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public AlertOverviewProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/AlertOverview/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns alert details
        /// </returns>
        public ReportResponse GetAlerts(ReportRequest reportRequest)
        {
            return MakeRequest<ReportResponse, ReportRequest>("GetAlerts", ServiceRequestType.Post, reportRequest);
        }

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Byte array of excel file
        /// </returns>
        public byte[] Export(ReportRequest reportRequest)
        {
            return MakeRequest<byte[], ReportRequest>("Export", ServiceRequestType.Post, reportRequest);
        }

        /// <summary>
        /// Alerts overview report export.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        public void AlertOverviewReportExport(ReportRequest reportRequest)
        {
            MakeRequest<object, ReportRequest>("AlertOverviewReportExport", ServiceRequestType.Post, reportRequest);
        }

        #endregion
    }
}
