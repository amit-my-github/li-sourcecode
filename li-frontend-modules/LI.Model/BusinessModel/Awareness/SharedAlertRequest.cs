using System.Collections.Generic;
using LI.Model.BusinessModel.General;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Shared alert request class
    /// </summary>
    public class SharedAlertRequest
    {
        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the compnay identifier.
        /// </summary>
        /// <value>
        /// The compnay identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the full name of the user.
        /// </summary>
        /// <value>
        /// The full name of the user.
        /// </value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the type of the sharing.
        /// </summary>
        /// <value>
        /// The type of the sharing.
        /// </value>
        public int SharingType { get; set; }

        /// <summary>
        /// Gets or sets the type of the complany access.
        /// </summary>
        /// <value>
        /// The type of the complany access.
        /// </value>
        public string CompanyAccessType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [send notification].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send notification]; otherwise, <c>false</c>.
        /// </value>
        public bool SendNotification { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is no alerts to owner.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is no alerts to owner; otherwise, <c>false</c>.
        /// </value>
        public bool IsNoAlertsToOwner { get; set; }

        /// <summary>
        /// Gets or sets the sharing data.
        /// </summary>
        /// <value>
        /// The sharing data.
        /// </value>
        public List<User.UserSharingData> SharingList { get; set; }

        /// <summary>
        /// Gets or sets the copy top item.
        /// </summary>
        /// <value>
        /// The copy top item.
        /// </value>
        public List<string> CopyToItem { get; set; }

        /// <summary>
        /// Gets or sets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        public EmailTemplate EmailTemplateData { get; set; }
    }
}