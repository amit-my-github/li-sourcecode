using LI.Web.Core.Configuration;
using LI.Web.Core.General;
using System;
using System.Web;

namespace LI.Web.Core.Security
{
    /// <summary>
    /// Session fixation validator class
    /// </summary>
    public static class SessionFixationValidator
    {
        #region Methods

        /// <summary>
        /// Sets the session fixation token.
        /// </summary>
        /// <param name="context">The http context.</param>
        public static void SetToken(HttpContextBase context)
        {
            if (context == null || ConfigurationParameter.DisableSessionFixationValidation)
            {
                return;
            }
            var token = GetToken();
            SessionManager.SessionFixationToken = token;
            CookieManager.AddSessionFixationToken(token);
        }

        /// <summary>
        /// Determines whether [is valid session fixation token] [in the specified context].
        /// </summary>
        /// <param name="context">The http context.</param>
        /// <returns>Return true if valid; otherwise false</returns>
        public static bool IsValidToken(HttpContextBase context)
        {
            return (context == null || ConfigurationParameter.DisableSessionFixationValidation) || string.Equals(SessionManager.SessionFixationToken, CookieManager.SessionFixationToken, StringComparison.Ordinal);
        }

        /// <summary>
        /// Determines whether [is session fixation mechanism set] [in the specified context].
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns>Return true if set; otherwise false</returns>
        public static bool IsSessionFixationMechanismSet(HttpContextBase context)
        {
            return (context == null || ConfigurationParameter.DisableSessionFixationValidation) || (!string.IsNullOrWhiteSpace(SessionManager.SessionFixationToken) && !string.IsNullOrWhiteSpace(CookieManager.SessionFixationToken));
        }

        /// <summary>
        /// Determines whether [is session fixation cookie set] [the specified context].
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns>Return true if set; otherwise false</returns>
        public static bool IsSessionFixationCookieSet(HttpContextBase context)
        {
            return (context != null && !ConfigurationParameter.DisableSessionFixationValidation) && !string.IsNullOrWhiteSpace(CookieManager.SessionFixationToken);
        }

        /// <summary>
        /// Gets the token.
        /// </summary>
        /// <returns>
        /// Returns fixation token
        /// </returns>
        private static string GetToken()
        {
            return Guid.NewGuid().ToString();
        }

        #endregion
    }
}