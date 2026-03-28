using LI.SolrClient.Core;
using System.Globalization;

namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Field query serializer class
    /// </summary>
    public class FieldQuerySerializer : BaseSolrQuerySerializer<SolrFieldQuery>
    {
        #region Methods

        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>>Return query in string format</returns>
        public override string Serialize(SolrFieldQuery query)
        {
            if (query?.FieldName == null || query.FieldValue == null)
            {
                return null;
            }

            var slop = query.Quoted && query.Slop.HasValue ? "~" + query.Slop.Value.ToString(CultureInfo.InvariantCulture) : string.Empty;
            return query.Quoted ? string.Format(CultureInfo.InvariantCulture, "{0}:(\"{1}\"{2})", query.FieldName, GetEscapedValue(query.FieldValue, query.EscapeType.HasValue ? query.EscapeType : SpecialCharacterEscapeType.AllCharacters), slop) : string.Format(CultureInfo.InvariantCulture, "{0}:({1})", query.FieldName, GetEscapedValue(query.FieldValue, query.EscapeType));
        }

        /// <summary>
        /// Gets the escaped value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="escapeType">Type of the escape.</param>
        /// <returns>
        /// Returns escaped value
        /// </returns>
        public static string GetEscapedValue(string value, SpecialCharacterEscapeType? escapeType)
        {
            return escapeType.HasValue ? EscapeUtility.EscapeSpecialCharacters(value, escapeType.Value) : value;
        }

        #endregion
    }
}
