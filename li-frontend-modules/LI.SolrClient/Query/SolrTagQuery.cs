using System.Collections.Generic;

namespace LI.SolrClient.Query
{
    /// <summary>
    /// Solr tag query class
    /// </summary>
    /// <seealso cref="ISolrQuery" />
    public class SolrTagQuery : ISolrQuery
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrTagQuery"/> class.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="tags">The tags.</param>
        public SolrTagQuery(ISolrQuery query, ICollection<string> tags)
        {
            Query = query;
            Tags = tags != null ? new List<string>(tags) : new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public ISolrQuery Query { get; private set; }

        /// <summary>
        /// Gets the local parameters.
        /// </summary>
        /// <value>
        /// The local parameters.
        /// </value>
        public ICollection<string> Tags { get; private set; }

        #endregion
    }
}
