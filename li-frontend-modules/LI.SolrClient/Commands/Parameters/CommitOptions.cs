namespace LI.SolrClient.Commands.Parameters
{
    /// <summary>
    /// Commit options class
    /// </summary>
    public class CommitOptions : IndexingOptions
    {
        #region Properties

        /// <summary>
        /// Merge segments with deletes away. Default is false
        /// </summary>
        public bool? ExpungeDeletes { get; set; }

        #endregion
    }
}
