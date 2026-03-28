namespace AlertsPowerFilterAnalyzer.Ioc
{
    public class DependencyConfiguration
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        public static void Configure()
        {
            LI.BusinessLayer.Ioc.ContainerBootstrapper.Initialize();
            ContainerBootstrapper.Initialize();
        }

        #endregion 
    }
}