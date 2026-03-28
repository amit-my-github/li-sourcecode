using LI.Model.BusinessModel.Reports.Users;
using LI.SolrClient.Results;

namespace LI.BusinessLayer.Report.Users
{
    /// <summary>
    /// Interface for the users report parser.
    /// </summary>
    public interface IUsersReportParser : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Parses the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Users report response
        /// </returns>
        UsersReportResponse Parse(SolrResult result, UsersReportRequest request);

        #endregion
    }
}
