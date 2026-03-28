namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// No cache query serializer class
    /// </summary>
    public class NoCacheQuerySerializer : BaseSolrQuerySerializer<SolrNoCacheQuery>
    {
        #region Member variables

        /// <summary>
        /// The serializer
        /// </summary>
        private readonly ISolrQuerySerializer _serializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NoCacheQuerySerializer"/> class.
        /// </summary>
        /// <param name="serializer">The serializer.</param>
        public NoCacheQuerySerializer(ISolrQuerySerializer serializer)
        {
            _serializer = serializer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Return query in string format</returns>
        public override string Serialize(SolrNoCacheQuery query)
        {
            return query != null ? _serializer.Serialize(new SolrLocalParamsQuery(query.Query, "{!cache=false}")) : string.Empty;
        }

        #endregion
    }
}
