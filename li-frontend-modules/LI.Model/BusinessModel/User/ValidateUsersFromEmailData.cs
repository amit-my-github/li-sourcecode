namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Sharing automatic complete data class
    /// </summary>
    public class ValidateUsersFromEmailData
    {
        /// <summary>
        /// Gets or sets the fullname of user.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets user identifier
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }
    }
}