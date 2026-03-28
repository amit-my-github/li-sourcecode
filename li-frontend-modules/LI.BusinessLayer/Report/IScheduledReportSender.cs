namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// Interface for the scheduled report sender.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IScheduledReportSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the scheduled reports.
        /// </summary>
        /// <param name="scheduleType">Type of the schedule.</param>
        /// <param name="triggerDate">The trigger date.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        string SendScheduledReports(string scheduleType, string triggerDate);

        #endregion
    }
}
