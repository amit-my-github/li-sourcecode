using StructureMap;

namespace DocumentBookmarkSourceIdUpdaterTool.Ioc
{
    public static class ContainerBootstrapper
    {
        #region Member Variables

        /// <summary>
        /// The is configured
        /// </summary>
        private static bool _isConfigured;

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
            if (_isConfigured) 
                return;
            ObjectFactory.Configure(x => x.AddRegistry<DefaultRegistry>());
            _isConfigured = true;
        }

        #endregion
    }
}
