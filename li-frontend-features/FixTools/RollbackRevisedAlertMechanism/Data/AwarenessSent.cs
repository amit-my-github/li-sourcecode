using System;

namespace RollbackRevisedAlertMechanism.Data
{
    /// <summary>
    /// Awareness sent class
    /// </summary>
    public class AwarenessSent
    {
        #region Properties

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }
        
        /// <summary>
        /// Gets or sets the view identifier.
        /// </summary>
        /// <value>
        /// The view identifier.
        /// </value>
        public string ViewId { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the time sent.
        /// </summary>
        /// <value>
        /// The time sent.
        /// </value>
        public DateTime? TimeSent { get; set; }

        #endregion
    }
}
