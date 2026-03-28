using CustomerSegmentUpdaterTool.Logging;
using StructureMap.Configuration.DSL;

namespace CustomerSegmentUpdaterTool.Ioc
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
            For<ILogger>().Use<Logger>().AlwaysUnique();
            For<IProcessor>().Use<Processor>().AlwaysUnique();
            For<IApplicationUsageLogProcessor>().Use<ApplicationUsageLogProcessor>().AlwaysUnique();
            For<IApplicationUsageLogUpdater>().Use<ApplicationUsageLogUpdater>().AlwaysUnique();
            For<ICommandLineParser>().Use<CommandLineParser>().AlwaysUnique();
        }

        #endregion
    }
}
