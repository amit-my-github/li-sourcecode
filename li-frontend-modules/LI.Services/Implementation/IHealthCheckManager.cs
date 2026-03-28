using LI.Services.DataContracts;

namespace LI.Services.Implementation
{
    /// <summary>
    /// Interface for health check manager class
    /// </summary>
    public interface IHealthCheckManager
    {
        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <returns>
        /// Return wcf service dependencies health information
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        HealthStatus GetStatus();
    }
}
