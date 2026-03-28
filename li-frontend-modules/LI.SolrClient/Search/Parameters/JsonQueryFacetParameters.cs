using LI.SolrClient.Query;

namespace LI.SolrClient.Search.Parameters
{
    /// <summary>
    /// Json query facet parameters class
    /// </summary>
    public class JsonQueryFacetParameters
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JsonQueryFacetParameters"/> class.
        /// </summary>
        /// <param name="query">The query.</param>
        public JsonQueryFacetParameters(ISolrQuery query)
        {
            Query = query;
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
        /// Gets or sets the domain.
        /// </summary>
        /// <value>
        /// The domain.
        /// </value>
        public JsonFacetDomainParameters Domain { get; set; }

        #endregion
    }
}
