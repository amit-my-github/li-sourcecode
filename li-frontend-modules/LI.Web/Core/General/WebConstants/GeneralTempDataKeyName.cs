namespace LI.Web.Core.General.WebConstants
{
    /// <summary>
    /// General temporary data key name class
    /// </summary>
    public static class GeneralTempDataKeyName
    {
        #region Member variables

        #region Common

        /// <summary>
        /// The registration captcha code
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha")]
        public const string RegistrationCaptchaCode = "RegistrationCaptchaCode";

        /// <summary>
        /// The forgot password captcha code
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha")]
        public const string ForgotPasswordCaptchaCode = "ForgotPasswordCaptchaCode";

        /// <summary>
        /// The university detail saml email
        /// </summary>
        public const string SamlEmail = "SAML_Email";

        /// <summary>
        /// The university detail saml full name
        /// </summary>
        public const string SamlFullName = "SAML_FullName";

        /// <summary>
        /// The validate email domain
        /// </summary>
        public const string ValidateEmailDomain = "Validate_Email_Domain";

        #endregion

        #region User Information

        /// <summary>
        /// The  is application redirect
        /// </summary>
        public const string IsAppRedirect = "IsAppRedirect";

        /// <summary>
        /// The user information from query string
        /// </summary>
        public const string UserInformationFromQueryString = "FromQueryString";

        #endregion

        #region Home Controller

        /// <summary>
        /// The terms accepted
        /// </summary>
        public const string TermsAccepted = "TermsAccepted";

        /// <summary>
        /// The user profile
        /// </summary>
        public const string UserProfile = "UserProfile";

        /// <summary>
        /// The sso result
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public const string SsoResult = "SsoResult";

        /// <summary>
        /// The site selection
        /// </summary>
        public const string SiteSelection = "SiteSelection";

        #endregion

        #region SearchResult

        /// <summary>
        /// The advance filters
        /// </summary>
        public const string AdvanceFilters = "AdvanceFilters";

        /// <summary>
        /// The action message
        /// </summary>
        public const string ActionMessage = "ActionMessage";

        /// <summary>
        /// The similar document chunk ids
        /// </summary>
        public const string SimilarDocumentChunkIds = "SimilarDocumentChunkIds";

        #endregion

        #region ChangePassword

        /// <summary>
        /// The change password done
        /// </summary>
        public const string ChangePasswordDone = "ChangePasswordDone";

        #endregion

        #region AccessRight

        /// <summary>
        /// The user deviation access codes
        /// </summary>
        public const string UserDeviationAccessCodes = "UserDeviationAccessCodes";

        #endregion

        #region AcademicBookshop

        /// <summary>
        /// The checkout page token
        /// </summary>
        public const string CheckoutPageToken = "CheckoutPageToken";

        #endregion

        #region MoveToAlumni

        /// <summary>
        /// The move to alumni company success
        /// </summary>
        public const string MoveToAlumniCompanySuccess = "MoveToAlumniCompanySuccess";

        /// <summary>
        /// The cancel move to alumni company success
        /// </summary>
        public const string CancelMoveToAlumniCompanySuccess = "CancelMoveToAlumniCompanySuccess";

        #endregion

        #region Nps

        /// <summary>
        /// The NPS email unsubscribed success
        /// </summary>
        public const string NpsEmailUnsubscribedSuccess = "NpsEmailUnsubscribedSuccess";

        /// <summary>
        /// The NPS email unsubscribed failure
        /// </summary>
        public const string NpsEmailUnsubscribedFailure = "NpsEmailUnsubscribedFailure";

        #endregion

        #region Query assistant

        /// <summary>
        /// The query assistant configuration success
        /// </summary>
        public const string QueryAssistantConfigurationSuccess = "QueryAssistantConfigurationSuccess";

        /// <summary>
        /// The query assistant configuration warning
        /// </summary>
        public const string QueryAssistantConfigurationWarning = "QueryAssistantConfigurationWarning";

        /// <summary>
        /// The automatic open query assistant
        /// </summary>
        public const string AutoOpenQueryAssistant = "AutoOpenQueryAssistant";

        #endregion

        #endregion
    }
}
