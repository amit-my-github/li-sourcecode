using System.Collections.Generic;

namespace LI.BusinessLayer.Logging.Data
{
    /// <summary>
    /// Cleanup event
    /// </summary>
    public class CleanupEvent
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CleanupEvent" /> class.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        public CleanupEvent(int eventId)
        {
            EventId = eventId;
            SearchTypeIds = new List<long>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CleanupEvent" /> class.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="searchTypeIds">The search type ids.</param>
        public CleanupEvent(int eventId, ICollection<long> searchTypeIds)
        {
            EventId = eventId;
            SearchTypeIds = searchTypeIds;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the event identifier.
        /// </summary>
        /// <value>
        /// The event identifier.
        /// </value>
        public int EventId { get; set; }

        /// <summary>
        /// Gets or sets the search type ids.
        /// </summary>
        /// <value>
        /// The search type ids.
        /// </value>
        public ICollection<long> SearchTypeIds { get; }

        #endregion

    }
}
