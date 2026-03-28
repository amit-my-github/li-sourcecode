using LI.SolrClient.Results.JsonParser;
using LI.SolrClient.Schema;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.IO;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Json solr result parser class
    /// </summary>
    public class JsonSolrResultParser : ISolrResultParser
    {
        #region Member variables

        /// <summary>
        /// The solr response parser
        /// </summary>
        private readonly ISolrResponseParser _solrResponseParser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JsonSolrResultParser"/> class.
        /// </summary>
        /// <param name="solrResponseParser">The solr response parser.</param>
        public JsonSolrResultParser(ISolrResponseParser solrResponseParser)
        {
            _solrResponseParser = solrResponseParser;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified result string.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="schema">The schema.</param>
        /// <returns>
        /// Return solr result object
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public SolrResult Parse(string result, SolrSchema schema)
        {
            if (string.IsNullOrWhiteSpace(result) || schema == null)
            {
                return null;
            }
            JsonReader reader = new JsonTextReader(new StringReader(result))
            {
                DateParseHandling = DateParseHandling.None
            };
            var jsonObject = JObject.Load(reader);
            var solrResult = new SolrResult();
            _solrResponseParser.Parse(jsonObject, schema, solrResult);
            return solrResult;
        }

        #endregion

    }
}
