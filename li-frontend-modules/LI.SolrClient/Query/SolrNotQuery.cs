namespace LI.SolrClient.Query
{
    /// <summary>
    /// Solr not query class
    /// </summary>
    public class SolrNotQuery : BaseSolrQuery
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrNotQuery"/> class.
        /// </summary>
        /// <param name="query">The query.</param>
        public SolrNotQuery(ISolrQuery query)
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
