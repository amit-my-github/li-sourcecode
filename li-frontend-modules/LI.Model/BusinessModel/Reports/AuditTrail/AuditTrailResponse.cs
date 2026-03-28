using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.AuditTrail
{
    /// <summary>
    /// Audit trail response class
    /// </summary>
    public class AuditTrailResponse
    {
        /// <summary>
        /// Gets or sets the audit trails.
        /// </summary>
        /// <value>
        /// The audit trails.
        /// </value>
        public List<AuditTrailItem> AuditTrails { get; set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }
    }
}
