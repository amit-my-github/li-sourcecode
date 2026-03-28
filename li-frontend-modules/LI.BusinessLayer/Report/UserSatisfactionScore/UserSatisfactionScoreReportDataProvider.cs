using LI.Model.BusinessModel.Reports.UserSatisfactionScore;

namespace LI.BusinessLayer.Report.UserSatisfactionScore
{
    /// <summary>
    /// User satisfaction score report data provider class
    /// </summary>
    public class UserSatisfactionScoreReportDataProvider : BusinessBase, IUserSatisfactionScoreReportDataProvider
    {
        #region Member variables

        /// <summary>
        /// The chart data provider
        /// </summary>
        private readonly IChartDataProvider _chartDataProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserSatisfactionScoreReportDataProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="chartDataProvider">The chart.</param>
        public UserSatisfactionScoreReportDataProvider(string subSiteCode, IChartDataProvider chartDataProvider)
        {
            _chartDataProvider = chartDataProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _chartDataProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _chartDataProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        public UserSatisfactionScoreData GetChartData(UserSatisfactionScoreReportRequest request)
        {
            var userSatisfactionScoreReportData = new UserSatisfactionScoreData();
            if (request != null)
            {
                request.ReportPeriod = ReportUtility.TransformToFieldName(request.ReportPeriod);
                userSatisfactionScoreReportData = _chartDataProvider.GetChartData(request);
            }
            return userSatisfactionScoreReportData;
        }

        #endregion
    }
}
