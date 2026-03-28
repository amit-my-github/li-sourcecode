using LI.WebApi.Core.Controllers;

namespace LI.WebApi.Implementation
{
    /// <summary>
    /// Implementation base class
    /// </summary>
    public abstract class ImplementationBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the controller.
        /// </summary>
        /// <value>
        /// The controller.
        /// </value>
        public BaseApiController Controller { get; set; }

        #endregion
    }
}