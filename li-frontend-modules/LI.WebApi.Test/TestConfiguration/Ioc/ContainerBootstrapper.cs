using StructureMap;

namespace LI.WebApi.Test.TestConfiguration.Ioc
{
    /// <summary>
    /// Container bootstrapper class
    /// </summary>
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
