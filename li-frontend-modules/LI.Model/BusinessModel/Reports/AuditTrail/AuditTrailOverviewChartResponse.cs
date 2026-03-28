using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.AuditTrail
{
    /// <summary>
    /// Audit trail overview chart response class
    /// </summary>
    public class AuditTrailOverviewChartResponse
    {
        /// <summary>
        /// Gets or sets the ranges.
        /// </summary>
        /// <value>
        /// The ranges.
        /// </value>
        public List<string> Ranges { get; set; }

        /// <summary>
        /// Gets or sets the paid users.
        /// </summary>
        /// <value>
        /// The paid users.
        /// </value>
        public List<int> PaidUsers { get; set; }

        /// <summary>
        /// Gets or sets the free users.
        /// </summary>
        /// <value>
        /// The free users.
        /// </value>
		public List<int> FreeUsers { get; set; }

        /// <summary>
        /// Gets or sets the maximum users.
        /// </summary>
        /// <value>
        /// The maximum users.
        /// </value>
		public List<int> MaxUsers { get; set; }
    }
}
