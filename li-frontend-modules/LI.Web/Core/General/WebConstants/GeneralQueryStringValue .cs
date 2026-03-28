namespace LI.Web.Core.General.WebConstants
{
    /// <summary>
    /// General Query String Value Class
    /// </summary>
    public static class GeneralQueryStringValue
    {
        #region Error QueryString Type

        /// <summary>
        /// The invalid query string
        /// </summary>
        public const string InvalidQueryString = "InvalidQueryStringValue";

        /// <summary>
        /// The sso mandatory field missing
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public const string HomeSsoMandatoryFieldMissing = "SsoMandatoryFieldsMissing";

        /// <summary>
        /// The sso invalid company code
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public const string HomeSsoInvalidCompanyCode = "SsoInvalidCompanyCode";

        /// <summary>
        /// The sso log on error
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public const string HomeSsoLogOnError = "SsoLoginError";

        /// <summary>
        /// The sso unknown company
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public const string SsoUnknownCompany = "SsoUnknownCompany";


        /// <summary>
        /// The saml publisher sso error
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public const string SamlPublisherSsoError = "SAMLPublisherSsoError";

        /// <summary>
        /// The sso access denied error detail
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public const string HomeSsoAccessDeniedError = "ACCESS_DENIED";

        /// <summary>
        /// The sso employee not valid error detail
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public const string HomeSsoInvalidEmployeeError = "SURF_NOT_STUDENT_OR_EMPLOYEE";
        
        /// <summary>
        /// The not found or no access
        /// </summary>
        public const string NotFoundOrNoAccess = "NotFoundOrNoAccess";

        /// <summary>
        /// The invalid permalink url
        /// </summary>
        public const string InvalidPermalinkUrl = "InvalidParmalinkUrl";

        /// <summary>
        /// The replay alert denied
        /// </summary>
        public const string ReplayAlertDenied = "ReplayAlertDenied";

        /// <summary>
        /// The replay data unavailable
        /// </summary>
        public const string ReplayAlertDataUnavailable = "ReplayAlertDataUnavailable";
        
        /// <summary>
        /// The 'no-access' on a resource representation 
        /// </summary>
        public const string NoAccess = "NoAccess";

        /// <summary>
        /// The sso email domain invalid
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public const string SsoEmailDomainInvalid = "SsoEmailDomainInvalid";

        /// <summary>
        /// The sso automatic create not allowed to alumni company user
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public const string SsoAutoCreateNotAllowedToAlumniCompanyUser = "SsoAutoCreateNotAllowedToAlumniCompanyUser";

        #endregion
    }
}