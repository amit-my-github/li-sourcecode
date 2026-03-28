using ParliamentHistoryAlertMigrationTool.Logging;
using StructureMap.Configuration.DSL;

namespace ParliamentHistoryAlertMigrationTool.Ioc
{
    /// <summary>
    /// Default registry class
    /// </summary>
    /// <seealso cref="Registry" />
    public class DefaultRegistry : Registry
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultRegistry"/> class.
        /// </summary>
        public DefaultRegistry()
        {
            For<ILogger>().Use<Logger>();
            For<ICommandLineParser>().Use<CommandLineParser>();
            For<IProcessor>().Use<Processor>().AlwaysUnique();
        }

        #endregion
    }
}
