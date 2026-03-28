using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Logging.Data
{
    /// <summary>
    /// Cleanup event schedule
    /// </summary>
    public class CleanupEventSchedule
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CleanupEventSchedule"/> class.
        /// </summary>
        public CleanupEventSchedule()
        {
            CleanupEvents = new List<CleanupEvent>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the to date.
        /// </summary>
        /// <value>
        /// The to date.
        /// </value>
        public DateTime ToDate { get; set; }

        /// <summary>
        /// Gets the cleanup events.
        /// </summary>
        /// <value>
        /// The cleanup events.
        /// </value>
        public ICollection<CleanupEvent> CleanupEvents{ get; }

        #endregion

    }
}
