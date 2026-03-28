using System.Collections.Generic;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Extended result class
    /// </summary>
    public class ExtendedResult
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtendedResult"/> class.
        /// </summary>
        public ExtendedResult()
        {
            TopResults = new List<TopResult>();
            PowerFilters = new List<PowerFilter>();
            AutoFilters = new List<AutoFilter>();
            QueryTerms = new List<QueryTerm>();
            TopScenarios = new List<TopScenario>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the top results.
        /// </summary>
        /// <value>
        /// The top results.
        /// </value>
        public ICollection<TopResult> TopResults { get; private set; }

        /// <summary>
        /// Gets or sets the power filters.
        /// </summary>
        /// <value>
        /// The power filters.
        /// </value>
        public ICollection<PowerFilter> PowerFilters { get; private set; }

        /// <summary>
        /// Gets or sets the automatic filters.
        /// </summary>
        /// <value>
        /// The automatic filters.
        /// </value>
        public ICollection<AutoFilter> AutoFilters { get; private set; }

        /// <summary>
        /// Gets or sets the query terms.
        /// </summary>
        /// <value>
        /// The query terms.
        /// </value>
        public ICollection<QueryTerm> QueryTerms { get; private set; }

        /// <summary>
        /// Gets the top scenarios.
        /// </summary>
        /// <value>
        /// The top scenarios.
        /// </value>
        public ICollection<TopScenario> TopScenarios { get; private set; }

        #endregion
    }
}
