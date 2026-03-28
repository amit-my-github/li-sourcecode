using DocumentSourceTypeUpdaterTool.Logging;
using StructureMap.Configuration.DSL;

namespace DocumentSourceTypeUpdaterTool.Ioc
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
            For<ILogger>().Use<Logger>().AlwaysUnique();
            For<IApplicationUsageLogProcessor>().Use<ApplicationUsageLogProcessor>().AlwaysUnique();
            For<IApplicationUsageLogUpdater>().Use<ApplicationUsageLogUpdater>().AlwaysUnique();
            For<IProcessor>().Use<Processor>().AlwaysUnique();
            For<IParseExcel>().Use<ParseExcel>().AlwaysUnique();
        }

        #endregion
    }
}
