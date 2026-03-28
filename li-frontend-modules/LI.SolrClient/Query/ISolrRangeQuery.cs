namespace LI.SolrClient.Query
{
    /// <summary>
    /// Interface for the i solr range query.
    /// </summary>
    public interface ISolrRangeQuery : ISolrQuery
    {
        /// <summary>
        /// Gets the name of the field.
        /// </summary>
        /// <value>
        /// The name of the field.
        /// </value>
        string FieldName { get; }

        /// <summary>
        /// Gets from.
        /// </summary>
        /// <value>
        /// From.
        /// </value>
        object From { get; }

        /// <summary>
        /// Gets to.
        /// </summary>
        /// <value>
        /// To.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "To")]
        object To { get; }

        /// <summary>
        /// Is lower bound <see cref="From"/> inclusive.  ONLY available in Solr 4.0+
        /// </summary>
        bool InclusiveFrom { get; }

        /// <summary>
        /// Is upper bound <see cref="To"/> inclusive.  ONLY available in Solr 4.0+
        /// </summary>
        bool InclusiveTo { get; }
    }
}
