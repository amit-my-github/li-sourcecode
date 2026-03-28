using System.Collections.Generic;
using System;

namespace LI.BusinessLayer.Messaging.Models.Reports
{
    /// <summary>
    /// Export users report event class
    /// </summary>
    public class ExportUsersReportEvent : ExportScheduleDetail
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportUsersReportEvent"/> class.
        /// </summary>
        public ExportUsersReportEvent()
        {
            CompanyIds = new List<int>();
            CustomerSegmentIds = new List<long>();
            CustomerSegmentUnitIds = new List<long>();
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
        /// Gets or sets the report period.
        /// </summary>
        /// <value>
        /// The report period.
        /// </value>
        public string ReportPeriod { get; set; }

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
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the report option.
        /// </summary>
        /// <value>
        /// The report option.
        /// </value>
        public string ReportOption { get; set; }

        #endregion
    }
}
