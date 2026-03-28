using LI.Model.BusinessModel.Reports.AuditTrail;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Audit trail report service proxy class
    /// </summary>
    public class AuditTrailReportServiceProxy : ServiceProxyBase, IAuditTrailReportServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditTrailReportServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public AuditTrailReportServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/AuditTrail/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Method

        /// <summary>
        /// Gets the report.
        /// </summary>
        /// <param name="auditTrailRequest">The audit trail request.</param>
        /// <returns>
        /// Returns Audit trail response
        /// </returns>
        public AuditTrailResponse GetReport(AuditTrailRequest auditTrailRequest)
        {
            return MakeRequest<AuditTrailResponse, AuditTrailRequest>("GetReport", ServiceRequestType.Post, auditTrailRequest);
        }

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="auditTrailRequest">The report request.</param>
        /// <returns>
        /// Byte array of excel file
        /// </returns>
        public byte[] Export(AuditTrailRequest auditTrailRequest)
        {
            return MakeRequest<byte[], AuditTrailRequest>("Export", ServiceRequestType.Post, auditTrailRequest);
        }

        /// <summary>
        /// Gets the report.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Audit trail report detail
        /// </returns>
        public AuditTrailOverviewChartResponse GetChartData(int companyId)
        {
            return MakeRequest<AuditTrailOverviewChartResponse, int>("GetChartData", ServiceRequestType.Post, companyId);
        }

        #endregion
    }
}
