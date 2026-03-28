using opentoken;
using opentoken.util;
using System;
using System.Collections;
using System.Web;

namespace LI.Web.Infrastructure.OpenToken
{
    /// <summary>
    /// Open token class
    /// </summary>
    public class OpenTokenManager : IOpenToken
    {
        #region Methods

        /// <summary>
        /// Writes the token.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <param name="properties">The properties.</param>
        /// <param name="httpContext">The HTTP context.</param>
        /// <param name="redirectTo">The redirect to.</param>
        /// <param name="doRedirect">if set to <c>true</c> [do redirect].</param>
        public void WriteToken(string file, IDictionary properties, HttpContextBase httpContext, string redirectTo, bool doRedirect)
        {
            var agent = new Agent(file);
            agent.WriteToken(properties, httpContext != null ? httpContext.ApplicationInstance.Response : null, new UrlHelper(redirectTo), doRedirect);
        }

        /// <summary>
        /// Reads the multi string dictionary.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <param name="httpContext">The HTTP context.</param>
        /// <returns>
        /// Returns Multi string dictionary
        /// </returns>
        [CLSCompliant(false)]
        public MultiStringDictionary ReadTokenMultistringDictionary(string file, HttpContextBase httpContext)
        {
            var agent = new Agent(file);
            return agent.ReadTokenMultiStringDictionary(httpContext != null ? httpContext.ApplicationInstance.Request : null);
        }

        #endregion
    }
}
