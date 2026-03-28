using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Automatic log on request class
    /// </summary>
    public class AutoLogOnRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoLogOnRequest"/> class.
        /// </summary>
        public AutoLogOnRequest()
        {
            SamlExtraData = new Dictionary<string, string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether sync is required.
        /// </summary>
        /// <value>
        ///   <c>true</c> if sync is required; otherwise, <c>false</c>.
        /// </value>
        public bool IsSyncRequired { get; set; }

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the full name.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        public string FullName { get; set; }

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
        /// Gets or sets a value indicating whether this is sso log on.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this is sso log on; otherwise, <c>false</c>.
        /// </value>
        public bool IsSsoLogOn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is in office.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this is in office; otherwise, <c>false</c>.
        /// </value>
        public bool IsInOffice { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is university company.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this is university company; otherwise, <c>false</c>.
        /// </value>
        public bool IsUniversityCompany { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is log on cookie based.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this is log on cookie based; otherwise, <c>false</c>.
        /// </value>
        public bool IsLogOnCookieBased { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether use alternative user identifier.
        /// </summary>
        /// <value>
        ///   <c>true</c> if use alternative user identifier; otherwise, <c>false</c>.
        /// </value>
        public bool UseAlternativeUserId { get; set; }

        /// <summary>
        /// Gets or sets the alternative user identifier.
        /// </summary>
        /// <value>
        /// The alternative user identifier.
        /// </value>
        public string AlternativeUserId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int? UserId { get; set; }

        /// <summary>
        /// Gets the saml extra data.
        /// </summary>
        /// <value>
        /// The saml extra data.
        /// </value>
        public IDictionary<string, string> SamlExtraData { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether update log on count.
        /// </summary>
        /// <value>
        ///   <c>true</c> if update log on count; otherwise, <c>false</c>.
        /// </value>
        public bool UpdateLogOnCount { get; set; }

        /// <summary>
        /// Gets or sets the education person affiliation.
        /// </summary>
        /// <value>
        /// The education person affiliation.
        /// </value>
        public string EducationPersonAffiliation { get; set; }

        #endregion
    }
}
