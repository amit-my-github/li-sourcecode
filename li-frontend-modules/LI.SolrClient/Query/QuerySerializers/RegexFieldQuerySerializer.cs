using System;
using System.Globalization;

namespace LI.SolrClient.Query.QuerySerializers
{
    /// <summary>
    /// Regex field query serializer class
    /// </summary>
    public class RegexFieldQuerySerializer :BaseSolrQuerySerializer<SolrRegexFieldQuery>
    {
        #region Methods

        /// <summary>
        /// Serializes the specified query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Return query in string format</returns>
        public override string Serialize(SolrRegexFieldQuery query)
        {
            if (query == null || query.FieldName == null || query.Expression == null)
            {
                return null;
            }

            var expression = query.Expression;

            if (expression.StartsWith("/", StringComparison.Ordinal) && expression.EndsWith("/", StringComparison.Ordinal))
            {
                expression = expression.Substring(1, expression.Length - 2);
            }

            return string.Format(CultureInfo.InvariantCulture, "{0}:/{1}/", query.FieldName, expression);
        }

        #endregion
    }
}
