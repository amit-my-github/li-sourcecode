using LI.Model.BusinessModel.Reports.Users;

namespace LI.BusinessLayer.Report.Users
{
    /// <summary>
    /// Interface for the users report sender.
    /// </summary>
    public interface IUsersReportSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the chart data.
        /// </summary>
        /// <param name="usersReportRequest">The users report request.</param>
        void SendChartData(UsersReportRequest usersReportRequest);

        /// <summary>
        /// Sends the specified users report response.
        /// </summary>
        /// <param name="usersReportRequest">The users report request.</param>
        void Send(UsersReportRequest usersReportRequest);

        /// <summary>
        /// Sends the user activity metrics.
        /// </summary>
        /// <param name="reportRequestedBy">The report requested by.</param>
        void SendUserActivityMetrics(int reportRequestedBy);

        /// <summary>
        /// Sends the user activity metrics report.
        /// </summary>
        /// <param name="reportRequestedBy">The report requested by.</param>
        void SendUserActivityMetricsReport(int reportRequestedBy);

        /// <summary>
        /// Sends the user activity metrics scheduled report request.
        /// </summary>
        /// <param name="userActivityMetricsReportRequest">The user activitymetrics report request.</param>
        void SendUserActivityMetricsScheduledReportRequest(UserActivityReportRequest userActivityMetricsReportRequest);

        #endregion
    }
}