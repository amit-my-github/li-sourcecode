using LI.Model.BusinessModel.Reports.UserSatisfactionScore;

namespace LI.BusinessLayer.Report.UserSatisfactionScore
{
    /// <summary>
    /// Interface for the excel generator.
    /// </summary>
    public interface IExcelGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the report data.
        /// </summary>
        /// <param name="userSatisfactionScoreReportRequest">The user satisfaction score report request.</param>
        /// <param name="userSatisfactionScoreData">The user satisfaction score data.</param>
        /// <returns>
        /// Returns Byte[]
        /// </returns>
        byte[] GetReportData(UserSatisfactionScoreReportRequest userSatisfactionScoreReportRequest, UserSatisfactionScoreData userSatisfactionScoreData);

        #endregion
    }
}
