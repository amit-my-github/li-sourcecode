using LI.SolrClient.Core;
using LI.SolrClient.Core.DataType;
using System;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Multiple value field query serializer class
    /// </summary>
    public class MultipleValueFieldQuerySerializer : BaseSolrQuerySerializer<SolrMultipleValueFieldQuery>
    {
        #region Member variables

        /// <summary>
        /// The serializer
        /// </summary>
        private readonly ISolrQuerySerializer _serializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MultipleValueFieldQuerySerializer"/> class.
        /// </summary>
        /// <param name="serializer">The serializer.</param>
        public MultipleValueFieldQuerySerializer(ISolrQuerySerializer serializer)
        {
            _serializer = serializer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns></returns>
        public override string Serialize(SolrMultipleValueFieldQuery query)
        {
            if (query == null || string.IsNullOrWhiteSpace(query.FieldName) || ((query.FieldValues == null || !query.FieldValues.Any()) && (query.FieldValueObjects == null || !query.FieldValueObjects.Any()) && (query.Queries == null || !query.Queries.Any())))
                return null;

            if (query.Queries != null && query.Queries.Any())
            {
                return GenerateQueryFromQueryList(query);
            }
            return GenerateQueryFromStringList(query);
        }

        /// <summary>
        /// Generates the query from query list.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns query
        /// </returns>
        private string GenerateQueryFromQueryList(SolrMultipleValueFieldQuery query)
        {
            var queryBuilder = new StringBuilder();
            foreach (var queryItem in query.Queries)
            {
                if (queryItem == null)
                    continue;
                var sq = _serializer.Serialize(queryItem);
                if (string.IsNullOrWhiteSpace(sq))
                    continue;
                if (queryBuilder.Length > 0)
                    queryBuilder.AppendFormat(CultureInfo.InvariantCulture, " {0} ", (string.Equals(query.Operator, QueryOperator.And, StringComparison.OrdinalIgnoreCase) ? QueryOperator.And : QueryOperator.Or));
                queryBuilder.Append(sq);
            }
            return queryBuilder.Length > 0 ? string.Format(CultureInfo.InvariantCulture, "{0}:({1})", query.FieldName, queryBuilder) : string.Empty;
        }

        /// <summary>
        /// Generates the query from string list.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns query
        /// </returns>
        private string GenerateQueryFromStringList(SolrMultipleValueFieldQuery query)
        {
            string[] array;
            if (query.FieldValues != null && query.FieldValues.Any())
            {
                array = query.FieldValues.Select(x => query.Quoted ? string.Format(CultureInfo.InvariantCulture, "\"{0}\"", EscapeUtility.EscapeSpecialCharacters(x, SpecialCharacterEscapeType.AllCharacters)) : x).ToArray();
            }
            else
            {
                array = query.FieldValueObjects.Select(GetFieldValue).ToArray();
            }

            return _serializer.Serialize(new SolrFieldQuery(query.FieldName, string.Join(" " + (string.Equals(query.Operator, QueryOperator.And, StringComparison.OrdinalIgnoreCase) ? QueryOperator.And : QueryOperator.Or) + " ", array)) { Quoted = false });
        }

        /// <summary>
        /// Gets the field value.
        /// </summary>
        /// <param name="fieldValue">The field value.</param>
        /// <returns>
        /// Returns field value
        /// </returns>
        private static string GetFieldValue(FieldValue fieldValue)
        {
            if (fieldValue.Factor.HasValue)
            {
                return fieldValue.Quoted ? string.Format(CultureInfo.InvariantCulture, "\"{0}\"^{1}", FieldQuerySerializer.GetEscapedValue(fieldValue.Value, fieldValue.EscapeType.HasValue ? fieldValue.EscapeType : SpecialCharacterEscapeType.AllCharacters), fieldValue.Factor.Value.ToString(CultureInfo.InvariantCulture)) : string.Format(CultureInfo.InvariantCulture, "{0}^{1}", FieldQuerySerializer.GetEscapedValue(fieldValue.Value, fieldValue.EscapeType), fieldValue.Factor.Value.ToString(CultureInfo.InvariantCulture));
            }
            return fieldValue.Quoted ? string.Format(CultureInfo.InvariantCulture, "\"{0}\"", FieldQuerySerializer.GetEscapedValue(fieldValue.Value, fieldValue.EscapeType.HasValue ? fieldValue.EscapeType : SpecialCharacterEscapeType.AllCharacters)) : FieldQuerySerializer.GetEscapedValue(fieldValue.Value, fieldValue.EscapeType);
        }

        #endregion
    }
}
