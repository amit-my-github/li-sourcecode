using System;
using System.Globalization;
using System.Text;

namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Multiple criteria query serializer class
    /// </summary>
    public class MultipleCriteriaQuerySerializer : BaseSolrQuerySerializer<SolrMultipleCriteriaQuery>
    {
        #region Member variables

        /// <summary>
        /// The serializer
        /// </summary>
        private readonly ISolrQuerySerializer _serializer;

        /// <summary>
        /// Initializes a new instance of the <see cref="MultipleCriteriaQuerySerializer"/> class.
        /// </summary>
        /// <param name="serializer">The serializer.</param>
        public MultipleCriteriaQuerySerializer(ISolrQuerySerializer serializer)
        {
            _serializer = serializer;
        }

        #endregion

        #region Constructors & Finalizers

        #endregion

        #region Methods

        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Return query in string format</returns>
        public override string Serialize(SolrMultipleCriteriaQuery query)
        {
            var queryBuilder = new StringBuilder();
            int count = 0;
            if (query != null && query.Queries != null)
            {
                foreach (var queryItem in query.Queries)
                {
                    if (queryItem == null)
                    {
                        continue;
                    }
                    var sq = _serializer.Serialize(queryItem);
                    if (string.IsNullOrWhiteSpace(sq))
                    {
                        continue;
                    }
                    if (queryBuilder.Length > 0)
                    {
                        queryBuilder.AppendFormat(CultureInfo.CurrentCulture, " {0} ", string.Equals(query.Operator, QueryOperator.And, StringComparison.OrdinalIgnoreCase) ? QueryOperator.And : QueryOperator.Or);
                    }
                    queryBuilder.Append(sq);
                    count++;
                }
            }
            var queryString = queryBuilder.ToString();
            if (!string.IsNullOrWhiteSpace(queryString) && count > 1)
            {
                queryString = "(" + queryString + ")";
            }
            return queryString;
        }

        #endregion
    }
}
