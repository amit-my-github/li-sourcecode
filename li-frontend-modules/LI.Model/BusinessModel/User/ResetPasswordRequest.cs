using LI.Model.BusinessModel.General;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Reset password request class
    /// </summary>
    public class ResetPasswordRequest
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        /// <value>
        /// The user id.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        /// <value>
        /// The password.
        /// </value>
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets the user email.
        /// </summary>
        /// <value>
        /// The user email.
        /// </value>
        public string UserEmail { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether [send welcome email].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send welcome email]; otherwise, <c>false</c>.
        /// </value>
        public bool SendWelcomeEmail { get; set; }

        /// <summary>
        /// Gets or sets the comp id.
        /// </summary>
        /// <value>
        /// The comp id.
        /// </value>
        public int CompId { get; set; }
        
        /// <summary>
        /// Gets or sets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the function area.
        /// </summary>
        /// <value>
        /// The function area.
        /// </value>
        public string FunctionArea { get; set; }

        /// <summary>
        /// Gets or sets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        public EmailTemplate EmailTemplateData { get; set; }
    }
}
