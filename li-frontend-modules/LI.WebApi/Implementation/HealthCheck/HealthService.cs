using LI.Core.IO;
using LI.WebApi.Core.HealthCheck;
using LI.WebApi.Models.Version2.HealthCheck;
using Microsoft.Owin;
using StructureMap;
using System.Diagnostics.CodeAnalysis;

namespace LI.WebApi.Implementation.HealthCheck
{
    /// <summary>
    /// Health service class
    /// </summary>
    /// <seealso cref="ImplementationBase" />
    /// <seealso cref="IHealthService" />
    [ExcludeFromCodeCoverage]
    public class HealthService : ImplementationBase, IHealthService
    {
        #region Methods

        /// <summary>
        /// Gets the health status.
        /// </summary>
        /// <param name="owinContext">The owin context.</param>
        /// <returns>
        /// Returns Health status response
        /// </returns>
        public HealthStatusResponse GetHealthStatus(OwinContext owinContext)
        {
            var components = new IHealthCheck[] { new ApiServiceHealthCheck() };
            var buildInfoReader = new BuildInfoReader(ObjectFactory.Container.GetInstance<IFileWrapper>());
            var buildInfoParser = new BuildInfoParser(buildInfoReader);
            var healthCheckMonitor = new HealthCheckMonitor(components, buildInfoParser);
            return healthCheckMonitor.CheckHealth(owinContext);
        }

        #endregion
    }
}