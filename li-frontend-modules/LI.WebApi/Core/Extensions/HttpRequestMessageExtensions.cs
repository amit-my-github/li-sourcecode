using Microsoft.Owin;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;

namespace LI.WebApi.Core.Extensions
{
    /// <summary>
    /// Extends the HttpRequestMessage collection
    /// </summary>
    public static class HttpRequestMessageExtensions
    {
        #region Member variables

        /// <summary>
        /// The ms HTTP context
        /// </summary>
        private const string MsHttpContext = "MS_HttpContext";

        /// <summary>
        /// The ms owin context
        /// </summary>
        private const string MsOwinContext = "MS_OwinContext";

        /// <summary>
        /// The HTTP context base namespace
        /// </summary>
        public const string HttpContextBaseNamespace = "System.Web.HttpContextBase";

        #endregion

        #region Methods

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
            return !request.Headers.TryGetValues(key, out IEnumerable<string> keys) ? null : keys.First();
        }

        /// <summary>
        /// Gets the server variable.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="name">The name.</param>
        /// <returns>Returns value of server variable</returns>
        public static string GetServerVariable(this HttpRequestMessage request, string name)
        {
            if (request.Properties.ContainsKey(MsHttpContext))
            {
                return ((HttpContextBase)request.Properties[MsHttpContext])?.Request.ServerVariables[name];
            }
            if (request.Properties.ContainsKey(MsOwinContext))
            {
                var httpContextWrapper = ((OwinContext) request.Properties[MsOwinContext]).Get<HttpContextBase>(HttpContextBaseNamespace);
                return httpContextWrapper?.Request.ServerVariables[name];
            }
            return null;
        }

        /// <summary>
        /// Gets the user host address.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns user host address</returns>
        public static string GetUserHostAddress(this HttpRequestMessage request)
        {
            if (request.Properties.ContainsKey(MsHttpContext))
            {
                return ((HttpContextBase)request.Properties[MsHttpContext])?.Request.UserHostAddress;
            }
            if (request.Properties.ContainsKey(MsOwinContext))
            {
                var httpContextWrapper = ((OwinContext)request.Properties[MsOwinContext]).Get<HttpContextBase>(HttpContextBaseNamespace);
                return httpContextWrapper?.Request.UserHostAddress;
            }
            return null;
        }

        #endregion
    }
}