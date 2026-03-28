namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Not query serializer class
    /// </summary>
    public class NotQuerySerializer : BaseSolrQuerySerializer<SolrNotQuery>
    {
        #region Member variables

        /// <summary>
        /// The serializer
        /// </summary>
        private readonly ISolrQuerySerializer _serializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NotQuerySerializer"/> class.
        /// </summary>
        /// <param name="serializer">The serializer.</param>
        public NotQuerySerializer(ISolrQuerySerializer serializer)
        {
            _serializer = serializer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>>Return query in string format</returns>
        public override string Serialize(SolrNotQuery query)
        {
            return query != null ? QueryOperator.Not + " " + _serializer.Serialize(query.Query) : string.Empty;
        }

        #endregion
    }
}
