using LI.SolrClient.Core;
using System;
using System.Globalization;

namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Raw query serializer class
    /// </summary>
    public class RawQuerySerializer : ISolrQuerySerializer
    {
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
            return typeof(IRawQuery).IsAssignableFrom(queryType);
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
            var sq = (IRawQuery)query;
            return sq.Quoted ? string.Format(CultureInfo.InvariantCulture, "\"{0}\"", EscapeUtility.EscapeSpecialCharacters(sq.Query, SpecialCharacterEscapeType.AllCharacters)) : sq.Query;
        }

        #endregion
    }
}
