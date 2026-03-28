using LI.Model.BusinessModel.Reports.AuditTrail;

namespace LI.BusinessLayer.Report.AuditTrail
{
    /// <summary>
    /// Interface for the report provider.
    /// </summary>
    public interface IReportProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the report.
        /// </summary>
        /// <param name="auditTrailRequest">The audit trail request.</param>
        /// <returns>
        /// Returns Audit trail response
        /// </returns>
        AuditTrailResponse GetReport(AuditTrailRequest auditTrailRequest);

        /// <summary>
        /// Gets the audit trails for export.
        /// </summary>
        /// <param name="auditTrailRequest">The audit trail request.</param>
        /// <returns>
        /// Returns Audit trail response
        /// </returns>
        AuditTrailResponse GetAuditTrailsForExport(AuditTrailRequest auditTrailRequest);

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns audit trail chart data list.
        /// </returns>
        AuditTrailOverviewChartResponse GetChartData(int companyId);

        #endregion
    }
}
