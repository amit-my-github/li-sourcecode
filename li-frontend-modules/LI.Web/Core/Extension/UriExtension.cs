using System;

namespace LI.Web.Core.Extension
{
    /// <summary>
    /// URI extension class
    /// </summary>
    public static class UriExtension
    {
        /// <summary>
        /// Gets query-string from the URL
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        public static string ToQueryString(this System.Uri requestUrl)
        {
            return requestUrl.ToString().Substring(requestUrl.ToString().IndexOf("?", StringComparison.OrdinalIgnoreCase) + 1);
        }
    }
}