namespace LI.SolrClient.Query
{
    /// <summary>
    /// Solr join query class
    /// </summary>
    public class SolrJoinQuery : ISolrQuery
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrJoinQuery"/> class.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="fromField">From field.</param>
        /// <param name="toField">To field.</param>
        public SolrJoinQuery(ISolrQuery query, string fromField, string toField)
            : this(query, fromField, toField, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrJoinQuery"/> class.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="fromField">From field.</param>
        /// <param name="toField">To field.</param>
        /// <param name="fromIndex">From index.</param>
        public SolrJoinQuery(ISolrQuery query, string fromField, string toField, string fromIndex)
        {
            Query = query;
            FromField = fromField;
            ToField = toField;
            FromIndex = fromIndex;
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
        /// Gets from field.
        /// </summary>
        /// <value>
        /// From field.
        /// </value>
        public string FromField { get; private set; }

        /// <summary>
        /// Gets to field.
        /// </summary>
        /// <value>
        /// To field.
        /// </value>
        public string ToField { get; private set; }

        /// <summary>
        /// Gets from index.
        /// </summary>
        /// <value>
        /// From index.
        /// </value>
        public string FromIndex { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="SolrJoinQuery"/> is negation.
        /// </summary>
        /// <value>
        ///   <c>true</c> if negation; otherwise, <c>false</c>.
        /// </value>
        public bool Negation { get; set; }

        /// <summary>
        /// Gets or sets the score.
        /// </summary>
        /// <value>
        /// The score.
        /// </value>
        public string Score { get; set; }

        #endregion
    }
}
