using LI.Model.BusinessModel.Reports;
using LI.SolrClient.Search;

namespace LI.BusinessLayer.Report.SourceUsage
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
        QueryBuilder Generate(SourceUsageReportRequest request);

        /// <summary>
        /// Generates the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns solr query to get data</returns>
        QueryBuilder Generate(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest request);

        #endregion
    }
}