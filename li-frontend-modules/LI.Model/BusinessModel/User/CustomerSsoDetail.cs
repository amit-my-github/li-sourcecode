namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Company sso detail class
    /// </summary>
    public class CompanySsoDetail
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the Subscription type.
        /// </summary>
        /// <value>
        /// The Subscription type.
        /// </value>
        public string SubscriptionType { get; set; }

        /// <summary>
        /// Gets or sets the allow access creation.
        /// </summary>
        /// <value>
        /// The allow access creation.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Acc")]
        public bool AllowAutoAccCreation { get; set; }

        /// <summary>
        /// Gets or sets the check user limit.
        /// </summary>
        /// <value>
        /// The check user limit.
        /// </value>
        public bool CheckUserLimit { get; set; }

        /// <summary>
        /// Gets or sets the partneridpid.
        /// </summary>
        /// <value>
        /// The partneridpid.
        /// </value>
        public string PartnerIdPid { get; set; }

        /// <summary>
        /// Gets or sets the full sso url.
        /// </summary>
        /// <value>
        /// The full sso url.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ssourl")]
        public string FullSsourl { get; set; }

        /// <summary>
        /// Gets or sets the server detail type.
        /// </summary>
        /// <value>
        /// The server detail type.
        /// </value>
        public string ServerDetailType { get; set; }

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        /// <value>
        /// The code.
        /// </value>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the use alternative identification.
        /// </summary>
        /// <value>
        /// The use alternative identification.
        /// </value>
        public bool UseAlternativeUserIdentification { get; set; }

        /// <summary>
        /// Gets or sets the sso status.
        /// </summary>
        /// <value>
        /// The sso status.
        /// </value>
        public bool SsoStatus { get; set; }

        /// <summary>
        /// Gets or sets the allow self service.
        /// </summary>
        /// <value>
        /// The allow self service.
        /// </value>
        public bool AllowSelfService { get; set; }
        
        /// <summary>
        /// Gets or sets the sso password generation.
        /// </summary>
        /// <value>
        /// The sso password generation.
        /// </value>
        public string SsoPasswordGeneration { get; set; }

    }
}