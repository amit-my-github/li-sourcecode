using LI.Model.BusinessModel.HealthCheck;

namespace LI.BusinessLayer.HealthCheck
{
    /// <summary>
    /// Interface for health check
    /// </summary>
    public interface IHealthCheck : IBusinessBase
    {
        /// <summary>
        /// Checks the health.
        /// </summary>
        /// <returns>
        /// Return health info model
        /// </returns>
        HealthInfo CheckHealth();
    }
}
