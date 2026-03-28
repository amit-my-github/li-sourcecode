using LI.SolrClient.Schema;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace LI.SolrClient.Results.JsonParser
{
    /// <summary>
    /// Aggregate response parser class
    /// </summary>
    public class AggregateResponseParser : ISolrResponseParser
    {
        #region Member variables

        /// <summary>
        /// The _parsers
        /// </summary>
        private readonly IEnumerable<ISolrResponseParser> _parsers;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AggregateResponseParser"/> class.
        /// </summary>
        /// <param name="parsers">The parsers.</param>
        public AggregateResponseParser(IEnumerable<ISolrResponseParser> parsers)
        {
            _parsers = parsers;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified response.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="schema">The schema.</param>
        /// <param name="result">The result.</param>
        public void Parse(JObject response, SolrSchema schema, SolrResult result)
        {
            foreach (var p in _parsers)
                p.Parse(response, schema, result);
        }

        #endregion

    }
}
