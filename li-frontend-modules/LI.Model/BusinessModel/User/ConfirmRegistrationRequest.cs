using LI.Model.BusinessModel.General;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Confirm registration request class
    /// </summary>
    public class ConfirmRegistrationRequest
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is reactivate.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is reactivate; otherwise, <c>false</c>.
        /// </value>
        public bool IsReactivate { get; set; }

        /// <summary>
        /// Gets or sets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        public EmailTemplate EmailTemplateData { get; set; }
    }
}