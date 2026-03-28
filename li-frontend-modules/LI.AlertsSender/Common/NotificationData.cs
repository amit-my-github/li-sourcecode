namespace LI.AlertsSender.Common
{
    /// <summary>
    /// Notification data class
    /// </summary>
    public class NotificationData
    {
        #region Properties

        /// <summary>
        /// The user identifier
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// The alert identifier
        /// </summary>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }

        #endregion
    }
}
