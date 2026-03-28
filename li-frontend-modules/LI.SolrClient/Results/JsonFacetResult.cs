using System.Collections.Generic;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Json facet result class
    /// </summary>
    public class JsonFacetResult
    {
        #region Properties

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the facets.
        /// </summary>
        /// <value>
        /// The facets.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public Dictionary<string, JsonFacet> Facets { get; set; }

        #endregion
    }
}
