using System;

namespace LI.Web.ViewModel.Logging.SearchSession
{
    /// <summary>
    /// Query reformulation view model class
    /// </summary>
    public class QueryReformulationViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the search session identifier.
        /// </summary>
        /// <value>
        /// The search session identifier.
        /// </value>
        public string SearchSessionId { get; set; }

        /// <summary>
        /// Gets or sets the timestamp.
        /// </summary>
        /// <value>
        /// The timestamp.
        /// </value>
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the old search text.
        /// </summary>
        /// <value>
        /// The old search text.
        /// </value>
        public string OldSearchText { get; set; }

        /// <summary>
        /// Gets or sets the difference.
        /// </summary>
        /// <value>
        /// The difference.
        /// </value>
        public double Difference { get; set; }

        #endregion
    }
}