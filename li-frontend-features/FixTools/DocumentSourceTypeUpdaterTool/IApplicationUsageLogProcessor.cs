using DocumentSourceTypeUpdaterTool.Model;

namespace DocumentSourceTypeUpdaterTool
{
    /// <summary>
    /// Application Usage Log Processor Interface.
    /// </summary>
    public interface IApplicationUsageLogProcessor
    {
        #region Methods

        /// <summary>
        /// Processes the specified source details.
        /// </summary>
        /// <param name="sourceDetails">The source details.</param>
        void Process(SourceData sourceDetails);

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
