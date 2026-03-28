using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Users;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Users report service proxy class
    /// </summary>
    public class UsersReportServiceProxy : ServiceProxyBase, IUsersReportServiceProxy
    {
        #region Member variables

        /// <summary>
        /// The extended timeout
        /// </summary>
        private const double ExtendedTimeout = 120;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersReportServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public UsersReportServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/UsersReport/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="usersReportRequest">The users report request.</param>
        /// <returns>Returns the chart data.</returns>
        public UsersReportResponse GetChartData(UsersReportRequest usersReportRequest)
        {
            return MakeRequest<UsersReportResponse, UsersReportRequest>("GetChartData", ServiceRequestType.Post, usersReportRequest, ExtendedTimeout);
        }

        /// <summary>
        /// Sends the chart data.
        /// </summary>
        /// <param name="usersReportRequest">The source usage report request.</param>
        public void SendChartData(UsersReportRequest usersReportRequest)
        {
            MakeRequest<object, UsersReportRequest>("SendChartData", ServiceRequestType.Post, usersReportRequest, ExtendedTimeout);
        }

        /// <summary>
        /// Sends the user activity metrics.
        /// </summary>
        /// <param name="reportRequestedBy">The report requested by.</param>
        public void SendUserActivityMetrics(int reportRequestedBy)
        {
            MakeRequest<object, int>("SendUserActivityMetrics", ServiceRequestType.Post, reportRequestedBy);
        }

        /// <summary>
        /// Saves the user activity metrics export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Int64
        /// </returns>
        public long SaveUserActivityMetricsExportSchedule(ReportExportScheduleData<UserActivityReportRequest> request)
        {
            return MakeRequest<long, ReportExportScheduleData<UserActivityReportRequest>>("SaveUserActivityMetricsExportSchedule", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Getes the user activity metrics export schedule.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns></returns>
        public ICollection<ReportExportScheduleData<UserActivityReportRequest>> GetUserActivityMetricsExportSchedule(int userId, string reportCode, string scheduledFor)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                {"reportCode", reportCode },
                {"scheduledFor", scheduledFor }
            };
            return GetRequest<ICollection<ReportExportScheduleData<UserActivityReportRequest>>>("GetUserActivityMetricsExportSchedule", queryParam);
        }

        #endregion
    }
}
