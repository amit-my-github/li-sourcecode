using LI.SolrClient.Schema;
using Newtonsoft.Json.Linq;

namespace LI.SolrClient.Results.JsonParser
{
    /// <summary>
    /// Default response parser class
    /// </summary>
    public class DefaultResponseParser : ISolrResponseParser
    {
        #region Member variables

        /// <summary>
        /// The parser
        /// </summary>
        private readonly AggregateResponseParser _parser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultResponseParser"/> class.
        /// </summary>
        public DefaultResponseParser()
        {
            _parser = new AggregateResponseParser(new ISolrResponseParser[]
            {
                new HeaderResponseParser(),
                new ResultsResponseParser(),
                new GroupedResponseParser(),
                new ExpandedResponseParser(),
                new FacetsResponseParser(),
                new SpellcheckResponseParser(),
                new DebugResponseParser(),
                new ExtendedResponseParser(),
                new HighlightedDocumentResponseParser(),
                new MoreLikeThisResponseParser()
            });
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
            _parser.Parse(response, schema, result);
        }

        #endregion

    }
}
