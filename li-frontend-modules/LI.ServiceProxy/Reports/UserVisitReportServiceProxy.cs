using LI.Model.BusinessModel.Reports;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// User Visit Report service proxy.
    /// </summary>
    public class UserVisitReportServiceProxy : ServiceProxyBase, IUserVisitReportServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserVisitReportServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public UserVisitReportServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/UserVisitReport/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Method

        /// <summary>
        /// Exports the specified application usage report request.
        /// </summary>
        /// <param name="userVisitReportRequest">The application usage report request.</param>
        /// <returns></returns>
        public byte[] Export(UserVisitReportRequest userVisitReportRequest)
        {
            return MakeRequest<byte[], UserVisitReportRequest>("Export", ServiceRequestType.Post, userVisitReportRequest);
        }

        /// <summary>
        /// Gets the chart.
        /// </summary>
        /// <param name="userVisitReportRequest">The user visit report request.</param>
        /// <returns></returns>
        public VisitUsageReportData GetChart(UserVisitReportRequest userVisitReportRequest)
        {
            return MakeRequest<VisitUsageReportData, UserVisitReportRequest>("GetChart", ServiceRequestType.Post, userVisitReportRequest);
        }

        /// <summary>
        /// Gets the drill down.
        /// </summary>
        /// <param name="userVisitReportRequest">The user visit report request.</param>
        /// <returns></returns>
        public VisitUsageReportData GetDrilldown(UserVisitReportRequest userVisitReportRequest)
        {
            return MakeRequest<VisitUsageReportData, UserVisitReportRequest>("GetDrilldown", ServiceRequestType.Post, userVisitReportRequest);
        }

        #endregion
    }
}
