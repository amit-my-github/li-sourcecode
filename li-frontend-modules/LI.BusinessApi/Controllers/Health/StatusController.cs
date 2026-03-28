using LI.BusinessApi.Filters;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.HealthCheck;
using StructureMap;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Health
{
    /// <summary>
    /// Health check controller class
    /// </summary>
    [IdentityBasicAuthentication(Skip = true)]
    public class StatusController : BaseApiController
    {
        /// <summary>
        /// Gets the health.
        /// </summary>
        /// <returns>
        /// Return business layer dependencies information
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public IHttpActionResult GetStatus()
        {
            var healthCheckMonitor = ObjectFactory.Container.GetInstance<IHealthCheckMonitor>("DefaultHealthCheckMonitor").SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
            var healthStatus = healthCheckMonitor.CheckHealth();
            return healthStatus != null ? (IHttpActionResult)Ok(healthStatus) : NotFound();
        }
    }
}
