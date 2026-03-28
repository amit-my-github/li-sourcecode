using LI.Model.BusinessModel.Reports.AuditTrail;

namespace LI.BusinessLayer.Report.AuditTrail
{
    /// <summary>
    /// Interface for the exporter.
    /// </summary>
    public interface IExporter : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Exports the specified audit trail request.
        /// </summary>
        /// <param name="auditTrailRequest">The audit trail request.</param>
        /// <returns></returns>
        byte[] Export(AuditTrailRequest auditTrailRequest);

        #endregion
    }
}
