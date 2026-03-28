namespace LI.BusinessLayer.Messaging.Models.Reports
{
    /// <summary>
    /// Export user activity metrics report event class
    /// </summary>
    public class ExportUserActivityMetricsReportEvent : ExportScheduleDetail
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
