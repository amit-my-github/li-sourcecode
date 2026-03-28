namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Activate user class
    /// </summary>
    public class ActivateUser
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the full name.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the user sso status.
        /// </summary>
        /// <value>
        /// The user sso status.
        /// </value>
        public string UserSsoStatus { get; set; }

        /// <summary>
        /// Gets or sets the company sso status.
        /// </summary>
        /// <value>
        /// The company sso status.
        /// </value>
        public bool CompanySsoStatus { get; set; }

        /// <summary>
        /// Gets or sets the type of the subscription.
        /// </summary>
        /// <value>
        /// The type of the subscription.
        /// </value>
        public string SubscriptionType { set; get; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is ignore sso.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is ignore sso; otherwise, <c>false</c>.
        /// </value>
        public bool IsIgnoreSso { get; set; }

        /// <summary>
        /// Gets or sets the verified email.
        /// </summary>
        /// <value>
        /// The verified email.
        /// </value>
        public string VerifiedEmail { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is sso password generated.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is sso password generated; otherwise, <c>null or false</c>.
        /// </value>
        public bool? IsSsoPasswordGenerated { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        /// <value>
        /// The password.
        /// </value>
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is update sso user last activate date.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is update sso user last activate date; otherwise, <c>false</c>.
        /// </value>
        public bool IsUpdateSsoUserLastActivateDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is mailto admin.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is mailto admin; otherwise, <c>false</c>.
        /// </value>
        public bool IsMailtoAdmin { get; set; }
    }

}
