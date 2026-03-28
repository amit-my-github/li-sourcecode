namespace LI.SolrClient.Search.Parameters
{
    /// <summary>
    /// Json terms facet parameters class
    /// </summary>
    public class JsonTermsFacetParameters
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="JsonTermsFacetParameters"/> class.
        /// </summary>
        /// <param name="field">The field.</param>
        public JsonTermsFacetParameters(string field)
        {
            Field = field;
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets or sets the field.
        /// </summary>
        /// <value>
        /// The field.
        /// </value>
        public string Field { get; private set; }
        
        /// <summary>
        /// This param limits the number of buckets returned. Defaults to 10.
        /// </summary>
        /// <value>
        /// The limit.
        /// </value>
        public int? Limit { get; set; }

        /// <summary>
        /// This param used for paging, this skips the first N buckets. Defaults to 0.
        /// </summary>
        /// <value>
        /// The offset.
        /// </value>
        public int? Offset { get; set; }

        /// <summary>
        /// This param indicates the minimum counts for buckets should be included in the response.  Defaults to 1.
        /// </summary>
        /// <value>
        /// The minimum count.
        /// </value>
        public int? MinCount { get; set; }

        /// <summary>
        /// Specifies how to sort the buckets produced. “count” specifies document count, “index” sorts by the index (natural) order of the bucket value. One can also sort by any facet function / statistic that occurs in the bucket. The default is “count desc”.
        /// </summary>
        /// <value>
        /// The sort.
        /// </value>
        public string SortBy { get; set; }

        /// <summary>
        /// Gets or sets the sorting direction.
        /// </summary>
        /// <value>
        /// The sorting direction.
        /// </value>
        public SortingDirection SortingDirection { get; set; }

        /// <summary>
        /// A boolean that specifies if a special “missing” bucket should be returned that is defined by documents without a value in the field. Defaults to false.
        /// </summary>
        /// <value>
        /// The missing.
        /// </value>
        public bool? Missing { get; set; }

        /// <summary>
        /// If true, adds “numBuckets” to the response, an integer representing the number of buckets for the facet (as opposed to the number of buckets returned). Defaults to false.
        /// </summary>
        /// <value>
        /// The number buckets.
        /// </value>
        public bool? NumberBuckets { get; set; }

        /// <summary>
        /// If true, adds an “allBuckets” bucket to the response, representing the union of all of the buckets. For multi-valued fields, this is different than a bucket for all of the documents in the domain since a single document can belong to multiple buckets. Defaults to false.
        /// </summary>
        /// <value>
        /// The all buckets.
        /// </value>
        public bool? AllBuckets { get; set; }

        /// <summary>
        /// Only produce buckets for terms starting with the specified prefix
        /// </summary>
        /// <value>
        /// The prefix.
        /// </value>
        public string Prefix { get; set; }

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
