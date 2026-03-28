using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// User visit report request
    /// </summary>
    public class UserVisitReportRequest : UsageReportRequest
    {
        /// <summary>
        /// Gets or sets the name of the segment.
        /// </summary>
        /// <value>
        /// The name of the segment.
        /// </value>
        public string SegmentName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is segment.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is segment; otherwise, <c>false</c>.
        /// </value>
        public bool IsSegment { get; set; }

        /// <summary>
        /// Gets or sets the logged in user company identifier.
        /// </summary>
        /// <value>
        /// The logged in user company identifier.
        /// </value>
        public int? LoggedInUserCompanyId { get; set; }
        
        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Segment { get; set; }

        /// <summary>
        /// Gets or sets the search type ids.
        /// </summary>
        /// <value>
        /// The search type ids.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<string> SearchTypeIds { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is company admin.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is company admin; otherwise, <c>false</c>.
        /// </value>
        public bool IsCompanyAdmin { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }
    }
}
