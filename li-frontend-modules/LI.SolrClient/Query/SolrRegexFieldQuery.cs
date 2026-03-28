namespace LI.SolrClient.Query
{
    /// <summary>
    /// Solr regex field query class
    /// </summary>
    public class SolrRegexFieldQuery : BaseSolrQuery
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrRegexFieldQuery"/> class.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="regularExpression">The regular expression.</param>
        public SolrRegexFieldQuery(string fieldName, string regularExpression)
        {
            FieldName = fieldName;
            Expression = regularExpression;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the name of the field.
        /// </summary>
        /// <value>
        /// The name of the field.
        /// </value>
        public string FieldName { get; private set; }

        /// <summary>
        /// Gets the expression.
        /// </summary>
        /// <value>
        /// The expression.
        /// </value>
        public string Expression { get; private set; }

        #endregion
    }
}
