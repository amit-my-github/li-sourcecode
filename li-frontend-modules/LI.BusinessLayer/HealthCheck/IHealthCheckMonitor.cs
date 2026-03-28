using LI.Model.BusinessModel.HealthCheck;

namespace LI.BusinessLayer.HealthCheck
{
    /// <summary>
    /// Interface for health check monitor
    /// </summary>
    public interface IHealthCheckMonitor : IBusinessBase
    {
        /// <summary>
        /// Checks the health.
        /// </summary>
        /// <returns>
        /// Return health status model
        /// </returns>
        HealthStatus CheckHealth();
    }
}
