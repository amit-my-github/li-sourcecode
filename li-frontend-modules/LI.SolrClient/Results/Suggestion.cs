namespace LI.SolrClient.Results
{
    /// <summary>
    /// Suggestion class
    /// </summary>
    public class Suggestion
    {
        #region Properties

        /// <summary>
        /// Gets or sets the word.
        /// </summary>
        /// <value>
        /// The word.
        /// </value>
        public string Word { get; set; }

        /// <summary>
        /// Gets or sets the frequency.
        /// </summary>
        /// <value>
        /// The frequency.
        /// </value>
        public int? Frequency { get; set; }

        #endregion
    }
}
