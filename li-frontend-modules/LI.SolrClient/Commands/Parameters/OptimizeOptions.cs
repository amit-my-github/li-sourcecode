namespace LI.SolrClient.Commands.Parameters
{
    /// <summary>
    /// Optimize options class
    /// </summary>
    public class OptimizeOptions : IndexingOptions
    {
        #region Properties

        /// <summary>
        /// Optimizes down to at most this number of segments. Default is 1
        /// </summary>
        public int? MaxSegments { get; set; }

        #endregion
    }
}
