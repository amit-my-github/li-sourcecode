namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Shared dossier user information class
    /// </summary>
    public class SharedDossierUserInformation
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the access rights.
        /// </summary>
        /// <value>
        /// The access rights.
        /// </value>
        public string AccessRights { get; set; }

        /// <summary>
        /// Gets or sets the added from.
        /// </summary>
        /// <value>
        /// The added from.
        /// </value>
        public string AddedFrom { get; set; }

        /// <summary>
        /// Gets or sets the is invitation accepted.
        /// </summary>
        /// <value>
        /// The is invitation accepted.
        /// </value>
        public bool? IsInvitationAccepted { get; set; }

        /// <summary>
        /// Gets or sets the approval status.
        /// </summary>
        /// <value>
        /// The approval status.
        /// </value>
        public string ApprovalStatus { get; set; }

        /// <summary>
        /// Gets or sets the approval status changed by.
        /// </summary>
        /// <value>
        /// The approval status changed by.
        /// </value>
        public int? ApprovalStatusChangedBy { get; set; }
    }
}
