using LI.SolrClient.Schema;
using Newtonsoft.Json.Linq;
using System.Linq;

namespace LI.SolrClient.Results.JsonParser
{
    /// <summary>
    /// Expanded response parser class
    /// </summary>
    public class ExpandedResponseParser : ISolrResponseParser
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
                var responseData = response.SelectToken("expanded");
                if (responseData == null)
                    return;

                var expandedResults = (from JProperty prop in responseData.Children() select GetExpandedResult(prop, schema)).ToList();
                result.ExpandedResults = expandedResults;
            }
        }

        /// <summary>
        /// Gets the expanded result.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="schema">The schema.</param>
        /// <returns>
        /// Returns Expanded result
        /// </returns>
        private static ExpandedResult GetExpandedResult(JProperty response, SolrSchema schema)
        {
            var expandedResult = new ExpandedResult
                {
                    Name = response.Name,
                    NumberFound = response.Value.Value<int>("numFound"),
                    Documents = ResultsResponseParser.ParseDocuments(response.Value, schema)
                };
            return expandedResult;
        }

        #endregion
    }
}
