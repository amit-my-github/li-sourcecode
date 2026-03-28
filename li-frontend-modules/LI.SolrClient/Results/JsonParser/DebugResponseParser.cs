using LI.SolrClient.Schema;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace LI.SolrClient.Results.JsonParser
{
    /// <summary>
    /// Debug response parser class
    /// </summary>
    public class DebugResponseParser : ISolrResponseParser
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
                var responseData = response.SelectToken("debug");
                if (responseData == null)
                    return;
                var debugData = new DebugResult();
                foreach (var prop in responseData.Children<JProperty>())
                {
                    switch (prop.Name.ToUpperInvariant())
                    {
                        case "RAWQUERYSTRING":
                            debugData.RawQueryString = prop.Value.ToObject<string>();
                            break;
                        case "QUERYSTRING":
                            debugData.QueryString = prop.Value.ToObject<string>();
                            break;
                        case "PARSEDQUERY":
                            debugData.ParsedQuery = prop.Value.ToObject<string>();
                            break;
                        case "PARSEDQUERY_TOSTRING":
                            debugData.ParsedStringQuery = prop.Value.ToObject<string>();
                            break;
                        case "FILTER_QUERIES":
                            ((List<string>)debugData.FilterQueries).AddRange(prop.Value.ToObject<string[]>());
                            break;
                        case "PARSED_FILTER_QUERIES":
                            ((List<string>)debugData.ParsedFilterQueries).AddRange(prop.Value.ToObject<string[]>());
                            break;
                    }
                }
                result.Debug = debugData;
            }
        }

        #endregion
    }
}
