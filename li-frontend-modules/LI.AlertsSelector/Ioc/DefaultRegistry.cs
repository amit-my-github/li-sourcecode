using LI.AlertsSelector.Log;
using LI.AlertsSelector.Search;
using StructureMap.Configuration.DSL;

namespace LI.AlertsSelector.Ioc
{
    /// <summary>
    /// Default registry class
    /// </summary>
    public class DefaultRegistry : Registry
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultRegistry"/> class.
        /// </summary>
        public DefaultRegistry()
        {
            RegisterSearchManagers();
            RegisterAlertProcessors();
            RegisterCommonClasses();
        }

        /// <summary>
        /// Registers the common classes.
        /// </summary>
        private void RegisterCommonClasses()
        {
            For<ICommandLineManager>().Use<CommandLineManager>();
            For<ILogger>().Use<Logger>();
            For<ISearchFactory>().Use<SearchFactory>();
        }

        /// <summary>
        /// Registers the alert processors.
        /// </summary>
        private void RegisterAlertProcessors()
        {
            For<IAlertProcessor>().Use<AlertProcessor>();
            For<IAlertManager>().Use<AlertManager>();
            For<IAwarenessBoxManager>().Use<AwarenessBoxManager>();
        }

        /// <summary>
        /// Registers the search managers.
        /// </summary>
        private void RegisterSearchManagers()
        {
            For<ISearchManager>().Use<TextSearchExecutor>().Named("TextSearchExecutor").AlwaysUnique();
            For<ISearchManager>().Use<SourceSearchExecutor>().Named("SourceSearchExecutor").AlwaysUnique();
            For<ISearchManager>().Use<LibraryBookSearchExecutor>().Named("LibraryBookSearchExecutor").AlwaysUnique();
            For<ISearchManager>().Use<SourceCatalogSearchExecutor>().Named("SourceCatalogSearchExecutor").AlwaysUnique();
        }
        
        #endregion
    }
}