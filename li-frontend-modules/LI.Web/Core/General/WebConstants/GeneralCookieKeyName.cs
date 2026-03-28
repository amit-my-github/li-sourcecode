namespace LI.Web.Core.General.WebConstants
{

    /// <summary>
    /// General cookie key name class
    /// </summary>
    public static class GeneralCookieKeyName
    {
        #region Member variables

        /// <summary>
        /// The user log off
        /// </summary>
        public const string UserLogOff = "UserLogOff";

        /// <summary>
        /// The li logon
        /// </summary>
        public const string LILogOn = "LILogOn";

        /// <summary>
        /// The sso user
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public const string SsoUser = "Sso";

        /// <summary>
        /// The alt user identifier
        /// </summary>
        public const string AltUserId = "AltUserId";

        /// <summary>
        /// The li visitor
        /// </summary>
        public const string LIVisitor = "li.visitor";

        /// <summary>
        /// The session cookie name
        /// </summary>
        public const string SessionCookieName = "ASP.NET_SessionId";

        /// <summary>
        /// The session fixation token
        /// </summary>
        public const string SessionFixationToken = "sf_token";

        /// <summary>
        /// The li remember me
        /// </summary>
        public const string LIRememberMe = "li.rememberme_v2";

        /// <summary>
        /// The culture code
        /// </summary>
        public const string CultureCode = "li.culturecode";

        /// <summary>
        /// The li remember email
        /// </summary>
        public const string LIRememberEmail = "li.rememberemail";
        
        /// <summary>
        /// The multiple sessions token
        /// </summary>
        public const string MultipleSessionsToken = "li.ms_token";

        #endregion
    }

}