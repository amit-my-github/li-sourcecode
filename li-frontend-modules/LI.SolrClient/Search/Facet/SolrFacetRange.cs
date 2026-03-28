using System.Collections.Generic;

namespace LI.SolrClient.Search.Facet
{
    /// <summary>
    /// Solr facet range class
    /// </summary>
    public class SolrFacetRange : ISolrFacet
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrFacetRange"/> class.
        /// </summary>
        /// <param name="field">The field.</param>
        /// <param name="start">The start.</param>
        /// <param name="end">The end.</param>
        public SolrFacetRange(string field, object start, object end)
        {
            Field = field;
            Start = start;
            End = end;
            ExcludedTags = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Parameter defines the field for which Solr should create range facets.
        /// </summary>
        /// <value>
        /// The field.
        /// </value>
        public string Field { get; private set; }

        /// <summary>
        /// Parameter specifies the lower bound of the ranges.
        /// </summary>
        /// <value>
        /// The start.
        /// </value>
        public object Start { get; private set; }

        /// <summary>
        /// Parameter specifies the upper bound of the ranges.
        /// </summary>
        /// <value>
        /// The end.
        /// </value>
        public object End { get; private set; }

        /// <summary>
        /// The span of each range expressed as a value to be added to the lower bound.
        /// </summary>
        /// <value>
        /// The gap.
        /// </value>
        public string Gap { get; set; }

        /// <summary>
        /// Parameter is a Boolean parameter that specifies how Solr should handle cases where the facet.range.gap does not divide evenly between facet.range.start and facet.range.end.
        /// </summary>
        /// <value>
        /// The hard end.
        /// </value>
        public bool? HardEnd { get; set; }

        /// <summary>
        /// By default, the ranges used to compute range faceting between facet.range.start and facet.range.end are inclusive of their lower bounds and exclusive of the upper bounds.
        /// The "before" range defined with the facet.range.other parameter is exclusive and the "after" range is inclusive.
        /// This default, equivalent to "lower" below, will not result in double counting at the boundaries.
        /// </summary>
        /// <value>
        /// The include.
        /// </value>
        public string Include { get; set; }

        /// <summary>
        /// Parameter specifies that in addition to the counts for each range constraint between facet.range.start and facet.range.end,
        /// </summary>
        /// <value>
        /// The other.
        /// </value>
        public string Other { get; set; }

        /// <summary>
        /// Parameter selects the type of algorithm or method Solr should use for range faceting.
        /// </summary>
        /// <value>
        /// The method.
        /// </value>
        public string Method { get; set; }

        /// <summary>
        /// Parameter when used, no ranges with a count below the minimum will be included in the response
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
