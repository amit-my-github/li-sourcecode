using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Remove sharing notification data class
    /// </summary>
    public class RemoveSharingNotificationData
    {
        /// <summary>
        /// Gets or sets the name of the dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier.
        /// </value>
        public string DossierName { get; set; }

        /// <summary>
        /// Gets or sets the name of the owner.
        /// </summary>
        /// <value>
        /// The name of the owner.
        /// </value>
        public string OwnerName { get; set; }

        /// <summary>
        /// Gets or sets the owner email.
        /// </summary>
        /// <value>
        /// The owner email.
        /// </value>
        public string OwnerEmail  { get; set; }

        /// <summary>
        /// Gets or sets the name of the shared user.
        /// </summary>
        /// <value>
        /// The name of the shared user.
        /// </value>
        public string SharedUserName { get; set; }

        /// <summary>
        /// Gets or sets the shared user email.
        /// </summary>
        /// <value>
        /// The shared user email.
        /// </value>
        public string SharedUserEmail { get; set; }

        /// <summary>
        /// Gets or sets the shared user list.
        /// </summary>
        /// <value>
        /// The shared user list.
        /// </value>
        public ICollection<string> SharedUserList { get; set; }
    }
}