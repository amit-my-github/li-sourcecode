using System.Collections.Generic;

namespace LI.SolrClient.Search.Facet
{
    /// <summary>
    /// Solr facet field class
    /// </summary>
    public class SolrFacetField : ISolrFacet
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrFacetField"/> class.
        /// </summary>
        /// <param name="field">The field.</param>
        public SolrFacetField(string field)
        {
            Field = field;
            ExcludedTags = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the field.
        /// </summary>
        /// <value>
        /// The field.
        /// </value>
        public string Field { get; private set; }

        /// <summary>
        /// Limits the terms on which to facet to those starting with the given string prefix.
        /// </summary>
        /// <value>
        /// The prefix.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public IList<string> Prefix { get; set; }

        /// <summary>
        /// Controls how faceted results are sorted. Set "count" to sort the constraints by count (highest count first) or 
        /// set "index" to return the constraints sorted in their index order (lexicographic by indexed term).
        /// </summary>
        /// <value>
        /// The sort.
        /// </value>
        public string Sort { get; set; }

        /// <summary>
        /// This param indicates the maximum number of constraint counts that should be returned for the facet fields. A negative value means unlimited.
        /// </summary>
        /// <value>
        /// The limit.
        /// </value>
        public int? Limit { get; set; }

        /// <summary>
        /// This param indicates an offset into the list of constraints to allow paging.
        /// </summary>
        /// <value>
        /// The offset.
        /// </value>
        public int? Offset { get; set; }

        /// <summary>
        /// This param indicates the minimum counts for facet fields should be included in the response.
        /// </summary>
        /// <value>
        /// The minimum count.
        /// </value>
        public int? MinCount { get; set; }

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
