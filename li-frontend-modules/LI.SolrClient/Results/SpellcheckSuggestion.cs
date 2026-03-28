using System.Collections.Generic;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Spellcheck suggestion class
    /// </summary>
    public class SpellcheckSuggestion
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SpellcheckSuggestion"/> class.
        /// </summary>
        public SpellcheckSuggestion()
        {
            Suggestions = new List<Suggestion>();
        }

        #endregion
        
        #region Properties

        /// <summary>
        /// Gets or sets the query term.
        /// </summary>
        /// <value>
        /// The query term.
        /// </value>
        public string QueryTerm { get; set; }

        /// <summary>
        /// Result count for original term
        /// </summary>
        /// <value>
        /// The number found.
        /// </value>
        public int NumberFound { get; set; }

        /// <summary>
        /// Start offset
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        /// <summary>
        /// End offset
        /// </summary>
        /// <value>
        /// The end offset.
        /// </value>
        public int EndOffset { get; set; }

        /// <summary>
        /// Gets or sets the frequency.
        /// </summary>
        /// <value>
        /// The frequency.
        /// </value>
        public int? Frequency { get; set; }

        /// <summary>
        /// Spelling suggestions
        /// </summary>
        /// <value>
        /// The suggestions.
        /// </value>
        public ICollection<Suggestion> Suggestions { get; private set; }

        #endregion
    }
}
