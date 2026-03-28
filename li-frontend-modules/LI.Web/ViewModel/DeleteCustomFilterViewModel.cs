using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Delete Custom Filter View Model class.
    /// </summary>
    public class DeleteCustomFilterViewModel
    {

        /// <summary>
        /// Gets or sets the selected custom filters.
        /// </summary>
        /// <value>
        /// The selected custom filters.
        /// </value>
        public Dictionary<int, string> SelectedCustomFilters { get; set; }
        /// <summary>
        /// Gets or sets the show message.
        /// </summary>
        /// <value>
        /// The show message.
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