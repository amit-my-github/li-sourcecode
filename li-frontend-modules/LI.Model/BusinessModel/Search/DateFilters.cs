using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Date filters class
    /// </summary>
    public class DateFilters
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DateFilters"/> class.
        /// </summary>
        public DateFilters()
        {
            TimestampFilters = new List<DateFilter>();
            DateAddedFilters = new List<DateFilter>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the timestamp filters.
        /// </summary>
        /// <value>
        /// The timestamp filters.
        /// </value>
        public ICollection<DateFilter> TimestampFilters { get; private set; }

        /// <summary>
        /// Gets the date added filters.
        /// </summary>
        /// <value>
        /// The date added filters.
        /// </value>
        public ICollection<DateFilter> DateAddedFilters { get; private set; }

        #endregion
    }
}
