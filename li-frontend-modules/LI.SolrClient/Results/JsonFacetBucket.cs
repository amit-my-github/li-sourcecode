using System.Collections.Generic;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Json facet bucket class
    /// </summary>
    public class JsonFacetBucket
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JsonFacetBucket"/> class.
        /// </summary>
        public JsonFacetBucket()
        {
            HasSubFacets = false;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the sub facets.
        /// </summary>
        /// <value>
        /// The sub facets.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public Dictionary<string, JsonFacet> SubFacets { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has sub facets.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance has sub facets; otherwise, <c>false</c>.
        /// </value>
        public bool HasSubFacets { get; set; }

        #endregion
    }
}
