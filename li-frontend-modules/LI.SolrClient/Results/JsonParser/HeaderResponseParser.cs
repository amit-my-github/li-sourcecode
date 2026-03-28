using LI.SolrClient.Schema;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LI.SolrClient.Results.JsonParser
{
    /// <summary>
    /// Header response parser class
    /// </summary>
    public class HeaderResponseParser : ISolrResponseParser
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
                var header = Parse(response);
                if (header != null)
                {
                    result.Header = header;
                }
            }
        }

        private static ResponseHeader Parse(JObject response)
        {
            var responseHeader = response.SelectToken("responseHeader");
            if (responseHeader == null)
                return null;

            var header = new ResponseHeader
            {
                Status = responseHeader.Value<int>("status"),
                QueryTime = responseHeader.Value<int>("QTime"),
                RawOutput = responseHeader.ToString(Formatting.None)
            };
            return header;
        }

        #endregion
        
    }
}
