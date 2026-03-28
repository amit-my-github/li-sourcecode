using LI.LibraryCatalogImporter.Mapping;

namespace LI.LibraryCatalogImporter.loc
{
    /// <summary>
    /// Dependency configuration class
    /// </summary>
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