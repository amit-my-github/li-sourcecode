namespace LI.SolrClient.Query
{
    /// <summary>
    /// Solr has value query class
    /// </summary>
    public class SolrHasValueQuery : BaseSolrQuery
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrHasValueQuery"/> class.
        /// </summary>
        /// <param name="field">The field.</param>
        public SolrHasValueQuery(string field)
        {
            Field = field;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the field.
        /// </summary>
        /// <value>
        /// The field.
        /// </value>
        public string Field { get; private set; }

        #endregion
    }
}
