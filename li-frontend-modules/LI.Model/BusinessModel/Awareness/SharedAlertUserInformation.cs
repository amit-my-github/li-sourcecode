namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Shared alert user information class
    /// </summary>
    public class SharedAlertUserInformation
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
    }
}
