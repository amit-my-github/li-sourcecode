using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System.Web.Mvc;

namespace LI.Web.Model
{
    /// <summary>
    /// Automatic login request class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
    [ModelBinder(typeof(AliasModelBinder))]
    public class AutoLoginRequest
    {
        #region Properties 

        /// <summary>
        /// Gets or sets the token.
        /// </summary>
        /// <value>
        /// The token.
        /// </value>
        public string Token { get; set; }

        /// <summary>
        /// Gets or sets the target.
        /// </summary>
        /// <value>
        /// The target.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [BindAlias("target")]
        public string TargetUrl { get; set; } 

        #endregion
    }
}