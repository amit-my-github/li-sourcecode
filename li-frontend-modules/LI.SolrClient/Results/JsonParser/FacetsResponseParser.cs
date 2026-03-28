using LI.SolrClient.Schema;
using LI.SolrClient.Search.Facet.FacetSerializers;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.SolrClient.Results.JsonParser
{
    /// <summary>
    /// Facets response parser class
    /// </summary>
    public class FacetsResponseParser : ISolrResponseParser
    {
        #region Methods

        /// <summary>
        /// Parses the specified response.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="schema">The schema.</param>
        /// <param name="result">The result.</param>
        public void Parse(JObject response, SolrSchema schema, SolrResult result)
        {
            ParseFacetCounts(response, result);
            ParseJsonFacets(response, result);
        }

        /// <summary>
        /// Parses the facet counts.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="result">The result.</param>
        private void ParseFacetCounts(JObject response, SolrResult result)
        {
            var facetCounts = response.SelectToken("facet_counts");
            if (facetCounts == null)
                return;
            var facetQueries = ParseFacetQueries(facetCounts);
            if (facetQueries != null)
            {
                result.FacetQueries = facetQueries;
            }
            var facetFields = ParseFacetFields(facetCounts);
            if (facetFields != null)
            {
                result.FacetFields = facetFields;
            }
            var facetPivots = ParseFacetPivots(facetCounts);
            if (facetPivots != null)
            {
                result.FacetPivots = facetPivots;
            }
            var facetRanges = ParseFacetRanges(facetCounts);
            if (facetRanges != null)
            {
                result.FacetRanges = facetRanges;
            }
        }

        /// <summary>
        /// Parses the json facets.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="result">The result.</param>
        private void ParseJsonFacets(JObject response, SolrResult result)
        {
            var facets = response.SelectToken("facets");
            if (facets == null || !facets.Any()) return;
            result.JsonFacet = new JsonFacetResult
                {
                    Facets = new Dictionary<string, JsonFacet>()
                };
            foreach (var prop in facets.Children<JProperty>())
            {
                if (string.Equals(prop.Name, "count", StringComparison.OrdinalIgnoreCase))
                {
                    result.JsonFacet.Count = prop.ToObject<int>();
                }
                else
                {
                    var facet = ParseJsonFacetItem(prop);
                    result.JsonFacet.Facets.Add(prop.Name, facet);
                }
            }
        }
        
        /// <summary>
        /// Parses the facet queries.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns facet queries
        /// </returns>
        private static IDictionary<string, int> ParseFacetQueries(JToken response)
        {
            var facetQueries = response.SelectToken("facet_queries");
            return facetQueries != null && facetQueries.Any() ? facetQueries.Children().Cast<JProperty>().ToDictionary(prop => prop.Name, prop => prop.Value.ToObject<int>()) : new Dictionary<string, int>();
        }

        /// <summary>
        /// Parses the facet fields.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns facet fields
        /// </returns>
        private static IDictionary<string, ICollection<KeyValuePair<string, int>>> ParseFacetFields(JToken response)
        {
            var facets = new Dictionary<string, ICollection<KeyValuePair<string, int>>>();
            var facetFields = response.SelectToken("facet_fields");
            if (facetFields != null && facetFields.Any())
            {
                foreach (var prop in facetFields.Children<JProperty>())
                {
                    var fieldName = ParseFacetFieldName(prop.Name);
                    var items = prop.Value.ToObject<List<List<string>>>().Select(item => new KeyValuePair<string, int>(item[0], Convert.ToInt32(item[1], CultureInfo.InvariantCulture))).ToList();
                    if (facets.ContainsKey(fieldName))
                    {
                        ((List<KeyValuePair<string, int>>)facets[fieldName]).AddRange(items);
                    }
                    else
                    {
                        facets.Add(fieldName, items);
                    }
                }
            }
            return facets;
        }

        /// <summary>
        /// Parses the facet ranges.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns facet ranges
        /// </returns>
        private static IDictionary<string, ICollection<KeyValuePair<string, int>>> ParseFacetRanges(JToken response)
        {
            var facets = new Dictionary<string, ICollection<KeyValuePair<string, int>>>();
            var facetRanges = response.SelectToken("facet_ranges");
            if (facetRanges != null && facetRanges.Any())
            {
                foreach (var prop in facetRanges.Children<JProperty>())
                {
                    var fieldName = prop.Name;
                    var counts = prop.Value.SelectToken("counts");
                    if (counts != null && counts.Any())
                    {
                        var items = counts.ToObject<List<List<string>>>().Select(item => new KeyValuePair<string, int>(item[0], Convert.ToInt32(item[1], CultureInfo.InvariantCulture))).ToList();
                        facets.Add(fieldName, items);
                    }
                }
            }
            return facets;
        }

        /// <summary>
        /// Parses the name of the facet field.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>Returns facet name</returns>
        private static string ParseFacetFieldName(string name)
        {
            var data = name.Split('|');
            return name.StartsWith(SolrFacetFieldSerializer.FacetFieldPrefix + "|", StringComparison.OrdinalIgnoreCase) ? data[data.Length - 1] : name;
        }

        /// <summary>
        /// Parses the facet pivots.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns facet pivots
        /// </returns>
        private IDictionary<string, IList<Pivot>> ParseFacetPivots(JToken response)
        {
            var facets = new Dictionary<string, IList<Pivot>>();
            var facetPivots = response.SelectToken("facet_pivot");
            if (facetPivots != null && facetPivots.Any())
            {
                
                foreach (var prop in facetPivots.Children<JProperty>())
                {
                    List<Pivot> pivots = GetChildPivots(prop.Value);
                    facets.Add(prop.Name, pivots);
                }
            }
            return facets;
        }

        /// <summary>
        /// Gets the child pivots.
        /// </summary>
        /// <param name="pivotItem">The pivot item.</param>
        /// <returns>
        /// Returns child pivots
        /// </returns>
        private List<Pivot> GetChildPivots(JToken pivotItem)
        {
            var pivots = new List<Pivot>();
            foreach (var child in pivotItem.Children())
            {
                var pivotData = new Pivot
                    {
                        Field = child.Value<string>("field"),
                        Value = child.Value<string>("value"),
                        Count = child.Value<int>("count")
                    };
                var childPivots = child.SelectToken("pivot");
                if (childPivots != null)
                {
                    pivotData.HasChildPivots = true;
                    pivotData.ChildPivots = GetChildPivots(childPivots);
                }
                pivots.Add(pivotData);
            }
            return pivots;
        }

        /// <summary>
        /// Parses the json facet item.
        /// </summary>
        /// <param name="prop">The property.</param>
        /// <returns>
        /// Returns json facet
        /// </returns>
        private JsonFacet ParseJsonFacetItem(JProperty prop)
        {
            var facet = new JsonFacet();
            if (prop.Value.HasValues)
            {
                var numBuckets = prop.Value.SelectToken("numBuckets");
                if (numBuckets != null)
                {
                    facet.NumberOfBuckets = numBuckets.ToObject<int>();
                }
                var allBuckets = prop.Value.SelectToken("allBuckets");
                if (allBuckets != null)
                {
                    facet.AllBuckets = allBuckets.Value<int>("count");
                }
                var count = prop.Value.SelectToken("count");
                if (count != null)
                {
                    facet.Count = count.ToObject<int>();
                }
                facet.Buckets = ParseJsonFacetBuckets(prop.Value);
                facet.Missing = ParseMissingJsonFacet(prop.Value);
            }
            else
            {
                facet.HasSingleValue = true;
                facet.Value = prop.ToObject<double>();
            }
            return facet;
        }

        /// <summary>
        /// Parses the json facet buckets.
        /// </summary>
        /// <param name="subFacet">The sub facet.</param>
        /// <returns>
        /// Returns json facet buckets
        /// </returns>
        private List<JsonFacetBucket> ParseJsonFacetBuckets(JToken subFacet)
        {
            var buckets = new List<JsonFacetBucket>();
            var bucketItems = subFacet.SelectToken("buckets");
            if (bucketItems == null) return buckets;
            foreach (var child in bucketItems.Children())
            {
                var bucket = new JsonFacetBucket();
                foreach (var prop in child.Children<JProperty>())
                {
                    if (string.Equals(prop.Name, "count", StringComparison.OrdinalIgnoreCase))
                    {
                        bucket.Count = prop.ToObject<int>();
                    }
                    else if (string.Equals(prop.Name, "val", StringComparison.OrdinalIgnoreCase))
                    {
                        bucket.Value = prop.ToObject<string>();
                    }
                    else
                    {
                        if (!bucket.HasSubFacets)
                        {
                            bucket.HasSubFacets = true;
                            bucket.SubFacets = new Dictionary<string, JsonFacet>();
                        }
                        var facet = ParseJsonFacetItem(prop);
                        bucket.SubFacets.Add(prop.Name, facet);
                    }
                }
                buckets.Add(bucket);
            }
            return buckets;
        }

        /// <summary>
        /// Parses the missing json facet.
        /// </summary>
        /// <param name="subFacet">The sub facet.</param>
        /// <returns>
        /// Returns Json facet bucket
        /// </returns>
        private JsonFacetBucket ParseMissingJsonFacet(JToken subFacet)
        {
            JsonFacetBucket missing = null;
            var item = subFacet.SelectToken("missing");
            if (item != null)
            {
                missing = new JsonFacetBucket();
                foreach (var prop in item.Children<JProperty>())
                {
                    if (string.Equals(prop.Name, "count", StringComparison.OrdinalIgnoreCase))
                    {
                        missing.Count = prop.ToObject<int>();
                    }
                    else if (string.Equals(prop.Name, "val", StringComparison.OrdinalIgnoreCase))
                    {
                        missing.Value = prop.ToObject<string>();
                    }
                    else
                    {
                        if (!missing.HasSubFacets)
                        {
                            missing.HasSubFacets = true;
                            missing.SubFacets = new Dictionary<string, JsonFacet>();
                        }
                        var facet = ParseJsonFacetItem(prop);
                        missing.SubFacets.Add(prop.Name, facet);
                    }
                }
            }
            return missing;
        }

        #endregion

    }
}
