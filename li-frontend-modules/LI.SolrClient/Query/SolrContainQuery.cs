namespace LI.SolrClient.Query
{
    /// <summary>
    /// Solr contain query class
    /// </summary>
    /// <seealso cref="BaseSolrQuery" />
    public class SolrContainQuery : BaseSolrQuery
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrContainQuery"/> class.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="text">The text.</param>
        public SolrContainQuery(string fieldName, string text)
        {
            FieldName = fieldName;
            Text = text;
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
        /// Gets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public string Text { get; private set; }

        #endregion
    }
}
