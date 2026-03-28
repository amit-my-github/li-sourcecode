using StructureMap;

namespace LI.AlertsSender.Ioc
{
    /// <summary>
    /// Container bootstrapper class
    /// </summary>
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
            ObjectFactory.Configure(x => x.AddRegistry<CommonRegistry>());
            _structureMapIsConfigured = true;
        }

        #endregion
    }
}