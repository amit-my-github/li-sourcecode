using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Application user dto class
    /// </summary>
    /// <seealso cref="AppUser" />
    [Serializable]
    public class AppUserDTO : AppUser
    {
        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow internal content.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow internal content; otherwise, <c>false</c>.
        /// </value>
        public bool AllowInternalContent { get; set; }

        /// <summary>
        /// Gets or sets the is publisher.
        /// </summary>
        /// <value>
        /// The is publisher.
        /// </value>
        public bool? IsPublisher { get; set; }

        /// <summary>
        /// Gets or sets the type of the company.
        /// </summary>
        /// <value>
        /// The type of the company.
        /// </value>
        public string CompanyType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether use alternative user identification.
        /// </summary>
        /// <value>
        ///   <c>true</c> if use alternative user identification; otherwise, <c>false</c>.
        /// </value>
        public bool UseAlternativeUserIdentification { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow self service.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow self service; otherwise, <c>false</c>.
        /// </value>
        public bool AllowSelfService { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is update sso user last activate date.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is update sso user last activate date; otherwise, <c>false</c>.
        /// </value>
        public bool IsUpdateSsoUserLastActivateDate { get; set; }

        /// <summary>
        /// Gets or sets the maximum users.
        /// </summary>
        /// <value>
        /// The maximum users.
        /// </value>
        public int MaxUsers { get; set; }

        /// <summary>
        /// Gets or sets the user count.
        /// </summary>
        /// <value>
        /// The user count.
        /// </value>
        public int UserCount { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is mail to admins.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is mail to admins; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "IsMail")]
        public bool IsMailtoAdmins { get; set; }

        /// <summary>
        /// Gets or sets the type of the subscription.
        /// </summary>
        /// <value>
        /// The type of the subscription.
        /// </value>
        public string SubscriptionType { get; set; }

        /// <summary>
        /// Gets or sets the sso password generation.
        /// </summary>
        /// <value>
        /// The sso password generation.
        /// </value>
        public string SsoPasswordGeneration { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow library catalog.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow library catalog; otherwise, <c>false</c>.
        /// </value>
        public bool AllowLibraryCatalog { get; set; }

        /// <summary>
        /// Gets or sets the admin user identifier.
        /// </summary>
        /// <value>
        /// The admin user identifier.
        /// </value>
        public int? AdminUserId { get; set; }

        /// <summary>
        /// Gets or sets the company contract start.
        /// </summary>
        /// <value>
        /// The company contract start.
        /// </value>
        public DateTime CompanyContractStart { get; set; }

        /// <summary>
        /// Gets or sets the company contract end.
        /// </summary>
        /// <value>
        /// The company contract end.
        /// </value>
        public DateTime? CompanyContractEnd { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether it allows access to content API.
        /// </summary>
        /// <value>
        ///   <c>true</c> if it allows access to content API; otherwise, <c>false</c>.
        /// </value>
        public bool AllowAccessToContentApi { get; set; }

        /// <summary>
        /// Gets or sets the access rights.
        /// </summary>
        /// <value>
        /// The access rights.
        /// </value>
        public string AccessRights { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether company allow to login via automatic login token.
        /// </summary>
        /// <value>
        ///   <c>true</c> if company allow to login via automatic login token; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public bool AllowToLoginViaAutoLoginToken { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow to generate automatic book code.
        /// </summary>
        /// <value>
        /// True, if this instance is allow to generate automatic book code; otherwise, False.
        /// </value>
        public bool IsAllowToGenerateAutomaticBookCode { get; set; }

        /// <summary>
        /// Gets or sets the book code start value.
        /// </summary>
        /// <value>
        /// The book code start value.
        /// </value>
        public int? BookCodeStartValue { get; set; }

        /// <summary>
        /// Gets or sets the account manager.
        /// </summary>
        /// <value>
        /// The account manager.
        /// </value>
        public string AccountManager { get; set; }
    }
}
