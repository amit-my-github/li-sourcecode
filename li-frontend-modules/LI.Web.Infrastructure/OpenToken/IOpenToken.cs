using opentoken;
using System;
using System.Collections;
using System.Web;

namespace LI.Web.Infrastructure.OpenToken
{
    /// <summary>
    /// Interface for the open token.
    /// </summary>
    [CLSCompliant(false)]
    public interface IOpenToken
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
        void WriteToken(string file, IDictionary properties, HttpContextBase httpContext, string redirectTo, bool doRedirect);

        /// <summary>
        /// Reads the multi string dictionary.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <param name="httpContext">The HTTP context.</param>
        /// <returns>
        /// Returns Multi string dictionary
        /// </returns>
        MultiStringDictionary ReadTokenMultistringDictionary(string file,HttpContextBase httpContext);

        #endregion
    }
}
