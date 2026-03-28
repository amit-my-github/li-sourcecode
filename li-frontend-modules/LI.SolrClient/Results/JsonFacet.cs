using System.Collections.Generic;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Json facet class
    /// </summary>
    public class JsonFacet
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JsonFacet"/> class.
        /// </summary>
        public JsonFacet()
        {
            HasSingleValue = false;
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance has single value.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance has single value; otherwise, <c>false</c>.
        /// </value>
        public bool HasSingleValue { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public double? Value { get; set; }

        /// <summary>
        /// Gets or sets the number of buckets.
        /// </summary>
        /// <value>
        /// The number of buckets.
        /// </value>
        public int? NumberOfBuckets { get; set; }

        /// <summary>
        /// Gets or sets all buckets.
        /// </summary>
        /// <value>
        /// All buckets.
        /// </value>
        public int? AllBuckets { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int? Count { get; set; }

        /// <summary>
        /// Gets or sets the buckets.
        /// </summary>
        /// <value>
        /// The buckets.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public IList<JsonFacetBucket> Buckets { get; set; }

        /// <summary>
        /// Gets or sets the missing.
        /// </summary>
        /// <value>
        /// The missing.
        /// </value>
        public JsonFacetBucket Missing { get; set; }

        #endregion
    }
}
