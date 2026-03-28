using LI.Model.BusinessModel.Reports.UserSatisfactionScore;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// User satisfaction score report service proxy class
    /// </summary>
    public class UserSatisfactionScoreReportServiceProxy : ServiceProxyBase, IUserSatisfactionScoreReportServiceProxy
    {

        #region Member variables

        /// <summary>
        /// The extended timeout
        /// </summary>
        private const double ExtendedTimeout = 120;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the general report service proxy class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public UserSatisfactionScoreReportServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/UserSatisfactionScoreReport/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="userSatisfactionScoreReportRequest">The user satisfaction report request.</param>
        /// <returns>
        /// Returns user satisfaction report data
        /// </returns>
        public UserSatisfactionScoreData GetChartData(UserSatisfactionScoreReportRequest userSatisfactionScoreReportRequest)
        {
            return MakeRequest<UserSatisfactionScoreData, UserSatisfactionScoreReportRequest>("GetChartData", ServiceRequestType.Post, userSatisfactionScoreReportRequest, ExtendedTimeout);
        }

        /// <summary>
        /// Sends the report data.
        /// </summary>
        /// <param name="userSatisfactionScoreReportRequest">The user satisfaction score report request.</param>
        public void SendReportData(UserSatisfactionScoreReportRequest userSatisfactionScoreReportRequest)
        {
            MakeRequest<object, UserSatisfactionScoreReportRequest>("SendReportData", ServiceRequestType.Post, userSatisfactionScoreReportRequest, ExtendedTimeout);
        }

        #endregion
    }
}
