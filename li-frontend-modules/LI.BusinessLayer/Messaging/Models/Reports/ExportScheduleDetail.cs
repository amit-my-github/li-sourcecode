using System.Collections.Generic;

namespace LI.BusinessLayer.Messaging.Models.Reports
{
    /// <summary>
    /// Export schedule detail class
    /// </summary>
    public class ExportScheduleDetail
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportScheduleDetail"/> class.
        /// </summary>
        public ExportScheduleDetail()
        {
            Email = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is scheduled report request.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is scheduled report request; otherwise, <c>false</c>.
        /// </value>
        public bool IsScheduledReportRequest { get; set; }

        /// <summary>
        /// Gets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public ICollection<string> Email { get; private set; }

        /// <summary>
        /// Gets or sets the type of the schedule.
        /// </summary>
        /// <value>
        /// The type of the schedule.
        /// </value>
        public string ScheduleType { get; set; }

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
