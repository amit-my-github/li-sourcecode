using System;

namespace LI.Web.ViewModel.Logging.SearchSession
{
    /// <summary>
    /// Pagination view model class 
    /// </summary>
    public class PaginationViewModel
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
        /// Gets or sets the pagination count.
        /// </summary>
        /// <value>
        /// The pagination count.
        /// </value>
        public int PaginationCount { get; set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        #endregion
    }
}