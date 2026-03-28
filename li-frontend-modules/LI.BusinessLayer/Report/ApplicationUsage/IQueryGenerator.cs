using LI.Model.BusinessModel.Reports;
using LI.SolrClient.Search;

namespace LI.BusinessLayer.Report.ApplicationUsage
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
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns solr query to get data
        /// </returns>
        QueryBuilder Generate(ApplicationUsageReportRequest request);

        #endregion
    }
}