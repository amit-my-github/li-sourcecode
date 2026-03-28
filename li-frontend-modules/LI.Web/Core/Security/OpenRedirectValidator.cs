using System.Web;

namespace LI.Web.Core.Security
{
    /// <summary>
    /// Open redirect validator class
    /// </summary>
    public static class OpenRedirectValidator
    {
        #region Methods

        /// <summary>
        /// Parses the URL for open redirect vulnerability.
        /// </summary>
        /// <param name="httpRequest">The HTTP request.</param>
        /// <param name="redirectUrl">The redirect URL.</param>
        /// <returns>
        /// Returns redirect url back if it is safe for redirect; otherwise empty string
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        public static string ParseUrl(HttpRequestBase httpRequest, string redirectUrl)
        {
            return Infrastructure.Security.OpenRedirectValidator.IsValidUrl(httpRequest.Url, redirectUrl) ? redirectUrl : string.Empty;
        }

        #endregion
    }
}