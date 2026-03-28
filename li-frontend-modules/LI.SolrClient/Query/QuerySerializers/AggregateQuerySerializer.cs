using LI.SolrClient.Exceptions;
using System;
using System.Globalization;

namespace LI.SolrClient.Query.QuerySerializers
{
  /// <summary>
  /// Aggregate query serializer class
  /// </summary>
  public class AggregateQuerySerializer : ISolrQuerySerializer
    {
        #region Member variables

        /// <summary>
        /// The serializers
        /// </summary>
        private readonly ISolrQuerySerializer[] _serializers;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AggregateQuerySerializer"/> class.
        /// </summary>
        /// <param name="serializers">The serializers.</param>
        public AggregateQuerySerializer(ISolrQuerySerializer[] serializers)
        {
            _serializers = serializers;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether this instance [can handle type] the specified query type.
        /// </summary>
        /// <param name="queryType">Type of the query.</param>
        /// <returns>
        /// Returns true if handle; otherwise false
        /// </returns>
        public bool CanHandleType(Type queryType)
        {
            return Array.Exists(_serializers, s => s.CanHandleType(queryType));
        }

        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Return query in string format
        /// </returns>
        /// <exception cref="SolrClientException"></exception>
        public string Serialize(object query)
        {
            if (query == null)
            {
                return string.Empty;
            }
            var queryType = query.GetType();
            foreach (var serializer in _serializers)
            {
                if (serializer.CanHandleType(queryType))
                {
                    return serializer.Serialize(query);
                }
            }
            throw new SolrClientException(string.Format(CultureInfo.InvariantCulture, "Couldn't serialize query '{0}' of type '{1}'", query, queryType));
        }

        #endregion
    }
}
