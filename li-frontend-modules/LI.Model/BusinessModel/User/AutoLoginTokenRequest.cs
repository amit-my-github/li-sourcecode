namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Automatic login token request class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
    public class AutoLoginTokenRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the referenced user identifier.
        /// </summary>
        /// <value>
        /// The referenced user identifier.
        /// </value>
        public int ReferencedUserId { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public string EmailAddress { get; set; }

        #endregion
    }
}
