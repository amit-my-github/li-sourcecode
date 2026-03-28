using LI.Model.BusinessModel.Reports.AuditTrail;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Interface for the audit trail report service proxy.
    /// </summary>
    public interface IAuditTrailReportServiceProxy : IServiceProxyBase
    {
        /// <summary>
        /// Gets the report.
        /// </summary>
        /// <param name="auditTrailRequest">The audit trail request.</param>
        /// <returns>
        /// Returns Audit trail response
        /// </returns>
        AuditTrailResponse GetReport(AuditTrailRequest auditTrailRequest);

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="auditTrailRequest">The report request.</param>
        /// <returns>
        /// Byte array of excel file
        /// </returns>
        byte[] Export(AuditTrailRequest auditTrailRequest);

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Audit trail report detail
        /// </returns>
        AuditTrailOverviewChartResponse GetChartData(int companyId);
    }
}
