using System.Globalization;
using System.Text;

namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Join query serializer class
    /// </summary>
    public class JoinQuerySerializer : BaseSolrQuerySerializer<SolrJoinQuery>
    {
        #region Member variables

        /// <summary>
        /// The serializer
        /// </summary>
        private readonly ISolrQuerySerializer _serializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JoinQuerySerializer"/> class.
        /// </summary>
        /// <param name="serializer">The serializer.</param>
        public JoinQuerySerializer(ISolrQuerySerializer serializer)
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
        public override string Serialize(SolrJoinQuery query)
        {
            var result = string.Empty;
            if (query != null)
            {
                var q = _serializer.Serialize(query.Query);
                var param = GetJoinQuery(query);
                result = query.Negation ? string.Format(CultureInfo.InvariantCulture, "{0} _query_:\"{1}{2}\"", QueryOperator.Not, param, q.Replace("\"", "\\\"")) : param + q;
            }
            return result;
        }

        /// <summary>
        /// Gets the join query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns query
        /// </returns>
        private static string GetJoinQuery(SolrJoinQuery query)
        {
            if (string.IsNullOrWhiteSpace(query.FromField) || string.IsNullOrWhiteSpace(query.ToField))
            {
                return string.Empty;
            }

            var joinQuery = new StringBuilder();
            joinQuery.Append("{!join");
            joinQuery.Append(" from=" + query.FromField);
            if (!string.IsNullOrWhiteSpace(query.FromIndex))
            {
                joinQuery.Append(" fromIndex=" + query.FromIndex);
            }
            joinQuery.Append(" to=" + query.ToField);
            if (!string.IsNullOrWhiteSpace(query.Score))
            {
                joinQuery.Append(" score=" + query.Score);
            }
            joinQuery.Append("}");
            return joinQuery.ToString();
        }

        #endregion
    }
}
