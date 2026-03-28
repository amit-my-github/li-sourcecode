using System.Collections.Generic;

namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Company sso class
    /// </summary>
    public class CompanySso
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the type of the subscription.
        /// </summary>
        /// <value>
        /// The type of the subscription.
        /// </value>
        public string SubscriptionType { get; set; }

        /// <summary>
        /// Gets or sets a value sso status.
        /// </summary>
        /// <value>
        ///  sso status.
        /// </value>
        public bool SsoStatus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating automatic account creation.
        /// </summary>
        /// <value>
        /// allow automatic account creation.
        /// </value>
        public bool AllowAutoAccountCreation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating check user limit.
        /// </summary>
        /// <value>
        ///  check user limit.
        /// </value>
        public bool CheckUserLimit { get; set; }

        /// <summary>
        /// Gets or sets the partner identifier p identifier.
        /// </summary>
        /// <value>
        /// The partner identifier p identifier.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "PId")]
        public string PartnerIdPId { get; set; }

        /// <summary>
        /// Gets or sets the full sso URL.
        /// </summary>
        /// <value>
        /// The full sso URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string FullSsoUrl { get; set; }

        /// <summary>
        /// Gets or sets the validate email domain.
        /// </summary>
        /// <value>
        /// The validate email domain.
        /// </value>
        public bool? ValidateEmailDomain { get; set; }

        /// <summary>
        /// Gets or sets the type of the server detail.
        /// </summary>
        /// <value>
        /// The type of the server detail.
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
        /// Gets or sets the use alternative user identification.
        /// </summary>
        /// <value>
        /// The use alternative user identification.
        /// </value>
        public bool? UseAlternativeUserIdentification { get; set; }

        /// <summary>
        /// Gets or sets the company email suffixes.
        /// </summary>
        /// <value>
        /// The company email suffixes.
        /// </value>
        public ICollection<CompanyEmailSuffix> CompanyEmailSuffixes { get; set; }

        /// <summary>
        /// Gets or sets the company ips.
        /// </summary>
        /// <value>
        /// The company ips.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ips")]
        public ICollection<CompanyIp> CompanyIps { get; set; }

        /// <summary>
        /// Gets or sets the sso password generation.
        /// </summary>
        /// <value>
        /// The sso password generation.
        /// </value>
        public string SsoPasswordGeneration { get; set; }

        /// <summary>
        /// Gets or sets the logged in user identifier.
        /// </summary>
        /// <value>
        /// The logged in user identifier.
        /// </value>
        public int? LoggedInUserId { get; set; }

        /// <summary>
        /// Gets or sets the customer sso  configuration detail.
        /// </summary>
        /// <value>
        /// The customer sso configuration detail.
        /// </value>
        public CustomerSsoConfiguration CustomerSsoConfiguration { get; set; }

        /// <summary>
        /// Gets or sets the URL code.
        /// </summary>
        /// <value>
        /// The URL code.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string UrlCode { get; set; }

    }
}
