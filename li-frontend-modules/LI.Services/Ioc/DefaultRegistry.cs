using LI.BusinessLayer.HealthCheck;
using LI.Services.Implementation;
using StructureMap.Configuration.DSL;
using System.Diagnostics.CodeAnalysis;

namespace LI.Services.Ioc
{
    /// <summary>
    /// Default registry class
    /// </summary>
    /// <seealso cref="Registry" />
    [ExcludeFromCodeCoverage]
    public class DefaultRegistry : Registry
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultRegistry"/> class.
        /// </summary>
        public DefaultRegistry()
        {
            For<IBatchOperationManager>().Use<BatchOperationManager>().AlwaysUnique();
            For<IHealthCheckManager>().Use<HealthCheckManager>().Ctor<IHealthCheckMonitor>("healthCheckMonitor").IsNamedInstance("WcfServiceHealthCheckMonitor").AlwaysUnique();
            For<IDocumentOpenManager>().Use<DocumentOpenManager>().AlwaysUnique();
        }

        #endregion
    }
}
