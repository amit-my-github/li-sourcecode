using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Query.QuerySerializers;
using LI.SolrClient.Search.Parameters;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.SolrClient.Search.Facet.FacetSerializers
{
    /// <summary>
    /// Solr json facet serializer class
    /// </summary>
    public class SolrJsonFacetSerializer : BaseFacetSerializer<SolrJsonFacet>
    {
        #region Member variables

        /// <summary>
        /// The field serializer
        /// </summary>
        private readonly ISolrFieldSerializer _fieldSerializer;

        /// <summary>
        /// The serializer
        /// </summary>
        private readonly ISolrQuerySerializer _serializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrJsonFacetSerializer"/> class.
        /// </summary>
        /// <param name="fieldSerializer">The field serializer.</param>
        /// <param name="serializer">The serializer.</param>
        public SolrJsonFacetSerializer(ISolrFieldSerializer fieldSerializer, ISolrQuerySerializer serializer)
        {
            _fieldSerializer = fieldSerializer;
            _serializer = serializer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Serializes the specified facet.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>Return serialize form of facet</returns>
        public override IEnumerable<KeyValuePair<string, string>> Serialize(SolrJsonFacet facet)
        {
            var jsonFacet = GetJsonFacet(facet);
            yield return new KeyValuePair<string, string>(QueryStringParameter.JsonFacet, jsonFacet.ToString(Formatting.None));
        }

        /// <summary>
        /// Gets the json facet.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>
        /// Returns json object
        /// </returns>
        private JObject GetJsonFacet(SolrJsonFacet facet)
        {
            var jsonFacet = new JObject();
            switch (facet.FacetType)
            {
                case JsonFacetType.Terms:
                    jsonFacet = GetTermsFacetJson(facet);
                    break;
                case JsonFacetType.Query:
                    jsonFacet = GetQueryFacetJson(facet);
                    break;
                case JsonFacetType.Range:
                    jsonFacet = GetRangeFacetJson(facet);
                    break;
                case JsonFacetType.Function:
                    jsonFacet = GetFunctionFacetJson(facet);
                    break;
            }
            return jsonFacet;
        }

        /// <summary>
        /// Gets the range facet json.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>
        /// Returns json object
        /// </returns>
        private JObject GetRangeFacetJson(SolrJsonFacet facet)
        {
            var json = new JObject();
            if (facet.RangeFacetParameters != null)
            {
                json.Add(new JProperty("type", "range"));
                json.Add(new JProperty("field", facet.RangeFacetParameters.Field));
                json.Add(new JProperty("start", SerializeValue(facet.RangeFacetParameters.Start)));
                json.Add(new JProperty("end", SerializeValue(facet.RangeFacetParameters.End)));
                json.Add(new JProperty("gap", facet.RangeFacetParameters.Gap));
                if (facet.RangeFacetParameters.MinCount.HasValue)
                {
                    json.Add(new JProperty("mincount", facet.RangeFacetParameters.MinCount.Value));
                }
                if (facet.RangeFacetParameters.HardEnd.HasValue)
                {
                    json.Add(new JProperty("hardend", facet.RangeFacetParameters.HardEnd.Value));
                }
                if (facet.RangeFacetParameters.Domain?.ExcludedTags != null && facet.RangeFacetParameters.Domain.ExcludedTags.Count > 0)
                {
                    json.Add(GetDomainJson(facet.RangeFacetParameters.Domain));
                }
            }
            if (facet.SubFacet != null)
            {
                json.Add(new JProperty("facet", GetJsonFacet(facet.SubFacet)));
            }
            return new JObject(new JProperty(facet.Key, json));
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
        /// Gets the query facet json.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>
        /// Returns json object
        /// </returns>
        private JObject GetQueryFacetJson(SolrJsonFacet facet)
        {
            var json = new JObject();
            if (facet.QueryFacetParameters != null)
            {
                json.Add(new JProperty("type", "query"));
                json.Add(new JProperty("q", _serializer.Serialize(facet.QueryFacetParameters.Query)));
                if (facet.QueryFacetParameters.Domain?.ExcludedTags != null && facet.QueryFacetParameters.Domain.ExcludedTags.Count > 0)
                {
                    json.Add(GetDomainJson(facet.QueryFacetParameters.Domain));
                }
            }
            if (facet.SubFacet != null)
            {
                json.Add(new JProperty("facet", GetJsonFacet(facet.SubFacet)));
            }
            return new JObject(new JProperty(facet.Key, json));
        }

        /// <summary>
        /// Gets the function facet json.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>
        /// Returns json object
        /// </returns>
        private static JObject GetFunctionFacetJson(SolrJsonFacet facet)
        {
            var json = new JObject();
            if (!string.IsNullOrWhiteSpace(facet.SolrFunction))
            {
                json.Add(new JProperty(facet.Key, facet.SolrFunction));
            }
            return json;
        }

        /// <summary>
        /// Gets the terms facet json.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>
        /// Returns json object
        /// </returns>
        private JObject GetTermsFacetJson(SolrJsonFacet facet)
        {
            var json = new JObject();
            if (facet.TermsFacetParameters != null)
            {
                json.Add(new JProperty("type", "terms"));
                json.Add(new JProperty("field", facet.TermsFacetParameters.Field));
                if (facet.TermsFacetParameters.Limit.HasValue)
                {
                    json.Add(new JProperty("limit", facet.TermsFacetParameters.Limit.Value));
                }
                if (facet.TermsFacetParameters.Offset.HasValue)
                {
                    json.Add(new JProperty("offset", facet.TermsFacetParameters.Offset.Value));
                }
                if (facet.TermsFacetParameters.MinCount.HasValue)
                {
                    json.Add(new JProperty("mincount", facet.TermsFacetParameters.MinCount.Value));
                }
                if (facet.TermsFacetParameters.Missing.HasValue)
                {
                    json.Add(new JProperty("missing", facet.TermsFacetParameters.Missing.Value));
                }
                if (facet.TermsFacetParameters.NumberBuckets.HasValue)
                {
                    json.Add(new JProperty("numBuckets", facet.TermsFacetParameters.NumberBuckets.Value));
                }
                if (facet.TermsFacetParameters.AllBuckets.HasValue)
                {
                    json.Add(new JProperty("allBuckets", facet.TermsFacetParameters.AllBuckets.Value));
                }
                if (!string.IsNullOrWhiteSpace(facet.TermsFacetParameters.Prefix))
                {
                    json.Add(new JProperty("prefix", facet.TermsFacetParameters.Prefix));
                }
                if (!string.IsNullOrWhiteSpace(facet.TermsFacetParameters.SortBy))
                {
                    json.Add(new JProperty("sort", new JObject(new JProperty(facet.TermsFacetParameters.SortBy, facet.TermsFacetParameters.SortingDirection.ToString().ToLower(CultureInfo.CurrentCulture)))));
                }
                if (facet.TermsFacetParameters.Domain?.ExcludedTags != null && facet.TermsFacetParameters.Domain.ExcludedTags.Count > 0)
                {
                    json.Add(GetDomainJson(facet.TermsFacetParameters.Domain));
                }
            }
            if (facet.SubFacet != null)
            {
                json.Add(new JProperty("facet", GetJsonFacet(facet.SubFacet)));
            }
            return new JObject(new JProperty(facet.Key, json));
        }

        /// <summary>
        /// Gets the domain json.
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        /// <returns>
        /// Returns property
        /// </returns>
        private static JProperty GetDomainJson(JsonFacetDomainParameters parameters)
        {
            return new JProperty("domain", new JObject(new JProperty("excludeTags", string.Join(",", parameters.ExcludedTags))));
        }

        #endregion
    }
}
