using System;

namespace LI.BusinessLayer.User.Data
{
    /// <summary>
    /// User verification result class
    /// </summary>
    public class UserVerificationResult
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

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
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the full name.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        public string FullName { get; set; }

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
        /// Gets or sets the telephone.
        /// </summary>
        /// <value>
        /// The telephone.
        /// </value>
        public string Telephone { get; set; }

        /// <summary>
        /// Gets or sets the saml subject.
        /// </summary>
        /// <value>
        /// The saml subject.
        /// </value>
        public string SamlSubject { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is sso password generated.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is sso password generated; otherwise, <c>false</c>.
        /// </value>
        public bool IsSsoPasswordGenerated { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow self service.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is allow self service; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowSelfService { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is bypass sso.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is bypass sso; otherwise, <c>false</c>.
        /// </value>
        public bool IsBypassSso { get; set; }

        /// <summary>
        /// Gets or sets the last log on.
        /// </summary>
        /// <value>
        /// The last log on.
        /// </value>
        public DateTime? LastLogOn { get; set; }

        /// <summary>
        /// Gets or sets the current log on.
        /// </summary>
        /// <value>
        /// The current log on.
        /// </value>
        public DateTime? CurrentLogOn { get; set; }

        /// <summary>
        /// Gets or sets the type of the subscription.
        /// </summary>
        /// <value>
        /// The type of the subscription.
        /// </value>
        public string SubscriptionType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow user level password generation.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is allow user level password generation; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowUserLevelPasswordGeneration { get; set; }

        /// <summary>
        /// Gets or sets the sso password generation.
        /// </summary>
        /// <value>
        /// The sso password generation.
        /// </value>
        public string SsoPasswordGeneration { get; set; }

        /// <summary>
        /// Gets or sets the alternative user identifier.
        /// </summary>
        /// <value>
        /// The alternative user identifier.
        /// </value>
        public string AlternativeUserId { get; set; }

        /// <summary>
        /// Gets or sets the first log on.
        /// </summary>
        /// <value>
        /// The first log on.
        /// </value>
        public DateTime? FirstLogOn { get; set; }

        /// <summary>
        /// Gets or sets the type of the affiliation.
        /// </summary>
        /// <value>
        /// The type of the affiliation.
        /// </value>
        public string AffiliationType { get; set; }

        #endregion
    }
}
