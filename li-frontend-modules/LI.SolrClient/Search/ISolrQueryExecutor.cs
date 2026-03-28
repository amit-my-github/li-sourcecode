using LI.SolrClient.Configuration;
using LI.SolrClient.Results;

namespace LI.SolrClient.Search
{
    /// <summary>
    /// Interface for the solr query executor.
    /// </summary>
    public interface ISolrQueryExecutor
    {
        #region Methods

        /// <summary>
        /// Executes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="configuration">The configuration.</param>
        /// <returns>
        /// Returns query result
        /// </returns>
        SolrResult Execute(QueryBuilder query, SolrConfiguration configuration);

        #endregion
    }
}
