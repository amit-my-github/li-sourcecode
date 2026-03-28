namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// User authentication response class
    /// </summary>
    public class UserAuthenticationResponse
    {
        /// <summary>
        /// Gets or sets a value indicating whether this instance is valid.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is valid; otherwise, <c>false</c>.
        /// </value>
        public bool IsValid { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is site selection.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is site selection; otherwise, <c>false</c>.
        /// </value>
        public bool IsSiteSelection { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has access on site.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance has access on site; otherwise, <c>false</c>.
        /// </value>
        public bool HasAccessOnSubSite { get; set; }

        /// <summary>
        /// Gets or sets the authenticate user.
        /// </summary>
        /// <value>
        /// The authenticate user.
        /// </value>
        public AppUser AuthenticateUser { get; set; }

        /// <summary>
        /// Gets or sets the site code.
        /// </summary>
        /// <value>
        /// The site code.
        /// </value>
        public string SiteCode { get; set; }

        /// <summary>
        /// Gets or sets the sso authentication result.
        /// </summary>
        /// <value>
        /// The sso authentication result.
        /// </value>
        public SsoAuthenticationResult SsoAuthenticationResult { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is sso authorization by email.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is sso authorization by email; otherwise, <c>false</c>.
        /// </value>
        public bool IsSsoAuthorizationByEmail { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is first time login.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is first time login; otherwise, <c>false</c>.
        /// </value>
        public bool IsFirstTimeLogOn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is bypass sso.
        /// </summary>
        /// <value>
        /// true instance determine that user bypass sso authentication.
        /// </value>
        public bool IsBypassSso { get; set; }

        /// <summary>
        /// Gets or sets the sso password generation.
        /// </summary>
        /// <value>
        /// The sso password generation.
        /// </value>
        public string SsoPasswordGeneration { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow use password generation.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow use password generation; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowUserLevelPasswordGeneration { get; set; }
        
    }
}