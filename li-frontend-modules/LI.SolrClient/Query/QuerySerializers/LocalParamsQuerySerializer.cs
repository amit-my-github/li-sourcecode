namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Local parameters query serializer class
    /// </summary>
    public class LocalParamsQuerySerializer : BaseSolrQuerySerializer<SolrLocalParamsQuery>
    {
        #region Member variables

        /// <summary>
        /// The serializer
        /// </summary>
        private readonly ISolrQuerySerializer _serializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LocalParamsQuerySerializer"/> class.
        /// </summary>
        /// <param name="serializer">The serializer.</param>
        public LocalParamsQuerySerializer(ISolrQuerySerializer serializer)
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
        public override string Serialize(SolrLocalParamsQuery query)
        {
            return query != null ? query.LocalParams + _serializer.Serialize(query.Query) : string.Empty;
        }

        #endregion
        
    }
}
