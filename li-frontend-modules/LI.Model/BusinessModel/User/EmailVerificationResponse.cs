namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Email verification response class
    /// </summary>
    public class EmailVerificationResponse
    {
        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [user status].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [user status]; otherwise, <c>false</c>.
        /// </value>
        public bool IsEmailAlreadyVerified { get; set; }
    }
}
