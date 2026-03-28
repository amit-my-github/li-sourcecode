using LI.Model.BusinessModel.Reports.UserSatisfactionScore;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// User satisfaction score report service proxy class
    /// </summary>
    public interface IUserSatisfactionScoreReportServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="userSatisfactionScoreReportRequest">The user satisfaction score report request.</param>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        UserSatisfactionScoreData GetChartData(UserSatisfactionScoreReportRequest userSatisfactionScoreReportRequest);

        /// <summary>
        /// Sends the report data.
        /// </summary>
        /// <param name="userSatisfactionScoreReportRequest">The user satisfaction score report request.</param>
        void SendReportData(UserSatisfactionScoreReportRequest userSatisfactionScoreReportRequest);

        #endregion
    }
}
