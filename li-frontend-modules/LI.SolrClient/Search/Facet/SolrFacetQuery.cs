using LI.SolrClient.Query;
using System.Collections.Generic;

namespace LI.SolrClient.Search.Facet
{
    /// <summary>
    /// Solr facet query class
    /// </summary>
    public class SolrFacetQuery : ISolrFacet
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrFacetQuery"/> class.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="key">The key.</param>
        public SolrFacetQuery(ISolrQuery query, string key)
        {
            Query = query;
            Key = key;
            ExcludedTags = new List<string>();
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
        /// Gets the key.
        /// </summary>
        /// <value>
        /// The key.
        /// </value>
        public string Key { get; private set; }

        /// <summary>
        /// Gets the excluded tags.
        /// </summary>
        /// <value>
        /// The excluded tags.
        /// </value>
        public ICollection<string> ExcludedTags { get; private set; }

        #endregion
    }
}
