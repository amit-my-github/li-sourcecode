using LI.Model.BusinessModel.Reports.Search;
using LI.SolrClient.Search;

namespace LI.BusinessLayer.Report.Search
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
        QueryBuilder Generate(SearchReportRequest requestData);

        #endregion
    }
}
