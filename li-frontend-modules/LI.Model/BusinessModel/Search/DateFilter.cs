using System;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Date filter class
    /// </summary>
    public class DateFilter
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is range filter.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is range range; otherwise, <c>false</c>.
        /// </value>
        public bool IsRange { get; set; }

        /// <summary>
        /// Gets or sets from.
        /// </summary>
        /// <value>
        /// From.
        /// </value>
        public DateTime? From { get; set; }

        /// <summary>
        /// Gets or sets to.
        /// </summary>
        /// <value>
        /// To.
        /// </value>
        public DateTime? To { get; set; }

        #endregion
    }
}
