namespace LI.SolrClient.Search.Parameters
{
    /// <summary>
    /// Spellcheck parameters class
    /// </summary>
    public class SpellcheckParameters
    {
        #region Properties

        /// <summary>
        /// The query to spellcheck
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public string Query { get; set; }

        /// <summary>
        /// Create the dictionary for use by the SolrSpellChecker.
        /// </summary>
        /// <value>
        /// The build.
        /// </value>
        public bool? Build { get; set; }

        /// <summary>
        /// Reload the spell checker.
        /// </summary>
        /// <value>
        /// The reload.
        /// </value>
        public bool? Reload { get; set; }

        /// <summary>
        /// The maximum number of suggestions to return.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int? Count { get; set; }

        /// <summary>
        /// A collation is the original query string with the best suggestions for each term replaced in it. 
        /// If spellcheck.collate is true, Solr will take the best suggestion for each token (if it exists) and construct a new query from the suggestions.
        /// </summary>
        /// <value>
        /// The collate.
        /// </value>
        public bool? Collate { get; set; }

        /// <summary>
        /// he name of the spellchecker to use. This defaults to "default".
        /// </summary>
        /// <value>
        /// The dictionary.
        /// </value>
        public string Dictionary { get; set; }

        /// <summary>
        /// Only return suggestions that result in more hits for the query than the existing query.
        /// </summary>
        /// <value>
        /// The only more popular.
        /// </value>
        public bool? OnlyMorePopular { get; set; }

        /// <summary>
        /// Provide additional information about the suggestion, such as the frequency in the index.
        /// </summary>
        /// <value>
        /// The extended results.
        /// </value>
        public bool? ExtendedResults { get; set; }

        /// <summary>
        /// The maximum number of collations to return. Default=1.
        /// </summary>
        /// <value>
        /// The maximum collations.
        /// </value>
        public int? MaxCollations { get; set; }

        #endregion
    }
}
