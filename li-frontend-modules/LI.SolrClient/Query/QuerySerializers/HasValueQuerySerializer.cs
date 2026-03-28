namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Has value query serializer class
    /// </summary>
    public class HasValueQuerySerializer : BaseSolrQuerySerializer<SolrHasValueQuery>
    {
        #region Member variables

        /// <summary>
        /// The serializer
        /// </summary>
        private readonly ISolrQuerySerializer _serializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HasValueQuerySerializer"/> class.
        /// </summary>
        /// <param name="serializer">The serializer.</param>
        public HasValueQuerySerializer(ISolrQuerySerializer serializer)
        {
            _serializer = serializer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Returns query</returns>
        public override string Serialize(SolrHasValueQuery query)
        {
            return query != null ? _serializer.Serialize(new SolrRangeQuery<string>(query.Field, "*", "*")) : string.Empty;
        }

        #endregion
    }
}
