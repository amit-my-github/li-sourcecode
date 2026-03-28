namespace LI.SolrClient.Results
{
    /// <summary>
    /// Response header class
    /// </summary>
    public class ResponseHeader
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status. Result status 0 is OK.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public int Status { get; set; }

        /// <summary>
        /// Gets or sets the query time. Time taken by solr to execute query.
        /// </summary>
        /// <value>
        /// The query time.
        /// </value>
        public int QueryTime { get; set; }

        /// <summary>
        /// Gets or sets the raw output.
        /// </summary>
        /// <value>
        /// The raw output.
        /// </value>
        public string RawOutput { get; set; }

        #endregion
    }
}
