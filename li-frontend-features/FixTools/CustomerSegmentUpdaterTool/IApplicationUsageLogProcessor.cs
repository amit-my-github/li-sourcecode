namespace CustomerSegmentUpdaterTool
{
    /// <summary>
    /// Application Usage Log Processor Interface.
    /// </summary>
    public interface IApplicationUsageLogProcessor
    {
        #region Methods

        /// <summary>
        /// Processes the specified customer segment information.
        /// </summary>
        /// <param name="customerSegment">The customer segment information.</param>
        void Process(CustomerSegmentInfo customerSegment);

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