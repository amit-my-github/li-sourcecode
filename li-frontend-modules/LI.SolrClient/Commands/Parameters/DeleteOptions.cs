namespace LI.SolrClient.Commands.Parameters
{
    /// <summary>
    /// Delete options class
    /// </summary>
    public class DeleteOptions
    {
        #region Properties

        /// <summary>
        /// Gets or sets the time period (in milliseconds) within which the document will be committed to the index.
        /// </summary>
        /// <value>The time period (in milliseconds) within which the document will be committed to the index.</value>
        public int? CommitWithin { get; set; }

        #endregion
    }
}
