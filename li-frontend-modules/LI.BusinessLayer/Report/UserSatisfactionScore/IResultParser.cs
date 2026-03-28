using LI.Model.BusinessModel.Reports.UserSatisfactionScore;
using LI.SolrClient.Results;

namespace LI.BusinessLayer.Report.UserSatisfactionScore
{
    /// <summary>
    /// Interface for the result parser.
    /// </summary>
    public interface IResultParser : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Parses the report result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns User satisfaction score data
        /// </returns>
        UserSatisfactionScoreData ParseReportResult(SolrResult result, UserSatisfactionScoreReportRequest requestData);

        #endregion
    }
}
