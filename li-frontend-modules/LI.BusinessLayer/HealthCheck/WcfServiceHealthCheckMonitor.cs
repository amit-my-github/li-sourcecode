using LI.BusinessLayer.Configuration;
using LI.Model.BusinessModel.HealthCheck;
using StructureMap;
using StructureMap.Pipeline;
using System.Diagnostics.CodeAnalysis;

namespace LI.BusinessLayer.HealthCheck
{
    /// <summary>
    /// Wcf service health check monitor class
    /// </summary>
    public class WcfServiceHealthCheckMonitor : BusinessBase, IHealthCheckMonitor
    {
        #region Member variables

        /// <summary>
        /// The health check monitor interface
        /// </summary>
        private readonly IHealthCheckMonitor _healthCheck;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="WcfServiceHealthCheckMonitor" /> class.
        /// </summary>
        [ExcludeFromCodeCoverage]
        public WcfServiceHealthCheckMonitor()
        {
            var backEndArgs = new ExplicitArguments();
            backEndArgs.SetArg("documentDownloadTimeout", ConfigurationParameter.DocumentDownloadRequestTimeout);
            _healthCheck = new AggregateHealthCheckMonitor(new[]
                {
                    ObjectFactory.Container.GetInstance<IHealthCheck>("DatabaseHealthCheck"), 
                    ObjectFactory.Container.GetInstance<IHealthCheck>("DistributedCacheHealthCheck"),
                    ObjectFactory.Container.GetInstance<IHealthCheck>("SolrHealthCheck"), 
                    ObjectFactory.Container.GetInstance<IHealthCheck>(backEndArgs,"BackEndServiceHealthCheck"),
                    ObjectFactory.Container.GetInstance<IHealthCheck>("RabbitMqHealthCheck")
                },
                ObjectFactory.Container.GetInstance<IBuildInfoParser>("BuildInfoParser"));
        }

        #endregion

        #region Methods

        /// <summary>
        /// Check the health.
        /// </summary>
        /// <returns>
        /// Return health status model for business layer dependencies
        /// </returns>
        [ExcludeFromCodeCoverage]
        public HealthStatus CheckHealth()
        {
            return _healthCheck.CheckHealth();
        }

        #endregion
    }
}
