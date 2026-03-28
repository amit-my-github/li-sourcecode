using LI.WebApi.Models.Version2.HealthCheck;
using Microsoft.Owin;

namespace LI.WebApi.Implementation.HealthCheck
{
    /// <summary>
    /// Interface for the health service.
    /// </summary>
    /// <seealso cref="IImplementationBase" />
    public interface IHealthService : IImplementationBase
    {
        #region Methods

        /// <summary>
        /// Gets the health status.
        /// </summary>
        /// <param name="owinContext">The owin context.</param>
        /// <returns>
        /// Returns Health status response
        /// </returns>
        HealthStatusResponse GetHealthStatus(OwinContext owinContext);

        #endregion
    }
}