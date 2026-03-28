using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System.Web.Mvc;

namespace LI.Web.Model
{
    /// <summary>
    /// GeneratePassword request class
    /// </summary>
    [ModelBinder(typeof(AliasModelBinder))]
    public class GeneratePasswordRequest
    {
        #region Property

        /// <summary>
        /// Gets or sets the encrypt email identifier.
        /// </summary>
        /// <value>
        /// The encrypt email identifier.
        /// </value>
        [BindAlias("src")]
        public string EncryptedEmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the token.
        /// </summary>
        /// <value>
        /// The token.
        /// </value>
        [BindAlias("tk")]
        public string Token { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        /// <value>
        /// The unique identifier.
        /// </value>
        [BindAlias("u")]
        public string UniqueId { get; set; }

        #endregion
    }
}