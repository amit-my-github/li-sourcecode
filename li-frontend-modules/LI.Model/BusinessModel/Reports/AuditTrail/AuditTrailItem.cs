using System;

namespace LI.Model.BusinessModel.Reports.AuditTrail
{
    /// <summary>
    /// Audit trail item class
    /// </summary>
    public class AuditTrailItem 
    {
        /// <summary>
        /// Gets or sets the name of the admin.
        /// </summary>
        /// <value>
        /// The name of the admin.
        /// </value>
        public string AdminName { get; set; }

        /// <summary>
        /// Gets or sets the name of the admin company.
        /// </summary>
        /// <value>
        /// The name of the admin company.
        /// </value>
        public string AdminCompanyName { get; set; }

        /// <summary>
        /// Gets or sets the changed made.
        /// </summary>
        /// <value>
        /// The changed made.
        /// </value>
        public string ChangedMade { get; set; }

        /// <summary>
        /// Gets or sets the timestamp.
        /// </summary>
        /// <value>
        /// The timestamp.
        /// </value>
        public DateTime? Timestamp { get; set; }
        
    }
}
