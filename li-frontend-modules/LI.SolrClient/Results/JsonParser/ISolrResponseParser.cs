using LI.SolrClient.Schema;
using Newtonsoft.Json.Linq;

namespace LI.SolrClient.Results.JsonParser
{
    /// <summary>
    /// Interface for the solr response parser.
    /// </summary>
    public interface ISolrResponseParser
    {
        #region Methods

        /// <summary>
        /// Parses the specified response.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="schema">The schema.</param>
        /// <param name="result">The result.</param>
        void Parse(JObject response, SolrSchema schema, SolrResult result);

        #endregion
    }
}
