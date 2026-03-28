using System.Collections.Generic;

namespace AlertsPowerFilterAnalyzer
{
    /// <summary>
    /// Power filter analysis result class
    /// </summary>
    public class PowerFilterAnalysisResult
    {
        /// <summary>
        /// Gets or sets the search term.
        /// </summary>
        /// <value>
        /// The search term.
        /// </value>
        public string SearchTerm { get; set; }

        /// <summary>
        /// Gets or sets the power filters.
        /// </summary>
        /// <value>
        /// The power filters.
        /// </value>
        public List<string> PowerFilters { get; set; }

        /// <summary>
        /// Gets or sets the solr filters.
        /// </summary>
        /// <value>
        /// The solr filters.
        /// </value>
        public List<string> SolrFilters { get; set; }
    }
}
