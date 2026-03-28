using LI.Model.BusinessModel.HealthCheck;

namespace LI.ServiceProxy.Health
{
    /// <summary>
    /// Interface for the health check service proxy.
    /// </summary>
    public interface IHealthServiceProxy : IServiceProxyBase
    {
        /// <summary>
        /// Gets the health.
        /// </summary>
        /// <returns>
        /// Return health status model
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        HealthStatus GetStatus();
    }
}
