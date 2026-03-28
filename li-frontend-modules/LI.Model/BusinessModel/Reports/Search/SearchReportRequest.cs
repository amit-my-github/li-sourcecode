using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.Search
{
    /// <summary>
    /// Search report request class
    /// </summary>
    public class SearchReportRequest : ExportScheduleRequest, IScheduleCriteriaData
    {
        #region Constructor 

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchReportRequest"/> class.
        /// </summary>
        public SearchReportRequest()
        {
            CompanyIds = new List<int>();
            CustomerSegmentNames = new List<string>();
            AccountManagers = new List<string>();
            EmailDomains = new List<string>();
            CustomerSegmentUnitNames = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<int> CompanyIds { get; private set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int? SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Gets or sets the application identifier.
        /// </summary>
        /// <value>
        /// The application identifier.
        /// </value>
        public int? ApplicationId { get; set; }

        /// <summary>
        /// Gets or sets the report period.
        /// </summary>
        /// <value>
        /// The report period.
        /// </value>
        public string ReportPeriod { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchQuery { get; set; }

        /// <summary>
        /// Gets or sets the customer segment names.
        /// </summary>
        /// <value>
        /// The customer segment names.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<string> CustomerSegmentNames { get; private set; }

        /// <summary>
        /// Gets or sets the customer segment unit names.
        /// </summary>
        /// <value>
        /// The customer segment unit names.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<string> CustomerSegmentUnitNames { get; private set; }

        /// <summary>
        /// Gets or sets the display limit.
        /// </summary>
        /// <value>
        /// The display limit.
        /// </value>
        public int? DisplayLimit { get; set; }

        /// <summary>
        /// Gets or sets the report option.
        /// </summary>
        /// <value>
        /// The report option.
        /// </value>
        public string ReportOption { get; set; }

        /// <summary>
        /// Gets or sets the is apply unique user.
        /// </summary>
        /// <value>
        /// The is apply unique user.
        /// </value>
        public bool IsApplyUniqueUser { get; set; }

        /// <summary>
        /// Gets or sets the account managers.
        /// </summary>
        /// <value>
        /// The account managers.
        /// </value>
        public ICollection<string> AccountManagers { get; private set; }

        /// <summary>
        /// Gets the email domains.
        /// </summary>
        /// <value>
        /// The email domains.
        /// </value>
        public ICollection<string> EmailDomains { get; private set; }

        /// <summary>
        /// Gets or sets is apply search performance.
        /// </summary>
        /// <value>
        /// <c>true</c> if is apply search performance; otherwise, <c>false</c>.
        /// </value>
        public bool IsApplySearchPerformance { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the type of the report.
        /// </summary>
        /// <value>
        /// The type of the report.
        /// </value>
        public string ReportType { get; set; }

        #endregion
    }
}
