namespace LI.SolrClient.Query
{
    /// <summary>
    /// Solr query boost class
    /// </summary>
    public class SolrQueryBoost : BaseSolrQuery
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrQueryBoost"/> class.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="factor">The factor.</param>
        public SolrQueryBoost(ISolrQuery query, double factor)
        {
            Query = query;
            Factor = factor;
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

        /// <summary>
        /// Gets the factor.
        /// </summary>
        /// <value>
        /// The factor.
        /// </value>
        public double Factor { get; private set; }

        #endregion
    }
}
