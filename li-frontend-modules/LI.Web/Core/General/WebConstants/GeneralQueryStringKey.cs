namespace LI.Web.Core.General.WebConstants
{
    /// <summary>
    /// QueryString keys for GeneratePassword
    /// </summary>
    public static class GeneralQueryStringKey
    {
        #region Change Password

        /// <summary>
        /// The change password new user
        /// </summary>
        public const string ChangePasswordNewUser = "newuser";

        # endregion

        #region University Detail

        /// <summary>
        /// The university detail create
        /// </summary>
        public const string UniversityDetailCreate = "create";

        /// <summary>
        /// The university detail should use alternative user identifier
        /// </summary>
        public const string UniversityDetailShouldUseAlternativeUserId = "shouldusealternativeuserid";

        /// <summary>
        /// The email domain invalid
        /// </summary>
        public const string EmailDomainInvalid = "emailDomainInvalid";

        #endregion 

        #region Common Error Page QueryString

        /// <summary>
        /// The error type
        /// </summary>
        public const string ErrorType = "type";

        #endregion

        #region Email Verified
        
        /// <summary>
        /// The email verified token
        /// </summary>
        public const string EmailVerifiedToken = "token";

        /// <summary>
        /// The user email
        /// </summary>
        public const string UserEmail = "email";
        
        #endregion

        #region Home

        /// <summary>
        /// The home log off
        /// </summary>
        public const string HomeLogOff = "logoff";
        
        /// <summary>
        /// The home done
        /// </summary>
        public const string HomeDone = "done";
        /// <summary>
        /// The home ignore automatic sso
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public const string HomeIgnoreAutoSso = "ignoreautosso";
        /// <summary>
        /// The home sso test
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public const string HomeSsoTest = "ssotest";

        /// <summary>
        /// The in error resource NOTE: Query string name is case sensitive
        /// </summary>
        public const string InErrorResource = "InErrorResource";

        /// <summary>
        /// The partner idp identifier NOTE: Query string name is case sensitive
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Idp")]
        public const string PartnerIdpId = "PartnerIdpId";

        /// <summary>
        /// The target resource NOTE: Query string name is case sensitive
        /// </summary>
        public const string TargetResource = "TargetResource";

        /// <summary>
        /// The home remember
        /// </summary>
        public const string HomeRemember = "remember";

        /// <summary>
        /// The home open token
        /// </summary>
        public const string HomeOpenToken = "opentoken";

        /// <summary>
        /// The return URL
        /// </summary>
        public const string ReturnUrl = "returnurl";
        
        #endregion

        #region Law browser

        /// <summary>
        /// The document identifier
        /// </summary>
        public const string DocId = "docid";

        /// <summary>
        /// The law identifier
        /// </summary>
        public const string LawId = "lawid";

        /// <summary>
        /// The is law
        /// </summary>
        public const string IsLaw = "islaw";

        #endregion

        #region Auto logon token
        
        /// <summary>
        /// The automatic log on token
        /// </summary>
        public const string AutoLogOnToken = "alt";

        /// <summary>
        /// The sso email
        /// </summary>
        public const string SsoEmail = "ssoemail";

        /// <summary>
        /// The sso
        /// </summary>
        public const string Sso = "sso";

        #endregion
    }
}