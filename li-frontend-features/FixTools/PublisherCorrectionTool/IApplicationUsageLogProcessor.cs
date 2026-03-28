namespace PublisherCorrectionTool
{
    /// <summary>
    /// Application Usage Log Processor Interface.
    /// </summary>
    public interface IApplicationUsageLogProcessor
    {
        #region Methods

        /// <summary>
        /// Processes the specified year.
        /// </summary>
        /// <param name="year">The year.</param>
        /// <param name="month">The month.</param>
        /// <param name="documentCounts">The document counts.</param>
        void Process(string year, string month, int documentCounts);

        /// <summary>
        /// Gets or sets a value indicating whether this instance is solr commit.
        /// </summary>
        /// <value>
        ///  true if this instance is solr commit otherwise false.
        /// </value>
        bool IsSolrCommit { get; set; }
        
        #endregion
    }
}