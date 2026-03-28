using LI.SolrClient.Results;

namespace LI.BusinessLayer.Search.Profile
{
    /// <summary>
    /// Extended query term class
    /// </summary>
    public class ExtendedQueryTerm
    {
        /// <summary>
        /// Gets or sets the query terms.
        /// </summary>
        /// <value>
        /// The query terms.
        /// </value>
        public QueryTerm QueryTerms { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is mapped.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is mapped; otherwise, <c>false</c>.
        /// </value>
        public bool IsMapped { get; set; }
    }
}
