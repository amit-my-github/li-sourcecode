using LI.Model.BusinessModel.Reports.UserSatisfactionScore;

namespace LI.BusinessLayer.Report.UserSatisfactionScore
{
    /// <summary>
    /// Interface for the user satisfaction score report sender.
    /// </summary>
    public interface IUserSatisfactionScoreReportSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Exports the specified user satisfaction score report request.
        /// </summary>
        /// <param name="userSatisfactionScoreReportRequest">The user satisfaction score report request.</param>
        void ExportUserSatisfactionScoreReport(UserSatisfactionScoreReportRequest userSatisfactionScoreReportRequest);

        /// <summary>
        /// Sends the specified user satisfaction score report request.
        /// </summary>
        /// <param name="userSatisfactionScoreReportRequest">The user satisfaction score report request.</param>
        void Send(UserSatisfactionScoreReportRequest userSatisfactionScoreReportRequest);

        #endregion
    }
}
