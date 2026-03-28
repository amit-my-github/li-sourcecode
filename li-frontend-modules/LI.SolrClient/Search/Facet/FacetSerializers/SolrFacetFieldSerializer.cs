using LI.SolrClient.Core;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace LI.SolrClient.Search.Facet.FacetSerializers
{
    /// <summary>
    /// Solr facet field serializer class
    /// </summary>
    public class SolrFacetFieldSerializer : BaseFacetSerializer<SolrFacetField>
    {
        #region Member variables

        /// <summary>
        /// The facet field prefix
        /// </summary>
        public const string FacetFieldPrefix = "LPF";

        /// <summary>
        /// The local parameters regex
        /// </summary>
        private static readonly Regex LocalParamsRegex = new Regex(@"\{![^\}]+\}", RegexOptions.Compiled, TimeSpan.FromSeconds(60));

        #endregion

        #region Methods

        /// <summary>
        /// Serializes the specified facet.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>Return serialize form of facet</returns>
        public override IEnumerable<KeyValuePair<string, string>> Serialize(SolrFacetField facet)
        {
            var fieldWithoutLocalParams = LocalParamsRegex.Replace(facet.Field, "");
            if (facet.Prefix != null && facet.Prefix.Count > 1)
            {
                for (var i = 0; i < facet.Prefix.Count; i++)
                {
                    yield return GetLocalParamFormat(facet.Field, facet.Prefix[i], i);
                }
            }
            else
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.FacetField, string.Format(CultureInfo.InvariantCulture, "{0}{1}", GetExcludeTag(facet), facet.Field));
                if (facet.Prefix != null && facet.Prefix.Count > 0)
                    yield return KeyValuePairHelper.Create(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", fieldWithoutLocalParams, QueryStringParameter.FacetPrefix), facet.Prefix[0]);
            }
            if (!string.IsNullOrWhiteSpace(facet.Sort))
                yield return KeyValuePairHelper.Create(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", fieldWithoutLocalParams, QueryStringParameter.FacetSort), facet.Sort);
            if (facet.Limit.HasValue)
                yield return KeyValuePairHelper.Create(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", fieldWithoutLocalParams, QueryStringParameter.FacetLimit), facet.Limit.ToString());
            if (facet.Offset.HasValue)
                yield return KeyValuePairHelper.Create(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", fieldWithoutLocalParams, QueryStringParameter.FacetOffset), facet.Offset.ToString());
            if (facet.MinCount.HasValue)
                yield return KeyValuePairHelper.Create(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", fieldWithoutLocalParams, QueryStringParameter.FacetMinimumCount), facet.MinCount.ToString());
        }

        /// <summary>
        /// Gets the local parameter format.
        /// </summary>
        /// <param name="field">The field.</param>
        /// <param name="prefix">The prefix.</param>
        /// <param name="index">The index.</param>
        /// <returns>
        /// Returns facet field with local parameter format
        /// </returns>
        private static KeyValuePair<string, string> GetLocalParamFormat(string field, string prefix, int index)
        {
            var key = string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}", FacetFieldPrefix, "f" + index.ToString(CultureInfo.InvariantCulture), field);
            var query = string.Format(CultureInfo.InvariantCulture, "{0}=\"{1}\"", QueryStringParameter.FacetPrefix, prefix);
            return KeyValuePairHelper.Create(QueryStringParameter.FacetField, string.Format(CultureInfo.InvariantCulture, "{{!key={0}{1}}}{2}", key, " " + query, field));
        }

        /// <summary>
        /// Gets the exclude parameter.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>Returns exclude tags value</returns>
        private static string GetExcludeTag(SolrFacetField facet)
        {
            var parameters = new StringBuilder();
            if (facet.ExcludedTags.Any())
            {
                parameters.Append(string.Format(CultureInfo.InvariantCulture, "ex={0} ", string.Join(",", facet.ExcludedTags)));
            }
            return parameters.Length > 0 ? string.Format(CultureInfo.InvariantCulture, "{{!{0}}}", parameters.ToString()) : string.Empty;
        }

        #endregion
    }
}
