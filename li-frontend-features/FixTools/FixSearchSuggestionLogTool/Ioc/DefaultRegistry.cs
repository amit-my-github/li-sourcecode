using FixSearchSuggestionLogTool.Logging;
using FixSearchSuggestionLogTool.Support;
using StructureMap.Configuration.DSL;

namespace FixSearchSuggestionLogTool.Ioc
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
            For<IProcessor>().Use<Processor>();
            For<IApplicationUsageLogProvider>().Use<ApplicationUsageLogProvider>();
        }

        #endregion
    }
}