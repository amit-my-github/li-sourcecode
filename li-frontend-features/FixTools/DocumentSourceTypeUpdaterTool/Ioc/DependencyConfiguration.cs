namespace DocumentSourceTypeUpdaterTool.Ioc
{
    /// <summary>
    /// Dependency configuration class
    /// </summary>
    public class DependencyConfiguration
    {
        #region Methods

        /// <summary>
        /// Configures this instance.
        /// </summary>
        public static void Configure()
        {
            LI.SolrClient.Ioc.ContainerBootstrapper.Initialize();
            ContainerBootstrapper.Initialize();
        }

        #endregion
    }
}
