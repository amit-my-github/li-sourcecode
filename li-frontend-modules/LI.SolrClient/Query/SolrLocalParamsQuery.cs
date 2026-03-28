namespace LI.SolrClient.Query
{
    /// <summary>
    /// Solr local parameters query class
    /// </summary>
    public class SolrLocalParamsQuery : ISolrQuery
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrLocalParamsQuery"/> class.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="localParams">The local parameters.</param>
        public SolrLocalParamsQuery(ISolrQuery query, string localParams)
        {
            Query = query;
            LocalParams = localParams;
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
        /// Gets the local parameters.
        /// </summary>
        /// <value>
        /// The local parameters.
        /// </value>
        public string LocalParams { get; private set; }

        #endregion
    }
}
