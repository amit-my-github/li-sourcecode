using LI.Model.BusinessModel.Reports;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Application usage report service proxy.
    /// </summary>
    public class ApplicationUsageReportServiceProxy : ServiceProxyBase, IApplicationUsageReportServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the Application usage report service proxy class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public ApplicationUsageReportServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/ApplicationUsageReport/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Method

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <returns>Returns the drill down data.</returns>
        public ApplicationUsageReportData GetChart(ApplicationUsageReportRequest applicationUsageReportRequest)
        {
            return MakeRequest<ApplicationUsageReportData, ApplicationUsageReportRequest>("GetChart", ServiceRequestType.Post, applicationUsageReportRequest);
        }

        /// <summary>
        /// Gets the drilldown data.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <returns>Returns the drill down data.</returns>
        public ApplicationUsageReportData GetDrilldown(ApplicationUsageReportRequest applicationUsageReportRequest)
        {
            return MakeRequest<ApplicationUsageReportData, ApplicationUsageReportRequest>("GetDrilldown", ServiceRequestType.Post, applicationUsageReportRequest);
        }

        /// <summary>
        /// Sends the application usage report.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        public void SendApplicationUsageReport(ApplicationUsageReportRequest applicationUsageReportRequest)
        {
            MakeRequest<object, ApplicationUsageReportRequest>("SendApplicationUsageReport", ServiceRequestType.Post, applicationUsageReportRequest);
        }

        #endregion
    }
}
