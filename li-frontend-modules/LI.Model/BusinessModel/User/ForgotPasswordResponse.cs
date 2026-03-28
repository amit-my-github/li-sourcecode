namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Forget password response class.
    /// </summary>
    public class ForgotPasswordResponse
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the is valid.
        /// </summary>
        /// <value>
        /// The is valid.
        /// </value>
        public bool IsValid { get; set; }
    }
}
