using System;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// User detail class
    /// </summary>
    public class UserDetails
    {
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
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the telephone.
        /// </summary>
        /// <value>
        /// The telephone.
        /// </value>
        public string Telephone { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The admin status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the isfree flag.
        /// </summary>
        /// <value>
        /// The isfree flag.
        /// </value>
        public bool IsFree { get; set; }

        /// <summary>
        /// Gets or sets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Gets or sets the session status.
        /// </summary>
        /// <value>
        /// The session status.
        /// </value>
        public string SessionStatus { get; set; }

        /// <summary>
        /// Gets or sets the isignore flag status.
        /// </summary>
        /// <value>
        /// The isignore flag status.
        /// </value>
        public bool IsIgnoreSso { get; set; }

        /// <summary>
        /// Gets or sets the includeinmailings flag status.
        /// </summary>
        /// <value>
        /// The includeinmailings flag status.
        /// </value>
        public bool IncludeInMailings { get; set; }

        /// <summary>
        /// Gets or sets the function area.
        /// </summary>
        /// <value>
        /// The function area.
        /// </value>
        public string FunctionArea { get; set; }

        /// <summary>
        /// Gets or sets the last login date.
        /// </summary>
        /// <value>
        /// The last login date.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public DateTime? LastLoginDate { get; set; }

        /// <summary>
        /// Gets or sets the company type.
        /// </summary>
        /// <value>
        /// The company type.
        /// </value>
        public string CompanyType { get; set; }

        /// <summary>
        /// Gets or sets the company name.
        /// </summary>
        /// <value>
        /// The company name.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the alternative user identifier.
        /// </summary>
        /// <value>
        /// The alternative user identifier.
        /// </value>
        public bool UseAlternativeUserIdentification { get; set; }

        /// <summary>
        /// Gets or sets the alternative userid.
        /// </summary>
        /// <value>
        /// The alternative userid.
        /// </value>
        public string AlternativeUserId { get; set; }

        /// <summary>
        /// Gets or sets a value user guid.
        /// </summary>
        /// <value>
        /// The user guid.
        /// </value>
        public string UserGuid { get; set; }

        /// <summary>
        /// Gets or sets the subscriptiontype.
        /// </summary>
        /// <value>
        /// The subscriptiontype.
        /// </value>
        public string SubscriptionType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [sso exist].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [sso exist]; otherwise, <c>false</c>.
        /// </value>
        public bool SsoExist { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [allow password generation].
        /// </summary>
        /// <value>
        /// <c>true</c> if [allow password generation]; otherwise, <c>false</c>.
        /// </value>
        public bool AllowPasswordGeneration { get; set; }

        /// <summary>
        /// Gets or sets the logged in user identifier.
        /// </summary>
        /// <value>
        /// The logged in user identifier.
        /// </value>
        public int? LoggedInUserId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is sso.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is sso; otherwise, <c>false</c>.
        /// </value>
        public bool IsSso { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is university user.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is university user; otherwise, <c>false</c>.
        /// </value>
        public bool IsUniversityUser { get; set; }

        /// <summary>
        /// Gets or sets the active status.
        /// </summary>
        /// <value>
        /// The active status.
        /// </value>
        public string ActiveStatus { get; set; }

        /// <summary>
        /// Gets or sets the saml subject.
        /// </summary>
        /// <value>
        /// The saml subject.
        /// </value>
        public string SamlSubject { get; set; }

        /// <summary>
        /// Gets or sets the log on count.
        /// </summary>
        /// <value>
        /// The log on count.
        /// </value>
        public int LogOnCount { get; set; }

        /// <summary>
        /// Gets or sets the mark deleted.
        /// </summary>
        /// <value>
        /// The mark deleted.
        /// </value>
        public string MarkDeleted { get; set; }

        /// <summary>
        /// Gets or sets the API secret key.
        /// </summary>
        /// <value>
        /// The API secret key.
        /// </value>
        public string ApiSecretKey { get; set; }

        /// <summary>
        /// Gets or sets the use user level password generation.
        /// </summary>
        /// <value>
        /// The use user level password generation.
        /// </value>
        public bool? UseUserLevelPasswordGeneration { get; set; }

        /// <summary>
        /// Gets or sets the is allow user level password generation.
        /// </summary>
        /// <value>
        /// The is allow user level password generation.
        /// </value>
        public bool? IsAllowUserLevelPasswordGeneration { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enable email address.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is enable email address; otherwise, <c>false</c>.
        /// </value>
        public bool IsEnableEmailAddress { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow save and new.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow save and new; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowSaveAndNew { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is import user.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is import user; otherwise, <c>false</c>.
        /// </value>
        public bool IsImportUser { get; set; }

        /// <summary>
        /// Gets or sets the sso password generation.
        /// </summary>
        /// <value>
        /// The sso password generation.
        /// </value>
        public string SsoPasswordGeneration { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is source access right change report send.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is source access right change report send; otherwise, <c>false</c>.
        /// </value>
        public bool IsSourceAccessRightChangeReportSend { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is self register.
        /// </summary>
        /// <value>
        /// Returns true if this instance is self register otherwise false.
        /// </value>
        public bool IsSelfRegister { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets last activity date.
        /// </summary>
        /// <value>
        /// The last activity date.
        /// </value>
        public DateTime? LastActivityDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow API access to deactivated user.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow API access to deactivated user; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowApiAccessToDeactivatedUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is excluded user from deactivation.
        /// </summary>
        /// <value>
        /// <c>true</c> if this is excluded user from deactivation; otherwise false.
        /// </value>
        public bool IsExcludeUserFromDeactivation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow to login using automatic login token.
        /// </summary>
        /// <value>
        ///   true,if allow to login using automatic login token otherwise, false.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public bool AllowToLoginViaAutoLoginToken { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow to generate automatic login token.
        /// </summary>
        /// <value>
        ///   true, if allow to generate automatic login token otherwise, false.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public bool AllowToGenerateAutoLoginToken { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow to create account via API.
        /// </summary>
        /// <value>
        ///   true, if allow to create account via API otherwise, false.
        /// </value>
        public bool AllowToCreateAccountViaApi { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is automatic login user create request.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is automatic login user create request; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public bool IsAutoLoginUserCreateRequest { get; set; }

        /// <summary>
        /// Gets or sets the education person affiliation.
        /// </summary>
        /// <value>
        /// The education person affiliation.
        /// </value>
        public string EducationPersonAffiliation { get; set; }

        /// <summary>
        /// Gets or sets the type of the university employee.
        /// </summary>
        /// <value>
        /// The type of the university employee.
        /// </value>
        public string UniversityEmployeeType { get; set; }

    }
}