using StructureMap;
using System.Diagnostics.CodeAnalysis;

namespace LI.PerformanceMetricDataCollector.Ioc
{
    /// <summary>
    /// Container bootstrapper class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public static class ContainerBootstrapper
    {
        #region Member variables

        /// <summary>
        /// Decide whether structure map is configured or not ?.
        /// </summary>
        private static bool _structureMapIsConfigured;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes the <see cref="ContainerBootstrapper"/> class.
        /// </summary>
        static ContainerBootstrapper()
        {
            BootstrapStructureMap();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Configure the structure map.
        /// </summary>
        public static void BootstrapStructureMap()
        {
            if (_structureMapIsConfigured)
                return;
            ObjectFactory.Configure(x => x.AddRegistry<DefaultRegistry>());
            _structureMapIsConfigured = true;
        }

        #endregion
    }
}