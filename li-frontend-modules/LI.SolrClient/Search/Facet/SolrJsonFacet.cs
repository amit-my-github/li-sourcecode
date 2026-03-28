using LI.SolrClient.Search.Parameters;

namespace LI.SolrClient.Search.Facet
{
    /// <summary>
    /// Solr json facet class Ref: http://yonik.com/json-facet-api/ 
    /// </summary>
    public class SolrJsonFacet : ISolrFacet
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrJsonFacet" /> class.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="facetType">Type of the facet.</param>
        public SolrJsonFacet(string key, JsonFacetType facetType)
        {
            Key = key;
            FacetType = facetType;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the key.
        /// </summary>
        /// <value>
        /// The key.
        /// </value>
        public string Key { get; private set; }

        /// <summary>
        /// Gets the type of the facet.
        /// </summary>
        /// <value>
        /// The type of the facet.
        /// </value>
        public JsonFacetType FacetType { get; private set; }

        /// <summary>
        /// Gets or sets the terms facet parameters.
        /// </summary>
        /// <value>
        /// The terms facet parameters.
        /// </value>
        public JsonTermsFacetParameters TermsFacetParameters { get; set; }

        /// <summary>
        /// Gets or sets the query facet parameters.
        /// </summary>
        /// <value>
        /// The query facet parameters.
        /// </value>
        public JsonQueryFacetParameters QueryFacetParameters { get; set; }

        /// <summary>
        /// Gets or sets the range facet parameters.
        /// </summary>
        /// <value>
        /// The range facet parameters.
        /// </value>
        public JsonRangeFacetParameters RangeFacetParameters { get; set; }

        /// <summary>
        /// Gets or sets the solr function.
        /// </summary>
        /// <value>
        /// The solr function.
        /// </value>
        public string SolrFunction { get; set; }

        /// <summary>
        /// Gets or sets the sub facet.
        /// </summary>
        /// <value>
        /// The sub facet.
        /// </value>
        public SolrJsonFacet SubFacet { get; set; }

        #endregion
    }
}
