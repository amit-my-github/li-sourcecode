using LI.WebApi.Models.Version2.HealthCheck;
using Microsoft.Owin;

namespace LI.WebApi.Core.HealthCheck
{
    /// <summary>
    /// Interface for the health check monitor.
    /// </summary>
    public interface IHealthCheckMonitor
    {
        #region Methods

        /// <summary>
        /// Checks the health.
        /// </summary>
        /// <param name="owinContext">The owin context.</param>
        /// <returns>
        /// Return health status response
        /// </returns>
        HealthStatusResponse CheckHealth(OwinContext owinContext);

        #endregion
    }
}