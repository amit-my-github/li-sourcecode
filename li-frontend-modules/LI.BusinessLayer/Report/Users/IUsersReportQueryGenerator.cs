using LI.Model.BusinessModel.Reports.Users;
using LI.SolrClient.Search;

namespace LI.BusinessLayer.Report.Users
{
    /// <summary>
    /// Interface for the users report query generator.
    /// </summary>
    public interface IUsersReportQueryGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Generates the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns solr query to get data</returns>
        QueryBuilder Generate(UsersReportRequest request);

        #endregion       
    }
}
