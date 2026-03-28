using System.Collections.Generic;
using LI.Model.BusinessModel.General;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Shared custom filter request class
    /// </summary>
    public class SharedCustomFilterRequest
    {
        /// <summary>
        /// Gets or sets the profile identifier.
        /// </summary>
        /// <value>
        /// The profile identifier.
        /// </value>
        public int ProfileId { get; set; }

        /// <summary>
        /// Gets or sets the compnay identifier.
        /// </summary>
        /// <value>
        /// The compnay identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the full name of the user.
        /// </summary>
        /// <value>
        /// The full name of the user.
        /// </value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the type of the sharing.
        /// </summary>
        /// <value>
        /// The type of the sharing.
        /// </value>
        public int SharingType { get; set; }

        /// <summary>
        /// Gets or sets the type of the complany access.
        /// </summary>
        /// <value>
        /// The type of the complany access.
        /// </value>
        public string CompanyAccessType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [send email].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send email]; otherwise, <c>false</c>.
        /// </value>
        public bool SendEmail { get; set; }

        /// <summary>
        /// Gets or sets the sharing data.
        /// </summary>
        /// <value>
        /// The sharing data.
        /// </value>
        public List<User.UserSharingData> SharingList { get; set; }

        /// <summary>
        /// Gets or sets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        public EmailTemplate EmailTemplateData { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is sso company.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is sso company; otherwise, <c>false</c>.
        /// </value>
        public bool IsSsoCompany { get; set; }
    }
}