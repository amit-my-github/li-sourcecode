using System.Collections;
using System.Web;
using LI.Web.Infrastructure.OpenToken;
using opentoken;
using StructureMap;

namespace LI.Web.Core.General
{
    /// <summary>
    ///Open Token Manager class
    /// </summary>
    public static class OpenTokenManager
    {
        #region Member variables
        
        /// <summary>
        /// The _open token
        /// </summary>
        private static IOpenToken _openToken = ObjectFactory.Container.GetInstance<IOpenToken>();

        #endregion

        #region Methods

        /// <summary>
        /// Sets the open token.
        /// </summary>
        /// <param name="token">The token.</param>
        public static void SetOpenToken(IOpenToken token)
        {
            _openToken = token;
        }

        /// <summary>
        /// Write tokens the specified properties.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <param name="properties">The properties.</param>
        /// <param name="httpContext">The HTTP context.</param>
        /// <param name="redirectTo">The redirect to.</param>
        /// <param name="doRedirect">if set to <c>true</c> [do redirect].</param>
        public static void WriteToken(string file, IDictionary properties, HttpContextBase httpContext, string redirectTo, bool doRedirect)
        {
            _openToken.WriteToken(file, properties, httpContext, redirectTo, doRedirect);
        }

        /// <summary>
        /// Reads the multi string dictionary.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <param name="httpContext">The HTTP context.</param>
        /// <returns>
        /// Returns Multi string dictionary
        /// </returns>
        public static MultiStringDictionary ReadTokenMultistringDictionary(string file, HttpContextBase httpContext)
        {
            return _openToken.ReadTokenMultistringDictionary(file,httpContext);
        }
        
        #endregion
    }
}