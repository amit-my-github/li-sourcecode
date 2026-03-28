namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Shared dossier email information class
    /// </summary>
    public class SharedDossierEmailInformation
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
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the remove or assign.
        /// </summary>
        /// <value>
        /// The remove or assign.
        /// </value>
        public string RemoveOrAssign { get; set; }

        /// <summary>
        /// Gets or sets the approval status.
        /// </summary>
        /// <value>
        /// The approval status.
        /// </value>
        public string ApprovalStatus { get; set; }
    }
}
