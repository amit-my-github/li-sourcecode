namespace AlertsPowerFilterAnalyzer.Alerts
{
    /// <summary>
    /// Alert search information class
    /// </summary>
    public class AlertSearchInformation
    {
        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the is boolean wildcard.
        /// </summary>
        /// <value>
        /// The is boolean wildcard.
        /// </value>
        public string IsBooleanWildcard { get; set; }

        /// <summary>
        /// Gets or sets the is exclude thesaurus.
        /// </summary>
        /// <value>
        /// The is exclude thesaurus.
        /// </value>
        public string IsExcludeThesaurus { get; set; }
    }
}