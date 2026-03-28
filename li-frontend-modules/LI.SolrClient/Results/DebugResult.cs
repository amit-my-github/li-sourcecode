using System.Collections.Generic;

namespace LI.SolrClient.Results
{
    /// <summary>
    /// Debug result class
    /// </summary>
    public class DebugResult
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DebugResult"/> class.
        /// </summary>
        public DebugResult()
        {
            FilterQueries = new List<string>();
            ParsedFilterQueries = new List<string>();
        }

        #endregion
        #region Properties

        /// <summary>
        /// Gets or sets the raw query string.
        /// </summary>
        /// <value>
        /// The raw query string.
        /// </value>
        public string RawQueryString { get; set; }

        /// <summary>
        /// Gets or sets the query string.
        /// </summary>
        /// <value>
        /// The query string.
        /// </value>
        public string QueryString { get; set; }

        /// <summary>
        /// Gets or sets the parsed query.
        /// </summary>
        /// <value>
        /// The parsed query.
        /// </value>
        public string ParsedQuery { get; set; }

        /// <summary>
        /// Gets or sets the parsed string query.
        /// </summary>
        /// <value>
        /// The parsed string query.
        /// </value>
        public string ParsedStringQuery { get; set; }

        /// <summary>
        /// Gets or sets the filter queries.
        /// </summary>
        /// <value>
        /// The filter queries.
        /// </value>
        public ICollection<string> FilterQueries { get; private set; }

        /// <summary>
        /// Gets or sets the parsed filter queries.
        /// </summary>
        /// <value>
        /// The parsed filter queries.
        /// </value>
        public ICollection<string> ParsedFilterQueries { get; private set; }

        #endregion
    }
}
