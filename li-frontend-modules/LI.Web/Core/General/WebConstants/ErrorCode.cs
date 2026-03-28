namespace LI.Web.Core.General.WebConstants
{

    /// <summary>
    /// Error code class
    /// </summary>
    public static class ErrorCode
    {
        #region Constants

        /// <summary>
        /// The automatic login invalid token
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public const string AutoLoginInvalidToken = "AutoLoginInvalidToken";

        /// <summary>
        /// The automatic login token expired
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public const string AutoLoginTokenExpired = "AutoLoginTokenExpired";

        /// <summary>
        /// The automatic login invalid target URL
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public const string AutoLoginInvalidTargetUrl = "AutoLoginInvalidTargetUrl";

        /// <summary>
        /// The automatic login invalid request
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public const string AutoLoginInvalidRequest = "AutoLoginInvalidRequest";

        /// <summary>
        /// The unauthorized attempt of automatic login request
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public const string UnauthorizedAttemptOfAutoLoginRequest = "UnauthorizedAttemptOfAutoLoginRequest";

        /// <summary>
        /// The order confirmation invalid request
        /// </summary>
        public const string OrderConfirmationInvalidRequest = "OrderConfirmationInvalidRequest";
        
        /// <summary>
        /// The order confirmation requested data has been altered
        /// </summary>
        public const string OrderConfirmationRequestedDataHasBeenAltered = "OrderConfirmationRequestedDataHasBeenAltered";

        /// <summary>
        /// The order confirmation duration elapsed
        /// </summary>
        public const string OrderConfirmationDurationElapsed = "OrderConfirmationDurationElapsed";

        /// <summary>
        /// The order confirmation already acknowledged
        /// </summary>
        public const string OrderConfirmationAlreadyAcknowledged = "OrderConfirmationAlreadyAcknowledged";

        /// <summary>
        /// The sso automatic create not allowed to alumni company user
        /// </summary>
        public const string SsoAutoCreateNotAllowedToAlumniCompanyUser = "SsoAutoCreateNotAllowedToAlumniCompanyUser";

        #endregion
    }
}