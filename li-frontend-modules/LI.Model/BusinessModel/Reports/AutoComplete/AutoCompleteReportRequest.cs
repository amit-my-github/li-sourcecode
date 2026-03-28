using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.AutoComplete
{
    /// <summary>
    /// Automatic complete report request class
    /// </summary>
    public class AutoCompleteReportRequest
    {
        #region Constructor 

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoCompleteReportRequest"/> class.
        /// </summary>
        public AutoCompleteReportRequest()
        {
            CompanyIds = new List<int>();
            CustomerSegmentNames = new List<string>();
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
        /// Gets or sets the customer segment names.
        /// </summary>
        /// <value>
        /// The customer segment names.
        /// </value>
        public ICollection<string> CustomerSegmentNames { get; private set; }

        /// <summary>
        /// Gets or sets the report period.
        /// </summary>
        /// <value>
        /// The report period.
        /// </value>
        public string ReportPeriod { get; set; }

        /// <summary>
        /// Gets or sets the report option.
        /// </summary>
        /// <value>
        /// The report option.
        /// </value>
        public string ReportOption { get; set; }

        /// <summary>
        /// Gets the customer segment unit names.
        /// </summary>
        /// <value>
        /// The customer segment unit names.
        /// </value>
        public ICollection<string> CustomerSegmentUnitNames { get; private set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the name of the report.
        /// </summary>
        /// <value>
        /// The name of the report.
        /// </value>
        public string ReportName { get; set; }

        #endregion
    }
}
