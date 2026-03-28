using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.GeneralReport
{
    /// <summary>
    /// General report request class
    /// </summary>
    public class GeneralReportRequest
    {

        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralReportRequest"/> class.
        /// </summary>
        public GeneralReportRequest()
        {
            CompanyIds = new List<int>();
            CustomerSegmentIds = new List<long>();
            EventId = new List<int>();
            SearchTypeId = new List<int>();
            CustomerSegmentUnitIds = new List<long>();
            AccountManagers = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int? SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the application identifier.
        /// </summary>
        /// <value>
        /// The application identifier.
        /// </value>
        public int? ApplicationId { get; set; }

        /// <summary>
        /// Gets the company ids.
        /// </summary>
        /// <value>
        /// The company ids.
        /// </value>
        public ICollection<int> CompanyIds { get; }

        /// <summary>
        /// Gets the customer segment ids.
        /// </summary>
        /// <value>
        /// The customer segment ids.
        /// </value>
        public ICollection<long> CustomerSegmentIds { get; }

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
        /// Gets or sets a value indicating whether this instance is apply unique user.
        /// </summary>
        /// <value>
        /// true, if is apply unique user; otherwise, false.
        /// </value>
        public bool IsApplyUniqueUser { get; set; }

        /// <summary>
        /// Gets or sets the event identifier.
        /// </summary>
        /// <value>
        /// The event identifier.
        /// </value>
        public ICollection<int> EventId { get; private set; }

        /// <summary>
        /// Gets or sets the search type identifier.
        /// </summary>
        /// <value>
        /// The search type identifier.
        /// </value>
        public ICollection<int> SearchTypeId { get; private set; }

        /// <summary>
        /// Gets the customer segment unit ids.
        /// </summary>
        /// <value>
        /// The customer segment unit ids.
        /// </value>
        public ICollection<long> CustomerSegmentUnitIds { get; }

        /// <summary>
        /// Gets the account managers.
        /// </summary>
        /// <value>
        /// The account managers.
        /// </value>
        public ICollection<string> AccountManagers { get; }

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start off set.
        /// </value>
        public int StartOffset { get; set; }

        /// <summary>
        /// Gets or sets the size of the page.
        /// </summary>
        /// <value>
        /// The size of the page.
        /// </value>
        public int PageSize { get; set; }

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
