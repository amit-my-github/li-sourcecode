using opentoken;
using System;
using System.Collections;
using System.Web;

namespace LI.Web.Infrastructure.OpenToken
{
    /// <summary>
    /// Fake open token class
    /// </summary>
    public class FakeOpenToken : IOpenToken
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
            // Keep empty
        }

        /// <summary>
        /// Reads the multi-string dictionary.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <param name="httpContext">The HTTP context.</param>
        /// <returns>
        /// Returns multi-string dictionary
        /// </returns>
        [CLSCompliant(false)]
        public MultiStringDictionary ReadTokenMultistringDictionary(string file, HttpContextBase httpContext)
        {
            var readTokenMultistringDictionaryTestData = new MultiStringDictionary
                    {
                        {"Department", "Science"},
                        {"Email", "2@uip.comx"},
                        {"subject","U-IP-SSO-2"},
                        {"FullName","U-IP-User-2"},
                        {"FunctionArea","Test"},
                        {"Telephone","123456789"},
                        {"AllowAccountCreate","100"},
                        {"CompanyCode","U-IP-SSO"},
                        {"GENERIC_","GENERIC_"}
                    };
            return readTokenMultistringDictionaryTestData;
        }

        #endregion
    }
}
