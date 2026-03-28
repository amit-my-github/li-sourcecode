using System.Collections.Generic;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Spellcheck result class
    /// </summary>
    public class SpellcheckResult
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SpellcheckResult"/> class.
        /// </summary>
        public SpellcheckResult()
        {
            Collations = new List<string>();
            SpellcheckSuggestions = new List<SpellcheckSuggestion>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the collations.
        /// </summary>
        /// <value>
        /// The collations.
        /// </value>
        public ICollection<string> Collations { get; private set; }

        /// <summary>
        /// Gets or sets the spellcheck suggestions.
        /// </summary>
        /// <value>
        /// The spell check suggestions.
        /// </value>
        public ICollection<SpellcheckSuggestion> SpellcheckSuggestions { get; private set; }

        #endregion
    }
}
