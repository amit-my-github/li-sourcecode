namespace LI.SolrClient.Commands.Parameters
{
    /// <summary>
    /// Indexing options class
    /// </summary>
    public abstract class IndexingOptions
    {
        #region Properties

        /// <summary>
        /// Block until index changes are flushed to disk. Default is true
        /// </summary>
        public bool? WaitFlush { get; set; }

        /// <summary>
        /// Block until a new searcher is opened and registered as the main query searcher, making the changes visible. Default is true
        /// </summary>
        public bool? WaitSearcher { get; set; }

        /// <summary>
        /// Perform a soft commit - this will refresh the 'view' of the index in a more performant manner, but without "on-disk" guarantees. Default is false
        /// </summary>
        public bool? SoftCommit { get; set; }

        #endregion
    }
}
