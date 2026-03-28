using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;

namespace LI.BusinessApi.Infrastructure
{
    /// <summary>
    /// Extends the HttpRequestMessage collection
    /// </summary>
    public static class HttpRequestMessageExtensions
    {
        #region Member variables

        #endregion
        
        #region Methods
        
        /// <summary>
        /// Returns a dictionary of QueryStrings that's easier to work with than GetQueryNameValuePairs KevValuePairs collection.
        /// If you need to pull a few single values use GetQueryString instead.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Dictionary of QueryStrings
        /// </returns>
        public static Dictionary<string, string> GetQueryStrings(this HttpRequestMessage request)
        {
            return request.GetQueryNameValuePairs()
                          .ToDictionary(kv => kv.Key, kv => kv.Value, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Returns an individual querystring value
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns QueryString value
        /// </returns>
        public static string GetQueryString(this HttpRequestMessage request, string key)
        {
            var queryStrings = request.GetQueryNameValuePairs();
            if (queryStrings == null)
                return null;

            var match = queryStrings.FirstOrDefault(kv => string.Equals(kv.Key, key, StringComparison.OrdinalIgnoreCase));
            return string.IsNullOrWhiteSpace(match.Value) ? null : match.Value;
        }

        /// <summary>
        /// Returns an individual HTTP Header value
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns value of specified header.
        /// </returns>
        public static string GetHeader(this HttpRequestMessage request, string key)
        {
            if (request != null)
            {
                IEnumerable<string> keys;
                return !request.Headers.TryGetValues(key, out keys) ? null : keys.First();
            }
            return null;
        }

        /// <summary>
        /// Retrieves an individual cookie from the cookies collection
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="cookieName">Name of the cookie.</param>
        /// <returns>
        /// Returns value of specified cookie.
        /// </returns>
        public static string GetCookie(this HttpRequestMessage request, string cookieName)
        {
            var cookie = request?.Headers.GetCookies(cookieName).FirstOrDefault();
            return cookie?[cookieName].Value;
        }

        #endregion
    }
}
