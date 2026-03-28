namespace LI.SolrClient.Query
{
    /// <summary>
    /// Solr function query class
    /// </summary>
    public class SolrFunctionQuery : ISolrQuery
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrFunctionQuery"/> class.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="functionQuery">The function query.</param>
        public SolrFunctionQuery(ISolrQuery query, string functionQuery)
        {
            Query = query;
            FunctionQuery = functionQuery;
            Quoted = true;
            HookName = "_val_";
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
        /// Gets the function query.
        /// </summary>
        /// <value>
        /// The function query.
        /// </value>
        public string FunctionQuery { get; private set; }

        /// <summary>
        /// Gets or sets the name of the hook.
        /// </summary>
        /// <value>
        /// The name of the hook.
        /// </value>
        public string HookName { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="SolrFunctionQuery"/> is quoted.
        /// </summary>
        /// <value>
        ///   <c>true</c> if quoted; otherwise, <c>false</c>.
        /// </value>
        public bool Quoted { get; set; }

        #endregion
    }
}
