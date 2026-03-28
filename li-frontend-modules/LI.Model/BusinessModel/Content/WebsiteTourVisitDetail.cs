using System;

namespace LI.Model.BusinessModel.Content
{
    /// <summary>
    /// Tour response class.
    /// </summary>
    public class WebsiteTourVisitDetail
    {
        #region Properties

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        /// <value>
        /// The code.
        /// </value>
        public string Code { get; set; }
        /// <summary>
        /// Gets or sets the category.
        /// </summary>
        /// <value>
        /// The category.
        /// </value>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets the tour visit start date.
        /// </summary>
        /// <value>
        /// The tour visit start date.
        /// </value>
        public DateTime? TourVisitStartDate { get; set; }

        /// <summary>
        /// Gets or sets the tour visit end date.
        /// </summary>
        /// <value>
        /// The tour visit end date.
        /// </value>
        public DateTime? TourVisitEndDate { get; set; }

        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public int SortingPriority { get; set; }

        #endregion
    }
}
