using System.Collections.Generic;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Solr result class
    /// </summary>
    public class SolrResult
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrResult"/> class.
        /// </summary>
        public SolrResult()
        {
            InterestingTerms = new List<InterestingTerm>();
        }

        #endregion
        
        #region Properties

        /// <summary>
        /// Gets or sets the header.
        /// </summary>
        /// <value>
        /// The header.
        /// </value>
        public ResponseHeader Header { get; set; }

        /// <summary>
        /// Total documents found
        /// </summary>
        /// <value>
        /// The number found.
        /// </value>
        public int NumberFound { get; set; }

        /// <summary>
        /// Gets or sets the duration of the request.
        /// </summary>
        /// <value>
        /// The duration of the request.
        /// </value>
        public long RequestDuration { get; set; }

        /// <summary>
        /// Max score in these results
        /// </summary>
        /// <value>
        /// The maximum score.
        /// </value>
        public double? MaxScore { get; set; }

        /// <summary>
        /// Gets or sets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public IList<SolrDocument> Documents { get; set; }

        /// <summary>
        /// Gets or sets the grouped results.
        /// </summary>
        /// <value>
        /// The grouped results.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public IDictionary<string, GroupedResult> GroupedResults { set; get; }

        /// <summary>
        /// Gets or sets the expanded results.
        /// </summary>
        /// <value>
        /// The expanded results.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public IList<ExpandedResult> ExpandedResults { get; set; }

        /// <summary>
        /// Facet query results
        /// </summary>
        /// <value>
        /// The facet queries.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public IDictionary<string, int> FacetQueries { get; set; }

        /// <summary>
        /// Facet field results
        /// </summary>
        /// <value>
        /// The facet fields.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public IDictionary<string, ICollection<KeyValuePair<string, int>>> FacetFields { get; set; }

        /// <summary>
        /// Gets the facet ranges.
        /// </summary>
        /// <value>
        /// The facet ranges.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public IDictionary<string, ICollection<KeyValuePair<string, int>>> FacetRanges { get; set; }

        /// <summary>
        /// Facet pivot results
        /// </summary>
        /// <value>
        /// The facet pivots.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public IDictionary<string, IList<Pivot>> FacetPivots { get; set; }

        /// <summary>
        /// Gets or sets the json facet.
        /// </summary>
        /// <value>
        /// The json facet.
        /// </value>
        public JsonFacetResult JsonFacet { get; set; }

        /// <summary>
        /// Gets or sets the debug.
        /// </summary>
        /// <value>
        /// The debug.
        /// </value>
        public DebugResult Debug { get; set; }

        /// <summary>
        /// Gets or sets the spellcheck.
        /// </summary>
        /// <value>
        /// The spellcheck.
        /// </value>
        public SpellcheckResult Spellcheck { get; set; }

        /// <summary>
        /// Gets or sets the highlighted documents.
        /// </summary>
        /// <value>
        /// The highlighted documents.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public IList<HighlightedDocument> HighlightedDocuments { get; set; }

        /// <summary>
        /// Gets or sets the extended result.
        /// </summary>
        /// <value>
        /// The extended result.
        /// </value>
        public ExtendedResult ExtendedResult { get; set; }

        /// <summary>
        /// Gets the interesting terms.
        /// </summary>
        /// <value>
        /// The interesting terms.
        /// </value>
        public IList<InterestingTerm> InterestingTerms { get; private set; }

        /// <summary>
        /// Gets or sets the more like this match.
        /// </summary>
        /// <value>
        /// The more like this match.
        /// </value>
        public MoreLikeThisMatchResult MoreLikeThisMatch { get; set; }

        #endregion
    }
}
