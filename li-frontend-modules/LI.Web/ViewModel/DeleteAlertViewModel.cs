using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{

    /// <summary>
    /// Delete Alert view model class
    /// </summary>
    public class DeleteAlertViewModel
    {
        /// <summary>
        /// Gets or sets the selected alerts.
        /// </summary>
        /// <value>
        /// The selected alerts.
        /// </value>
        public Dictionary<int, string> SelectedAlerts { get; set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send notification email to user.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is send notification email to user; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.ConfirmSendNotificationEmailToSharedUsers))]
        public bool IsSendNotificationEmailToSharedUsers { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is shared to users.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is shared to users; otherwise, <c>false</c>.
        /// </value>
        public bool IsSharedToUsers { get; set; }

    }
}