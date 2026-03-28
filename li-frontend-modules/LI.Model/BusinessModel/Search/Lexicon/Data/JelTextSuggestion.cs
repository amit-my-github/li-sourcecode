namespace LI.Model.BusinessModel.Search.Lexicon.Data
{
    /// <summary>
    /// Jel text suggestion class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    public class JelTextSuggestion
    {
        #region Properties 

        /// <summary>
        /// Gets or sets the dictionary.
        /// </summary>
        /// <value>
        /// The dictionary.
        /// </value>
        public string Dictionary { get; set; }

        /// <summary>
        /// Gets or sets the meaning.
        /// </summary>
        /// <value>
        /// The meaning.
        /// </value>
        public string Meaning { get; set; }

        /// <summary>
        /// Gets or sets the deep link.
        /// </summary>
        /// <value>
        /// The deep link.
        /// </value>
        public string DeepLink { get; set; }

        /// <summary>
        /// Gets or sets the term.
        /// </summary>
        /// <value>
        /// The term.
        /// </value>
        public string Term { get; set; }

        #endregion
    }
}