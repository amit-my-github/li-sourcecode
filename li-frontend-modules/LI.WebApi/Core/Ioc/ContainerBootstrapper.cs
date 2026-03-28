using System.Diagnostics.CodeAnalysis;
using StructureMap;

namespace LI.WebApi.Core.Ioc
{
    /// <summary>
    /// Container bootstrapper class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public static class ContainerBootstrapper
    {
        #region Member variables

        /// <summary>
        /// Has the bootstrapper been called?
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
        /// Bootstraps the structure map.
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