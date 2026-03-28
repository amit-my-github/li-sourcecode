using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Delete alert request class
    /// </summary>
    public class DeleteAlertRequest
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the alert ids.
        /// </summary>
        /// <value>
        /// The alert ids.
        /// </value>
        public List<int> AlertIds { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send notification email to shared users.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is send notification email to shared users; otherwise, <c>false</c>.
        /// </value>
        public bool IsSendNotificationEmailToSharedUsers { get; set; }
    }
}