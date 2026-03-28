using LI.SolrClient.Core;
using System.Globalization;

namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Contain query serializer class
    /// </summary>
    public class ContainQuerySerializer : BaseSolrQuerySerializer<SolrContainQuery>
    {
        #region Methods

        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns></returns>
        public override string Serialize(SolrContainQuery query)
        {
            if (query?.FieldName == null || query.Text == null)
            {
                return null;
            }
            return string.Format(CultureInfo.InvariantCulture, "{0}:*{1}*", query.FieldName, FieldQuerySerializer.GetEscapedValue(query.Text, SpecialCharacterEscapeType.AllCharactersWithSpace));
        }

        #endregion
    }
}
