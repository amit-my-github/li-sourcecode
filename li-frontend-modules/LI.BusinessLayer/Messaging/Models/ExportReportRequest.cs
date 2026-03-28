using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Messaging.Models
{
    /// <summary>
    /// Export report request class
    /// </summary>
    public class ExportReportRequest
    {
        #region Constructor 

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportReportRequest"/> class.
        /// </summary>
        public ExportReportRequest()
        {
            Email = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the routing key.
        /// </summary>
        /// <value>
        /// The routing key.
        /// </value>
        public string RoutingKey { get; set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is scheduled report request.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is scheduled report request; otherwise, <c>false</c>.
        /// </value>
        public bool IsScheduledReportRequest { get; set; }

        /// <summary>
        /// Gets or sets the type of the schedule.
        /// </summary>
        /// <value>
        /// The type of the schedule.
        /// </value>
        public string ScheduleType { get; set; }

        /// <summary>
        /// Gets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public ICollection<string> Email { get; private set; }

        /// <summary>
        /// Gets or sets the report code.
        /// </summary>
        /// <value>
        /// The report code.
        /// </value>
        public string ReportCode { get; set; }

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
        /// Gets or sets the name of the schedule.
        /// </summary>
        /// <value>
        /// The name of the schedule.
        /// </value>
        public string ScheduleName { get; set; }

        #endregion
    }
}
