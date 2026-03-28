using StructureMap;
using System.Diagnostics.CodeAnalysis;

namespace LI.SolrClient.Ioc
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
