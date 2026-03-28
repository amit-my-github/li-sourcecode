namespace LI.SolrClient.Query
{
    /// <summary>
    /// Solr no cache query class
    /// </summary>
    public class SolrNoCacheQuery : ISolrQuery
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrNoCacheQuery"/> class.
        /// </summary>
        /// <param name="query">The query.</param>
        public SolrNoCacheQuery(ISolrQuery query)
        {
            Query = query;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public ISolrQuery Query { get; private set; }
        
        #endregion
    }
}
