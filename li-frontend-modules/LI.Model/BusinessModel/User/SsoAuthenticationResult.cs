namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Sso authentication result class
    /// </summary>
    public class SsoAuthenticationResult
    {
        
        /// <summary>
        /// Gets or sets the type of the subscription.
        /// </summary>
        /// <value>
        /// The type of the subscription.
        /// </value>
        public string SubscriptionType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is sso status live.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is sso status live; otherwise, <c>false</c>.
        /// </value>
        public bool IsSsoStatusLive { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the partner identifier pid.
        /// </summary>
        /// <value>
        /// The partner identifier pid.
        /// </value>
        public string PartnerIdPid { get; set; }

        /// <summary>
        /// Gets or sets the type of the server detail.
        /// </summary>
        /// <value>
        /// The type of the server detail.
        /// </value>
        public string ServerDetailType { get; set; }

        /// <summary>
        /// Gets or sets the full sso URL.
        /// </summary>
        /// <value>
        /// The full sso URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string FullSsoUrl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is start sso.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is start sso; otherwise, <c>false</c>.
        /// </value>
        public bool IsStartSso { get; set; }
    }
}