using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.GeneralReport
{
    /// <summary>
    /// User visit report request
    /// </summary>
    public class UserVisitReportRequest
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserVisitReportRequest"/> class.
        /// </summary>
        public UserVisitReportRequest()
        {
            CompanyIds = new List<int>();
            CustomerSegmentIds = new List<long>();
            CustomerSegmentUnitIds = new List<long>();
            AccountManagers = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the company ids.
        /// </summary>
        /// <value>
        /// The company ids.
        /// </value>
        public ICollection<int> CompanyIds { get; private set; }

        /// <summary>
        /// Gets the customer segment ids.
        /// </summary>
        /// <value>
        /// The customer segment ids.
        /// </value>
        public ICollection<long> CustomerSegmentIds { get; private set; }

        /// <summary>
        /// Gets the customer segment unit ids.
        /// </summary>
        /// <value>
        /// The customer segment unit ids.
        /// </value>
        public ICollection<long> CustomerSegmentUnitIds { get; private set; }

        /// <summary>
        /// Gets the account managers.
        /// </summary>
        /// <value>
        /// The account managers.
        /// </value>
        public ICollection<string> AccountManagers { get; private set; }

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
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        #endregion
    }
}
