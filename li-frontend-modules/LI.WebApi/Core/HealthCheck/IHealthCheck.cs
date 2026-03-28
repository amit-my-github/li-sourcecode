using LI.WebApi.Models.Version2.HealthCheck;
using Microsoft.Owin;

namespace LI.WebApi.Core.HealthCheck
{
    /// <summary>
    /// Interface for the health check.
    /// </summary>
    public interface IHealthCheck
    {
        #region Methods

        /// <summary>
        /// Checks the health.
        /// </summary>
        /// <param name="owinContext">The owin context.</param>
        /// <returns>
        /// Return health info model class with name and status for api service
        /// </returns>
        HealthInformation CheckHealth(OwinContext owinContext);

        #endregion
    }
}