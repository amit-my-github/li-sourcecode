namespace LI.SolrClient.Results
{
    /// <summary>
    /// Automatic filter class
    /// </summary>
    public class AutoFilter
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the filter.
        /// </summary>
        /// <value>
        /// The filter.
        /// </value>
        public string Filter { get; set; }

        /// <summary>
        /// Gets or sets the occur.
        /// </summary>
        /// <value>
        /// The occur.
        /// </value>
        public string Occur { get; set; }

        #endregion
    }
}
