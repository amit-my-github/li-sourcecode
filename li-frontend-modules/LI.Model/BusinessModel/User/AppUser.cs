using System.Collections.Generic;
namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// User class
    /// </summary>
    public class AppUser
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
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
        /// Gets or sets the user status.
        /// </summary>
        /// <value>
        /// The user status.
        /// </value>
        public string UserStatus { get; set; }

        /// <summary>
        /// Gets or sets the active status.
        /// </summary>
        /// <value>
        /// The active status.
        /// </value>
        public string ActiveStatus { get; set; }

        /// <summary>
        /// Gets or sets the full name.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        public string FullName { get; set; }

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
        /// Gets or sets the function area.
        /// </summary>
        /// <value>
        /// The function area.
        /// </value>
        public string FunctionArea { get; set; }

        /// <summary>
        /// Gets or sets the use alternative user identifier.
        /// </summary>
        /// <value>
        /// The use alternative user identifier.
        /// </value>
        public bool? UseAlternativeUserId { get; set; }

        /// <summary>
        /// Gets or sets the alternative user identifier.
        /// </summary>
        /// <value>
        /// The alternative user identifier.
        /// </value>
        public string AlternativeUserId { get; set; }

        /// <summary>
        /// Gets or sets the saml subject.
        /// </summary>
        /// <value>
        /// The saml subject.
        /// </value>
        public string SamlSubject { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is university user.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is university user; otherwise, <c>false</c>.
        /// </value>
        public bool? IsUniversityUser { get; set; }

        /// <summary>
        /// Gets or sets the telephone.
        /// </summary>
        /// <value>
        /// The telephone.
        /// </value>
        public string Telephone { get; set; }

        /// <summary>
        /// Gets or sets the user roles.
        /// </summary>
        /// <value>
        /// The user roles.
        /// </value>
        public List<string> UserRoles { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use alternative user identification].
        /// </summary>
        /// <value>
        /// <c>true</c> if [use alternative user identification]; otherwise, <c>false</c>.
        /// </value>
        public bool UseAlternativeUserIdentification { get; set; }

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
        /// Gets or sets the sso status.
        /// </summary>
        /// <value>
        /// The sso status.
        /// </value>
        public string SsoStatus { get; set; }

        /// <summary>
        /// Gets or sets the final email.
        /// </summary>
        /// <value>
        /// The final email.
        /// </value>
        public string FinalEmail { get; set; }

        /// <summary>
        /// Gets or sets the verified email.
        /// </summary>
        /// <value>
        /// The verified email.
        /// </value>
        public string VerifiedEmail { get; set; }
        
        /// <summary>
        /// Gets or sets the is sso password generated.
        /// </summary>
        /// <value>
        /// The is sso password generated.
        /// </value>
        public bool? IsSsoPasswordGenerated { get; set; }
    }
}