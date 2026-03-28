using LI.Web.ViewModel;
using System.Web;

namespace LI.Web.Core.HealthCheck
{
    /// <summary>
    /// Health check monitor interface class
    /// </summary>
    public interface IHealthCheckMonitor
    {
        /// <summary>
        /// Checks the health.
        /// </summary>
        /// <param name="httpContext">The HTTP context.</param>
        /// <returns>
        /// Return health status model
        /// </returns>
        HealthStatusViewModel CheckHealth(HttpContextBase httpContext);
    }
}
