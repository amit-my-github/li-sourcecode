using LI.SolrClient.Core;
using LI.SolrClient.Query.FieldSerializers;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.SolrClient.Search.Facet.FacetSerializers
{
    /// <summary>
    /// Solr facet range serializer class
    /// </summary>
    /// <seealso cref="SolrFacetRange" />
    public class SolrFacetRangeSerializer : BaseFacetSerializer<SolrFacetRange>
    {
        #region Member variables

        /// <summary>
        /// The field serializer
        /// </summary>
        private readonly ISolrFieldSerializer _fieldSerializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrFacetRangeSerializer"/> class.
        /// </summary>
        /// <param name="fieldSerializer">The field serializer.</param>
        public SolrFacetRangeSerializer(ISolrFieldSerializer fieldSerializer)
        {
            _fieldSerializer = fieldSerializer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Serializes the specified facet.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>
        /// Return serialize form of facet
        /// </returns>
        public override IEnumerable<KeyValuePair<string, string>> Serialize(SolrFacetRange facet)
        {
            yield return KeyValuePairHelper.Create(QueryStringParameter.FacetRange, string.Format(CultureInfo.InvariantCulture, "{0}{1}", GetExcludeTag(facet), facet.Field));
            if (facet.Start != null)
            {
                yield return KeyValuePairHelper.Create(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", facet.Field, QueryStringParameter.FacetRangeStart), SerializeValue(facet.Start));
            }
            if (facet.End != null)
            {
                yield return KeyValuePairHelper.Create(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", facet.Field, QueryStringParameter.FacetRangeEnd), SerializeValue(facet.End));
            }
            if (!string.IsNullOrWhiteSpace(facet.Gap))
            {
                yield return KeyValuePairHelper.Create(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", facet.Field, QueryStringParameter.FacetRangeGap), facet.Gap);
            }
            if (facet.HardEnd.HasValue)
            {
                yield return KeyValuePairHelper.Create(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", facet.Field, QueryStringParameter.FacetRangeHardEnd), facet.HardEnd.ToString().ToLowerInvariant());
            }
            if (!string.IsNullOrWhiteSpace(facet.Include))
            {
                yield return KeyValuePairHelper.Create(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", facet.Field, QueryStringParameter.FacetRangeInclude), facet.Include);
            }
            if (!string.IsNullOrWhiteSpace(facet.Other))
            {
                yield return KeyValuePairHelper.Create(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", facet.Field, QueryStringParameter.FacetRangeOther), facet.Other);
            }
            if (!string.IsNullOrWhiteSpace(facet.Method))
            {
                yield return KeyValuePairHelper.Create(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", facet.Field, QueryStringParameter.FacetRangeMethod), facet.Method);
            }
            if (facet.MinCount.HasValue)
            {
                yield return KeyValuePairHelper.Create(string.Format(CultureInfo.InvariantCulture, "f.{0}.{1}", facet.Field, QueryStringParameter.FacetMinimumCount), facet.MinCount.ToString());
            }            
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
            return _fieldSerializer.Serialize(value).First().FieldValue;
        }

        /// <summary>
        /// Gets the exclude parameter.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>Returns exclude tags value</returns>
        private static string GetExcludeTag(SolrFacetRange facet)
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
