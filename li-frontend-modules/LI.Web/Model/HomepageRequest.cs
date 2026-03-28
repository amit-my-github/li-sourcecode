using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System.Web.Mvc;

namespace LI.Web.Model
{
    /// <summary>
    /// Homepage request class
    /// </summary>
    [ModelBinder(typeof(AliasModelBinder))]
    public class HomepageRequest
    {
        /// <summary>
        /// Gets or sets the log off.
        /// </summary>
        /// <value>
        /// The log off.
        /// </value>
        public string LogOff { get; set; }

        /// <summary>
        /// Gets or sets the force sso logout.
        /// </summary>
        /// <value>
        /// The force sso logout.
        /// </value>
        [BindAlias("forcessologout")]
        public string ForceSsoLogOff { get; set; }

        /// <summary>
        /// Gets or sets the done.
        /// </summary>
        /// <value>
        /// The done.
        /// </value>
        public string Done { get; set; }

        /// <summary>
        /// Gets or sets the ignore automatic sso.
        /// </summary>
        /// <value>
        /// The ignore automatic sso.
        /// </value>
        public string IgnoreAutoSso { get; set; }

        /// <summary>
        /// Gets or sets the sso test.
        /// </summary>
        /// <value>
        /// The sso test.
        /// </value>
        public string SsoTest { get; set; }

        /// <summary>
        /// Gets or sets the return URL.
        /// </summary>
        /// <value>
        /// The return URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string ReturnUrl { get; set; }

        /// <summary>
        /// Gets or sets the sso email.
        /// </summary>
        /// <value>
        /// The sso email.
        /// </value>
        public string SsoEmail { get; set; }

        /// <summary>
        /// Gets or sets the sso code.
        /// </summary>
        /// <value>
        /// The sso code.
        /// </value>
        [BindAlias("sso")]
        public string SsoCode { get; set; }

    }
}