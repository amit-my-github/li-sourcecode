using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Source usage report request class.
    /// </summary>
    public class SourceUsageReportRequest : UsageReportRequest
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceUsageReportRequest"/> class.
        /// </summary>
        public SourceUsageReportRequest()
        {
            SourceTypes = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the publication title.
        /// </summary>
        /// <value>
        /// The publication title.
        /// </value>
        public string PublicationTitle { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is publisher.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is publisher; otherwise, <c>false</c>.
        /// </value>
        public bool IsPublisher { get; set; }

        /// <summary>
        /// Gets or sets the logged in user company identifier.
        /// </summary>
        /// <value>
        /// The logged in user company identifier.
        /// </value>
        public int? LoggedInUserCompanyId { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is company admin.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is company admin; otherwise, <c>false</c>.
        /// </value>
        public bool IsCompanyAdmin { get; set; }

        /// <summary>
        /// Gets or sets the exported by.
        /// </summary>
        /// <value>
        /// The exported by.
        /// </value>
        public int ExportedBy { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets the source types.
        /// </summary>
        /// <value>
        /// The source types.
        /// </value>
        public ICollection<string> SourceTypes { get; private set; }

        #endregion
    }
}