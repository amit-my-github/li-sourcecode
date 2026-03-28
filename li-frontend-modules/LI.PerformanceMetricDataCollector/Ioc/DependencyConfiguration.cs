using LI.PerformanceMetricDataCollector.Mapping;
using System.Diagnostics.CodeAnalysis;

namespace LI.PerformanceMetricDataCollector.Ioc
{
    /// <summary>
    /// Dependency configuration class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public static class DependencyConfiguration
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        public static void Configure()
        {
            ContainerBootstrapper.BootstrapStructureMap(); 
            AutoMapperConfiguration.Configure();
            BusinessLayer.Ioc.ContainerBootstrapper.Initialize();
        }

        #endregion
    }
}