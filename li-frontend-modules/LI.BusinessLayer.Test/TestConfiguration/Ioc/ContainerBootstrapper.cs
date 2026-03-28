using StructureMap;

namespace LI.BusinessLayer.Test.TestConfiguration.Ioc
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
            Initialize();
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        public static void Initialize()
        {
            if (_structureMapIsConfigured)
                return;
            ObjectFactory.Configure(x => x.AddRegistry<DefaultRegistry>());
            _structureMapIsConfigured = true;
        }

        #endregion
    }
}
