using System;
using System.Collections.Generic;

namespace LI.Web.ViewModel.Logging.SearchSession
{
    /// <summary>
    /// Filter view model class
    /// </summary>
    public class FilterViewModel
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
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<string> Filters { get; set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is removed.
        /// </summary>
        /// <value>
        /// True if this instance is removed; otherwise, false.
        /// </value>
        public bool IsRemoved { get; set; }

        #endregion
    }
}