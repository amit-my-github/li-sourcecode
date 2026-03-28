using PublisherCorrectionTool;
using PublisherCorrectionTool.Logging;
using StructureMap.Configuration.DSL;

namespace PublisherCorrectionTool.Ioc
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
            For<ILogger>().Use<Logger>();
            For<ICommandLineParser>().Use<CommandLineParser>();
            For<IProcessor>().Use<Processor>();
            For<IApplicationUsageLogProcessor>().Use<ApplicationUsageLogProcessor>().AlwaysUnique();
            For<IApplicationUsageLogUpdater>().Use<ApplicationUsageLogUpdater>().AlwaysUnique();
        }

        #endregion
    }
}