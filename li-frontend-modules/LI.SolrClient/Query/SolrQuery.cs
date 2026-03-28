namespace LI.SolrClient.Query
{
    /// <summary>
    /// Solr query class
    /// </summary>
    public class SolrQuery : BaseSolrQuery, IRawQuery
    {
        #region Member variables

        /// <summary>
        /// The query
        /// </summary>
        private readonly string _query;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrQuery"/> class. Used to initialize raw query without formating or escaping.
        /// </summary>
        /// <param name="query">The query.</param>
        public SolrQuery(string query)
        {
            _query = query;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrQuery"/> class. Used to initialize genearate formating or escaping value if quoted set to true
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="quoted">if set to <c>true</c> [quoted].</param>
        public SolrQuery(string query, bool quoted)
        {
            _query = query;
            Quoted = quoted;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public string Query
        {
            get { return _query; }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="SolrQuery"/> is quoted.
        /// </summary>
        /// <value>
        ///   <c>true</c> if quoted; otherwise, <c>false</c>.
        /// </value>
        public bool Quoted { get; set; }

        /// <summary>
        /// Gets All result query.
        /// </summary>
        /// <value>
        /// All result query.
        /// </value>
        public static BaseSolrQuery All => new SolrQuery("*:*");

        #endregion
    }
}
