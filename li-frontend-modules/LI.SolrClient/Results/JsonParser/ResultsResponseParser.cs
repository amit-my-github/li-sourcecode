using LI.SolrClient.Schema;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.SolrClient.Results.JsonParser
{
    /// <summary>
    /// Results response parser class
    /// </summary>
    public class ResultsResponseParser : ISolrResponseParser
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
            if (response != null && result != null)
            {
                var responseData = response.SelectToken("response");
                if (responseData == null || !responseData.HasValues)
                    return;
                result.NumberFound = responseData.Value<int>("numFound");
                result.MaxScore = responseData.Value<double?>("maxScore");
                var documents = ParseDocuments(responseData, schema);
                if (documents != null && documents.Count > 0)
                {
                    result.Documents = documents;
                }
            }
        }

        /// <summary>
        /// Parses the documents.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="schema">The schema.</param>
        /// <returns>
        /// Returns documents
        /// </returns>
        public static IList<SolrDocument> ParseDocuments(JToken response, SolrSchema schema)
        {
            var documents = new List<SolrDocument>();
            if (response != null && schema != null)
            {
                var docs = response.SelectToken("docs");
                if (docs != null && docs.Any())
                {
                    foreach (var doc in docs)
                    {
                        var document = new SolrDocument();
                        foreach (var prop in doc.Children<JProperty>())
                        {
                            var solrField = schema.FindSolrFieldByName(prop.Name);
                            if (solrField == null) continue;
                            var docField = new DocumentField(prop.Name, GetValue(prop.Value, solrField.NativeType), solrField.NativeType)
                            {
                                IsRequired = solrField.IsRequired,
                                IsMultivalued = solrField.IsMultivalued,
                                IsUnique = string.Equals(prop.Name, schema.UniqueKey, StringComparison.Ordinal)
                            };
                            document.Fields.Add(docField);
                        }
                        documents.Add(document);
                    }
                }
            }
            return documents;
        }

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="nativeType">Type of the native.</param>
        /// <returns>
        /// Returns value
        /// </returns>
        private static object GetValue(JToken value, Type nativeType)
        {
            object data = value.ToObject(nativeType);
            if (nativeType == typeof (DateTime?))
            {
                return (DateTime?)((DateTime?)data).Value.ToLocalTime();
            }
            return data;
        }

        #endregion
    }
}
