namespace LI.Model.BusinessModel.Reports.Users
{
    /// <summary>
    /// Users activity metrics report request class
    /// </summary>
    /// <seealso cref="ExportScheduleRequest" />
    public class UserActivityReportRequest : ExportScheduleRequest, IScheduleCriteriaData
    {

        #region Properties

        /// <summary>
        /// Gets or sets the report requested by.
        /// </summary>
        /// <value>
        /// The report requested by.
        /// </value>
        public int ReportRequestedBy { get; set; }

        #endregion
    }
}
