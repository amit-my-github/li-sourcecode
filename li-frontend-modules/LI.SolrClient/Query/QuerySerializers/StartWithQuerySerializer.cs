using LI.SolrClient.Core;
using System.Globalization;

namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Start with query serializer class
    /// </summary>
    public class StartWithQuerySerializer : BaseSolrQuerySerializer<SolrStartWithQuery>
    {
        
        #region Methods

        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns></returns>
        public override string Serialize(SolrStartWithQuery query)
        {
            if (query?.FieldName == null || query.Text == null)
            {
                return null;
            }
            return string.Format(CultureInfo.InvariantCulture, "{0}:{1}*", query.FieldName, FieldQuerySerializer.GetEscapedValue(query.Text, SpecialCharacterEscapeType.AllCharactersWithSpace));
        }

        #endregion
    }
}
