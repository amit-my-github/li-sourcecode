using System;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// User details class
    /// </summary>
    public class UserDetailsViewModel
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
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the last login date.
        /// </summary>
        /// <value>
        /// The last login date.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public DateTime? LastLoginDate { get; set; }

        /// <summary>
        /// Gets or sets the last activity date.
        /// </summary>
        /// <value>
        /// The last activity date.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public DateTime? LastActivityDate { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is admin.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is admin; otherwise, <c>false</c>.
        /// </value>
        public bool IsAdmin { get; set; }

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
        /// Gets or sets the blocked on date.
        /// </summary>
        /// <value>
        /// The blocked on date.
        /// </value>
        public DateTime? BlockedOnDate { get; set; }

        /// <summary>
        /// Gets or sets the deactivation date.
        /// </summary>
        /// <value>
        /// The deactivation date.
        /// </value>
        public DateTime? DeactivationDate { get; set; }

        /// <summary>
        /// Gets or sets the alternative user identifier.
        /// </summary>
        /// <value>
        /// The alternative user identifier.
        /// </value>
        public string AlternativeUserId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether or not to use alternative user identification.
        /// </summary>
        /// <value>
        /// <c>true</c> if alternative user identification is to be used; otherwise, <c>false</c>.
        /// </value>
        public bool UseAlternativeUserIdentification { get; set; }

        /// <summary>
        /// Gets or sets the last activity on.
        /// </summary>
        /// <value>
        /// The last activity on.
        /// </value>
        public DateTime? LastActivityOn { get; set; }

        /// <summary>
        /// Gets or sets the active status.
        /// </summary>
        /// <value>
        /// The active status.
        /// </value>
        public string ActiveStatus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is email verified.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is email verified; otherwise, <c>false</c>.
        /// </value>
        public bool IsEmailVerified { get; set; }

        /// <summary>
        /// Gets or sets the final email.
        /// </summary>
        /// <value>
        /// The final email.
        /// </value>
        public string FinalEmail { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is free.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is free; otherwise, <c>false</c>.
        /// </value>
        public bool IsFree { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance can be activated.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance can be activated; otherwise, <c>false</c>.
        /// </value>
        public bool CanBeActivated { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance can be un blocked.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance can be un blocked; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "UnBlocked"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Un")]
        public bool CanBeUnBlocked { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether password generation is allowed.
        /// </summary>
        /// <value>
        /// <c>true</c> if password generation is allowed; otherwise, <c>false</c>.
        /// </value>
        public bool AllowPasswordGeneration { get; set; }

        /// <summary>
        /// Gets or sets the type of the subscription.
        /// </summary>
        /// <value>
        /// The type of the subscription.
        /// </value>
        public string SubscriptionType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is ignore sso.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is ignore sso; otherwise, <c>false</c>.
        /// </value>
        public bool IsIgnoreSso { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether self service is allowed.
        /// </summary>
        /// <value>
        ///   <c>true</c> if self service is allowed; otherwise, <c>false</c>.
        /// </value>
        public bool AllowSelfService { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether company has sso status.
        /// </summary>
        /// <value>
        ///   <c>true</c> if company has sso status; otherwise, <c>false</c>.
        /// </value>
        public bool CompanySsoStatus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is currently logged in.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is currently logged in; otherwise, <c>false</c>.
        /// </value>
        public bool IsCurrentlyLoggedIn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is expired.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is expired; otherwise, <c>false</c>.
        /// </value>
        public bool IsExpired { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is not yet active.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is not yet active; otherwise, <c>false</c>.
        /// </value>
        public bool IsNotYetActive { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the deleted on.
        /// </summary>
        /// <value>
        /// The deleted on.
        /// </value>
        public DateTime? DeletedOn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is deleted.
        /// </summary>
        /// <value>
        /// True if this instance is deleted; otherwise, False.
        /// </value>
        public bool IsDeleted { get; set; }

    }
}