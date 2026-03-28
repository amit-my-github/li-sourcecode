using LI.Model.BusinessModel.Reports.UserSatisfactionScore;

namespace LI.BusinessLayer.Report.UserSatisfactionScore
{
    /// <summary>
    /// Interface for the chart data provider.
    /// </summary>
    public interface IChartDataProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        UserSatisfactionScoreData GetChartData(UserSatisfactionScoreReportRequest request);

        #endregion
    }
}
