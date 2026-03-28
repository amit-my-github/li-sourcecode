using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.Search
{
    /// <summary>
    /// Search report response class
    /// </summary>
    public class SearchReportResponse: IScheduleCriteriaData
    {
        #region Constructor 

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchReportResponse"/> class.
        /// </summary>
        public SearchReportResponse()
        {
            CustomerSegmentNames = new List<string>();
            AccountManagers = new List<string>();
            EmailDomains = new List<string>();
            CustomerSegmentUnitNames = new List<string>();
            Customers = new List<string>();
        }

        #endregion

        #region Properties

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
        /// Gets or sets the report option.
        /// </summary>
        /// <value>
        /// The report option.
        /// </value>
        public string ReportOption { get; set; }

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
        /// Gets or sets the type of the report.
        /// </summary>
        /// <value>
        /// The type of the report.
        /// </value>
        public string ReportType { get; set; }

        /// <summary>
        /// Gets or sets the sub site.
        /// </summary>
        /// <value>
        /// The sub site.
        /// </value>
        public string SubSite { get; set; }

        /// <summary>
        /// Gets or sets the name of the application.
        /// </summary>
        /// <value>
        /// The name of the application.
        /// </value>
        public string ApplicationType { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public ICollection<string> Customers { get; private set; }

        #endregion
    }
}
