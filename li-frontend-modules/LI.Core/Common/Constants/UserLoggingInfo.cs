namespace LI.Core.Common.Constants
{
    /// <summary>
    /// User logging info class.
    /// </summary>
    public static class UserLoggingInfo
    {
        #region Constants

        /// <summary>
        /// The remove user
        /// </summary>
        public const string RemoveUser = "Remove user: ";

        /// <summary>
        /// The user identifier
        /// </summary>
        public const string UserId = "[UserID]: ";

        /// <summary>
        /// The user name
        /// </summary>
        public const string UserName = "[User name]: ";

        /// <summary>
        /// The email address
        /// </summary>
        public const string EmailAddress = "[E-mail address]: ";

        /// <summary>
        /// The total paid accounts
        /// </summary>
        public const string TotalPaidAccounts = "[Total paid accounts]: ";

        /// <summary>
        /// The total free accounts
        /// </summary>
        public const string TotalFreeAccounts = "[Total free accounts]: ";

        /// <summary>
        /// The source access right change report send
        /// </summary>
        public const string SourceAccessRightChangeReportSend = "Source access right change report send: ";
        
        /// <summary>
        /// The user created from automatic login token API endpoint
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public const string IsUserCreatedFromAutoLoginTokenApiEndpoint = "[Created from auto login token API endpoint]:";

        /// <summary>
        /// The automatic login token
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public const string AutoLoginToken = "[Token]:";

        /// <summary>
        /// The target URL
        /// </summary>
        public const string TargetUrl = "[Target-URL]:";

        /// <summary>
        /// The message
        /// </summary>
        public const string Message = "[Message]:";

        /// <summary>
        /// The token expired
        /// </summary>
        public const string TokenExpired = "Token expired";

        /// <summary>
        /// The invalid user
        /// </summary>
        public const string InvalidUser = "Invalid user";

        #endregion
    }
}
