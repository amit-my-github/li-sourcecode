using System.Diagnostics.CodeAnalysis;

namespace LI.StatisticsAggregator.Ioc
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
            BusinessLayer.Ioc.ContainerBootstrapper.Initialize();
            ContainerBootstrapper.BootstrapStructureMap();
        }

        #endregion
    }
}