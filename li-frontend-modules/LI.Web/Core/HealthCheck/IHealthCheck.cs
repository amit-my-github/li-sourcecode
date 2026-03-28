using LI.Web.ViewModel;
using System.Web;

namespace LI.Web.Core.HealthCheck
{
    /// <summary>
    /// Health check interface class
    /// </summary>
    public interface IHealthCheck
    {
        /// <summary>
        /// Checks the health.
        /// </summary>
        /// <param name="httpContext">The HTTP context.</param>
        /// <returns>
        /// Return health info model
        /// </returns>
        HealthInfoViewModel CheckHealth(HttpContextBase httpContext);
    }
}
