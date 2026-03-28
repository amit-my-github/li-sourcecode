using System.Runtime.Serialization;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Aes256CbcData class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Cbc")]
    [DataContract(Name = "")]
    public class Aes256CbcData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the issuer.
        /// </summary>
        /// <value>
        /// The issuer.
        /// </value>
        [DataMember(Name = "iss")]
        public string Issuer { get; set; }

        /// <summary>
        /// Gets or sets the issue.
        /// </summary>
        /// <value>
        /// The issue.
        /// </value>
        [DataMember(Name = "iat")]
        public long Issue { get; set; }

        /// <summary>
        /// Gets or sets the location.
        /// </summary>
        /// <value>
        /// The location.
        /// </value>
        [DataMember(Name = "locale")]
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        [DataMember(Name = "user_name")]
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        [DataMember(Name = "user_company")]
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        [DataMember(Name = "user_identifier")]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the NBF.
        /// </summary>
        /// <value>
        /// The NBF.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nbf")]
        [DataMember(Name = "nbf")]
        public long Nbf { get; set; }

        /// <summary>
        /// Gets or sets the expire.
        /// </summary>
        /// <value>
        /// The expire.
        /// </value>
        [DataMember(Name = "exp")]
        public long Expire { get; set; }

        #endregion
    }
}