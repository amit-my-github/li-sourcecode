using LI.Model.BusinessModel.General;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Update user information request class
    /// </summary>
    public class UpdateUserInformationRequest
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        /// <value>
        /// The user id.
        /// </value>
        public int UserId { get; set; }
        
        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }
        
        /// <summary>
        /// Gets or sets the full name.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        public string FullName { get; set; }
        
        /// <summary>
        /// Gets or sets the user status.
        /// </summary>
        /// <value>
        /// The user status.
        /// </value>
        public string UserStatus { get; set; }

        /// <summary>
        /// Gets or sets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        public EmailTemplate EmailTemplateData { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether [use alternative user identifier].
        /// </summary>
        /// <value>
        /// <c>true</c> if [use alternative user identifier]; otherwise, <c>false</c>.
        /// </value>
        public bool UseAlternativeUserId { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is create mode.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is create mode; otherwise, <c>false</c>.
        /// </value>
        public bool IsCreateMode { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }
    }
}
