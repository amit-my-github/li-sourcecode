using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Users;
using System.Collections.Generic;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Interface for the users report service proxy.
    /// </summary>
    public interface IUsersReportServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="usersReportRequest">The users report request.</param>
        /// <returns>Returns the chart data.</returns>
        UsersReportResponse GetChartData(UsersReportRequest usersReportRequest);

        /// <summary>
        /// Sends the chart data.
        /// </summary>
        /// <param name="usersReportRequest">The source usage report request.</param>
        void SendChartData(UsersReportRequest usersReportRequest);

        /// <summary>
        /// Sends the user activity metrics.
        /// </summary>
        /// <param name="reportRequestedBy">The report requested by.</param>
        void SendUserActivityMetrics(int reportRequestedBy);

        /// <summary>
        /// Saves the user activity metrics export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Long
        /// </returns>
        long SaveUserActivityMetricsExportSchedule(ReportExportScheduleData<UserActivityReportRequest> request);

        /// <summary>
        /// Getes the user activity metrics export schedule.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        ICollection<ReportExportScheduleData<UserActivityReportRequest>> GetUserActivityMetricsExportSchedule(int userId, string reportCode, string scheduledFor);

        #endregion
    }
}
