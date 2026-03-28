using Microsoft.Owin;
using System.Web;

namespace LI.WebApi.Core.Extensions
{
  /// <summary>
  /// Owin request extensions class
  /// </summary>
  public static class OwinRequestExtensions
    {
        #region Methods

        /// <summary>
        /// Returns an individual HTTP Header value
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns value of specified header.
        /// </returns>
        public static string GetHeader(this IOwinRequest request, string key)
        {
            return !request.Headers.TryGetValue(key, out string[] keys) ? null : keys[0];
        }

        /// <summary>
        /// Gets the server variable.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns server variable
        /// </returns>
        public static string GetServerVariable(this IOwinRequest request, string name)
        {
            if (request.Environment != null &&  request.Environment.ContainsKey(HttpRequestMessageExtensions.HttpContextBaseNamespace))
            {
                var httpContextWrapper = request.Environment[HttpRequestMessageExtensions.HttpContextBaseNamespace] as HttpContextWrapper;
                if (httpContextWrapper?.Request.ServerVariables != null)
                {
                    return httpContextWrapper.Request.ServerVariables[name];
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the user host address.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns user host address
        /// </returns>
        public static string GetUserHostAddress(this IOwinRequest request)
        {
            if (request.Environment != null && request.Environment.ContainsKey(HttpRequestMessageExtensions.HttpContextBaseNamespace))
            {
                var httpContextWrapper = request.Environment[HttpRequestMessageExtensions.HttpContextBaseNamespace] as HttpContextWrapper;
                return httpContextWrapper?.Request.UserHostAddress;
            }
            return null;
        }

        #endregion
    }
}