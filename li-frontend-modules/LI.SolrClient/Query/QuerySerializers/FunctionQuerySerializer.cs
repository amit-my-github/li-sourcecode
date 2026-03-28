using System.Globalization;

namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Function query serializer class
    /// </summary>
    public class FunctionQuerySerializer : BaseSolrQuerySerializer<SolrFunctionQuery>
    {
        #region Member variables

        /// <summary>
        /// The serializer
        /// </summary>
        private readonly ISolrQuerySerializer _serializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionQuerySerializer"/> class.
        /// </summary>
        /// <param name="serializer">The serializer.</param>
        public FunctionQuerySerializer(ISolrQuerySerializer serializer)
        {
            _serializer = serializer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Serializes the specified query with _val_ hook.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Return query in string format</returns>
        public override string Serialize(SolrFunctionQuery query)
        {
            return query != null ? _serializer.Serialize(query.Query) + GetQuery(query) : string.Empty;
        }

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns query
        /// </returns>
        private static string GetQuery(SolrFunctionQuery query)
        {
            return query != null ? " " + Format(query) : string.Empty;
        }

        /// <summary>
        /// Formats the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Returns formatted query</returns>
        private static string Format(SolrFunctionQuery query)
        {
            return query.Quoted ? string.Format(CultureInfo.InvariantCulture, "{0}:\"{1}\"", query.HookName, query.FunctionQuery) : string.Format(CultureInfo.InvariantCulture, "{0}:{1}", query.HookName, query.FunctionQuery);
        }

        #endregion
    }
}
