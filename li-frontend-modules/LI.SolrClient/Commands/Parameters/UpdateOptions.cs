namespace LI.SolrClient.Commands.Parameters
{
    /// <summary>
    /// Update options class
    /// </summary>
    public class UpdateOptions
    {
        #region Properties

        /// <summary>
        /// Gets or sets the document overwrite option. SOLR DEFAULT: true
        /// </summary>
        /// <value>If <c>true</c>, newer documents will replace previously added documents with the same uniqueKey.</value>
        public bool? Overwrite { get; set; }

        /// <summary>
        /// Gets or sets the time period (in milliseconds) within which the document will be committed to the index.
        /// </summary>
        /// <value>The time period (in milliseconds) within which the document will be committed to the index.</value>
        public int? CommitWithin { get; set; }
        
        /// <summary>
        /// Gets or sets the commit after update.
        /// </summary>
        /// <value>
        /// The commit after update.
        /// </value>
        public bool? CommitAfterUpdate { get; set; }

        /// <summary>
        /// Gets or sets the commit option. Only used when CommitAfterUpdate set to true
        /// </summary>
        /// <value>
        /// The commit option.
        /// </value>
        public CommitOptions CommitOption { get; set; }

        #endregion
    }
}
