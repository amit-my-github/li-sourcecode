using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Website tour dto class
    /// </summary>
    /// <seealso cref="WebsiteTour" />
    [Serializable]
    public class WebsiteTourDTO : WebsiteTour
    {
        /// <summary>
        /// Gets or sets the tour visit end date.
        /// </summary>
        /// <value>
        /// The tour visit end date.
        /// </value>
        public DateTime? TourVisitEndDate { get; set; }

        /// <summary>
        /// Gets or sets the tour visit start date.
        /// </summary>
        /// <value>
        /// The tour visit start date.
        /// </value>
        public DateTime? TourVisitStartDate { get; set; }
    }
}
