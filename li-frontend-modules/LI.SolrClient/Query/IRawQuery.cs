namespace LI.SolrClient.Query
{
    /// <summary>
    /// Interface for the raw query.
    /// </summary>
    public interface IRawQuery : ISolrQuery
    {
        #region Properties

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        string Query { get; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="IRawQuery"/> is quoted.
        /// </summary>
        /// <value>
        ///   <c>true</c> if quoted; otherwise, <c>false</c>.
        /// </value>
        bool Quoted { get; set; }

        #endregion
    }
}
