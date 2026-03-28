using LI.Core.Extensions;
using System;
using System.Globalization;
using System.Linq;

namespace LI.Core.Net
{
    /// <summary>
    /// URL provider class
    /// </summary>
    public static class UrlProvider
    {
        #region Methods

        /// <summary>
        /// Removes the URL bookmark.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns URL and bookmark.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        public static UrlCleanupResult RemoveUrlBookmark(string url)
        {
            var urlCleanupResult = new UrlCleanupResult { Url = url };
            if (!string.IsNullOrWhiteSpace(url))
            {
                var position = url.IndexOf('#');
                if (position > -1)
                {
                    urlCleanupResult.Bookmark = url.Substring(position, url.Length - position);
                    urlCleanupResult.Url = url.Substring(0, position);
                }
            }
            return urlCleanupResult;
        }

        /// <summary>
        /// Removes the query string by key.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns url after remove key
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        public static string RemoveQueryStringByKey(string url, string key)
        {
            var queryItems = url.ParseQueryString();
            if (queryItems.AllKeys.Contains(key))
            {
                queryItems.Remove(key);
            }
            string pathWithoutQueryString = new Uri(url).GetLeftPart(UriPartial.Path);
            return queryItems.Count > 0 ? string.Format(CultureInfo.InvariantCulture, "{0}?{1}", pathWithoutQueryString, queryItems) : pathWithoutQueryString;
        }
        
        #endregion
    }
}
