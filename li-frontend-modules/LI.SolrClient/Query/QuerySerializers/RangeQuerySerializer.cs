using LI.SolrClient.Query.FieldSerializers;
using System;
using System.Globalization;
using System.Linq;

namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Range query serializer class
    /// </summary>
    public class RangeQuerySerializer : ISolrQuerySerializer
    {
        #region Member variables

        /// <summary>
        /// The field serializer
        /// </summary>
        private readonly ISolrFieldSerializer _fieldSerializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="RangeQuerySerializer"/> class.
        /// </summary>
        /// <param name="fieldSerializer">The field serializer.</param>
        public RangeQuerySerializer(ISolrFieldSerializer fieldSerializer)
        {
            _fieldSerializer = fieldSerializer;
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
            return typeof(ISolrRangeQuery).IsAssignableFrom(queryType);
        }

        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Return query in string format
        /// </returns>
        public string Serialize(object query)
        {
            var q = (ISolrRangeQuery)query;
            return BuildRange(q.FieldName,
                              SerializeValue(q.From),
                              SerializeValue(q.To),
                              q.InclusiveFrom,
                              q.InclusiveTo
                );
        }

        /// <summary>
        /// Builds the range.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="from">From.</param>
        /// <param name="to">To.</param>
        /// <param name="inclusiveFrom">if set to <c>true</c> [inclusive from].</param>
        /// <param name="inclusiveTo">if set to <c>true</c> [inclusive to].</param>
        /// <returns>
        /// Returns rang query
        /// </returns>
        public static string BuildRange(string fieldName, string @from, string @to, bool inclusiveFrom, bool inclusiveTo)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0}:{1}{2} TO {3}{4}", fieldName, inclusiveFrom ? "[" : "{", @from, to, inclusiveTo ? "]" : "}");
        }

        /// <summary>
        /// Serializes the value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns serialized value
        /// </returns>
        private string SerializeValue(object value)
        {
            return value == null ? "*" : _fieldSerializer.Serialize(value).First().FieldValue;
        }

        #endregion
    }
}
