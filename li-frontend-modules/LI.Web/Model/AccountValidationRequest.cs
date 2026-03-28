using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System.Web.Mvc;

namespace LI.Web.Model
{
    /// <summary>
    /// Account validation request class
    /// </summary>
    [ModelBinder(typeof(AliasModelBinder))]
    public class AccountValidationRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        [BindAlias("u")]
        public string UserId { get; set; }

        /// <summary>
        /// Gets or sets the timestamp.
        /// </summary>
        /// <value>
        /// The timestamp.
        /// </value>
        [BindAlias("ts")]
        public string Timestamp { get; set; }

        #endregion
    }
}