namespace LI.BusinessLayer.User.Data
{
    /// <summary>
    /// User verification request class
    /// </summary>
    public class UserVerificationRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is sso.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is sso; otherwise, <c>false</c>.
        /// </value>
        public bool IsSso { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        /// <value>
        /// The password.
        /// </value>
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether use alternative user identification.
        /// </summary>
        /// <value>
        ///   <c>true</c> if use alternative user identification; otherwise, <c>false</c>.
        /// </value>
        public bool UseAlternativeUserIdentification { get; set; }

        /// <summary>
        /// Gets or sets the alternative user identifier.
        /// </summary>
        /// <value>
        /// The alternative user identifier.
        /// </value>
        public string AlternativeUserId { get; set; }

        #endregion
    }
}
