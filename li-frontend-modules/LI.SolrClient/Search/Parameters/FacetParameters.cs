using LI.SolrClient.Search.Facet;
using System.Collections.Generic;

namespace LI.SolrClient.Search.Parameters
{
    /// <summary>
    /// Facet parameters class
    /// </summary>
    public class FacetParameters
    {
        #region Properties

        /// <summary>
        /// Gets or sets the facets.
        /// </summary>
        /// <value>
        /// The facets.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<ISolrFacet> Facets { get; set; }

        /// <summary>
        /// Limits the terms used for faceting to those that begin with the specified prefix (solr querystring=facet.prefix).
        /// </summary>
        /// <value>
        /// The prefix.
        /// </value>
        public string Prefix { get; set; }

        /// <summary>
        /// Controls how faceted results are sorted. Set "count" to sort the constraints by count (highest count first) or 
        /// set "index" to return the constraints sorted in their index order (lexicographic by indexed term). (solr querystring=facet.sort) 
        /// </summary>
        /// <value>
        /// The sort.
        /// </value>
        public string Sort { get; set; }

        /// <summary>
        /// This param indicates the maximum number of constraint counts that should be returned for the facet fields. A negative value means unlimited. (solr querystring=facet.limit) 
        /// </summary>
        /// <value>
        /// The limit.
        /// </value>
        public int? Limit { get; set; }

        /// <summary>
        /// This param indicates an offset into the list of constraints to allow paging. (solr querystring=facet.offset) 
        /// </summary>
        /// <value>
        /// The offset.
        /// </value>
        public int? Offset { get; set; }

        /// <summary>
        /// This param indicates the minimum counts for facet fields should be included in the response. (solr querystring=facet.mincount)
        /// </summary>
        /// <value>
        /// The minimum count.
        /// </value>
        public int? MinCount { get; set; }

        #endregion
    }
}
