using LI.WebApi.Core.Controllers;

namespace LI.WebApi.Implementation
{
    /// <summary>
    /// Interface for the implementation base.
    /// </summary>
    public interface IImplementationBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the controller.
        /// </summary>
        /// <value>
        /// The controller.
        /// </value>
        BaseApiController Controller { get; set; }

        #endregion
    }
}
