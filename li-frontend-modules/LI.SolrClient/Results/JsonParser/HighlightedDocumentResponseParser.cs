using LI.SolrClient.Schema;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;

namespace LI.SolrClient.Results.JsonParser
{
    /// <summary>
    /// Highlighted document response parser class
    /// </summary>
    public class HighlightedDocumentResponseParser : ISolrResponseParser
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
                var highlightingData = response.SelectToken("highlighting");
                if (highlightingData == null)
                    return;

                var highlightedDocuments = (from JProperty prop in highlightingData.Children() select GetHighlightedDocument(prop)).ToList();
                result.HighlightedDocuments = highlightedDocuments;
            }
        }

        /// <summary>
        /// Gets the highlighted document.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns Highlighted document
        /// </returns>
        private static HighlightedDocument GetHighlightedDocument(JProperty response)
        {
            var highlightedDocument = new HighlightedDocument
            {
                Id = response.Name,
                Fields = new Dictionary<string, ICollection<string>>()
            };
            foreach (var prop in response.Value.Children<JProperty>())
            {
                highlightedDocument.Fields.Add(prop.Name, prop.Value.ToObject<string[]>());
            }
            return highlightedDocument;
        }

        #endregion
    }
}
