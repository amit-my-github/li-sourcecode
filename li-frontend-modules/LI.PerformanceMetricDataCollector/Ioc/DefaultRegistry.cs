using LI.PerformanceMetricDataCollector.DataCollector;
using LI.PerformanceMetricDataCollector.Import.NewRelic;
using LI.PerformanceMetricDataCollector.Log;
using StructureMap.Configuration.DSL;
using System.Diagnostics.CodeAnalysis;

namespace LI.PerformanceMetricDataCollector.Ioc
{
    /// <summary>
    /// Default registry class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class DefaultRegistry : Registry
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultRegistry"/> class.
        /// </summary>
        public DefaultRegistry()
        {
            RegisterCommonClasses();
            RegisterDataCollector();
            RegisterNewRelicTransactionImportModule();
        }
        
        /// <summary>
        /// Registers the common classes.
        /// </summary>
        private void RegisterCommonClasses()
        {
            For<ILogger>().Use<Logger>().AlwaysUnique();
            For<ICommandLineParser>().Use<CommandLineParser>().AlwaysUnique();
            For<IDataCollectorFactory>().Use<DataCollectorFactory>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the data collector.
        /// </summary>
        private void RegisterDataCollector()
        {
            For<IDataCollector>().Use<NewRelicDataCollector>().Named("NewRelicDataCollector").AlwaysUnique();
        }

        /// <summary>
        /// Registers the new relic transaction import module.
        /// </summary>
        private void RegisterNewRelicTransactionImportModule()
        {
            For<INewRelicReader>().Use<NewRelicReader>().AlwaysUnique();
            For<INewRelicClient>().Use<NewRelicClient>().AlwaysUnique();
        }

        #endregion
    }
}