using LI.Model.BusinessModel.General;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Authentication request class
    /// </summary>
    public class AuthenticationRequest
    {
        #region Properties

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
        /// Gets or sets the self service link.
        /// </summary>
        /// <value>
        /// The self service link.
        /// </value>
        public string SelfServiceLink { get; set; }

        /// <summary>
        /// Gets or sets the unblock user link.
        /// </summary>
        /// <value>
        /// The unblock user link.
        /// </value>
        public string UnblockUserLink { get; set; }

        /// <summary>
        /// Gets or sets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        public EmailTemplate EmailTemplateData { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether update logon count.
        /// </summary>
        /// <value>
        /// <c>true</c> if update logon count; otherwise, <c>false</c>.
        /// </value>
        public bool? UpdateLogOnCount { get; set; }

        #endregion
    }
}
