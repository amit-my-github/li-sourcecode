using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Schema;
using LI.SolrClient.Search;

namespace LI.SolrClient
{
    /// <summary>
    /// Interface for the solr searcher.
    /// </summary>
    public interface ISolrSearcher
    {
        #region Methods

        /// <summary>
        /// Searche using specified query.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns query result
        /// </returns>
        SolrResult Search(SolrConfiguration configuration, QueryBuilder query);

        /// <summary>
        /// Gets the schema.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns>
        /// Returns Solr schema
        /// </returns>
        SolrSchema GetSchema(SolrConfiguration configuration);
        
        #endregion
    }
}
