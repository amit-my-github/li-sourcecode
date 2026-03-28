using LI.Model.BusinessModel.Reports;
using LI.SolrClient.Search;

namespace LI.BusinessLayer.Report.UserVisit
{
    /// <summary>
    /// Interface for the query generator.
    /// </summary>
    public interface IQueryGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns solr query to get data
        /// </returns>
        QueryBuilder Generate(UserVisitReportRequest requestData);

        /// <summary>
        /// Generate the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns solr query to get data</returns>
        QueryBuilder Generate(Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest request);

        #endregion
    }
}