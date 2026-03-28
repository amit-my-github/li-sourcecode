namespace LI.Model.BusinessModel.Reports
{
    /// <summary>
    /// Report export schedule request class
    /// </summary>
    public class ReportExportScheduleDetails
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the report code.
        /// </summary>
        /// <value>
        /// The report code.
        /// </value>
        public string ReportCode { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the type of the schedule.
        /// </summary>
        /// <value>
        /// The type of the schedule.
        /// </value>
        public string ScheduleType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is active.
        /// </summary>
        /// <value>
        /// True, if this instance is active; otherwise, False.
        /// </value>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the scheduled for.
        /// </summary>
        /// <value>
        /// The scheduled for.
        /// </value>
        public string ScheduledFor { get; set; }

        #endregion
    }
}
