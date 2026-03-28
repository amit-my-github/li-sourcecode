namespace LI.Web.Model
{
    /// <summary>
    /// 
    /// </summary>
    public class SiteSelection
    {
        /// <summary>
        /// Gets or sets a value indicating whether [show no access message].
        /// </summary>
        /// <value>
        /// <c>true</c> if [show no access message]; otherwise, <c>false</c>.
        /// </value>
        public bool ShowNoAccessMessage { get; set; }
        
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }
        /// <summary>
        /// Gets or sets the full name.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        public string FullName { get; set; }
        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public string EmailAddress { get; set; }
        /// <summary>
        /// Gets or sets the user status.
        /// </summary>
        /// <value>
        /// The user status.
        /// </value>
        public string UserStatus { get; set; }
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
        /// Gets or sets a value indicating whether this instance is university.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is university; otherwise, <c>false</c>.
        /// </value>
        public bool IsUniversity { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [use alternative user identifier].
        /// </summary>
        /// <value>
        /// <c>true</c> if [use alternative user identifier]; otherwise, <c>false</c>.
        /// </value>
        public bool UseAlternativeUserId { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is sso log on.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is sso log on; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public bool IsSsoLogOn { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is first time login.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is first time login; otherwise, <c>false</c>.
        /// </value>
        public bool IsFirstTimeLogOn { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is remember me.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is remember me; otherwise, <c>false</c>.
        /// </value>
        public bool IsRememberMe { get; set; }

        /// <summary>
        /// Gets or sets the return URL.
        /// </summary>
        /// <value>
        /// The return URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string ReturnUrl { get; set; }

        /// <summary>
        /// Gets or sets the is sso password generated.
        /// </summary>
        /// <value>
        /// The is sso password generated.
        /// </value>
        public bool? IsSsoPasswordGenerated { get; set; }

        /// <summary>
        /// Gets or sets the sso password generation.
        /// </summary>
        /// <value>
        /// The sso password generation.
        /// </value>
        public string SsoPasswordGeneration { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow user level password generation.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow user level password generation; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowUserLevelPasswordGeneration { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is remember my email.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is remember my email; otherwise, <c>false</c>.
        /// </value>
        public bool IsRememberMyEmail { get; set; }
    }
}