using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System.Web.Mvc;

namespace LI.Web.Model
{
    /// <summary>
    /// Alumni company move validation request class
    /// </summary>
    [ModelBinder(typeof(AliasModelBinder))]
    public class AlumniCompanyMoveValidationRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [BindAlias("i")]
        public string Id { get; set; }

        #endregion
    }
}