using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Website tour visit dto class
    /// </summary>
    /// <seealso cref="WebsiteTourVisit" />
    [Serializable]
    public class WebsiteTourVisitDTO : WebsiteTourVisit
    {
        /// <summary>
        /// Gets or sets the user created on.
        /// </summary>
        /// <value>
        /// The user created on.
        /// </value>
        public DateTime? UserCreatedOn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has record.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance has record; otherwise, <c>false</c>.
        /// </value>
        public bool HasRecord { get; set; }
    }
}
