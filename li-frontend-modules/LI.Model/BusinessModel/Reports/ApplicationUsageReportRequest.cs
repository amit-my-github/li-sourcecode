using System.Collections.Generic;
namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Application usage report class
    /// </summary>
    public class ApplicationUsageReportRequest : UsageReportRequest
    {
        /// <summary>
        /// Gets or sets the search type ids.
        /// </summary>s
        /// <value>
        /// The search type ids.
        /// </value>
        public ICollection<string> SearchTypeIds { get; set; }

        /// <summary>
        /// Gets or sets the name of the search type.
        /// </summary>
        /// <value>
        /// The name of the search type.
        /// </value>
        public string SearchTypeName { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }
    }
}
