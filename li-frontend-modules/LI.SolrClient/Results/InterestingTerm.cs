namespace LI.SolrClient.Results
{
    /// <summary>
    /// Interesting term class
    /// </summary>
    public class InterestingTerm
    {
        #region Properties

        /// <summary>
        /// Gets or sets the term.
        /// </summary>
        /// <value>
        /// The term.
        /// </value>
        public string Term { get; set; }

        /// <summary>
        /// Gets or sets the boost.
        /// </summary>
        /// <value>
        /// The boost.
        /// </value>
        public double? Boost { get; set; }

        #endregion
    }
}
