using System;

namespace LI.Web.Infrastructure.Security
{
    /// <summary>
    /// Open redirect validator class
    /// </summary>
    public static class OpenRedirectValidator
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified request URL is valid or not.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="redirectUrl">The redirect URL.</param>
        /// <returns>Return true if valid url; otherwise false</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
        public static bool IsValidUrl(Uri requestUrl, string redirectUrl)
        {
            if (string.IsNullOrWhiteSpace(redirectUrl))
            {
                return false;
            }

            Uri absoluteUri;
            if (Uri.TryCreate(redirectUrl, UriKind.Absolute, out absoluteUri) && requestUrl != null)
            {
                return string.Equals(requestUrl.Host, absoluteUri.Host, StringComparison.OrdinalIgnoreCase);
            }
            return !redirectUrl.StartsWith("http:", StringComparison.OrdinalIgnoreCase)
                   && !redirectUrl.StartsWith("https:", StringComparison.OrdinalIgnoreCase)
                   && Uri.IsWellFormedUriString(redirectUrl, UriKind.Relative)
                   && ((redirectUrl[0] == '/' && (redirectUrl.Length == 1 || (redirectUrl[1] != '/' && redirectUrl[1] != '\\'))) || (redirectUrl.Length > 1 && redirectUrl[0] == '~' && redirectUrl[1] == '/'));
        }

        #endregion
    }
}
