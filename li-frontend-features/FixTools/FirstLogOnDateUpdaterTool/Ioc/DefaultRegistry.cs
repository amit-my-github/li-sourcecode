using FirstLogOnDateUpdaterTool.Logging;
using StructureMap.Configuration.DSL;

namespace FirstLogOnDateUpdaterTool.Ioc
{
    /// <summary>
    /// Default registry class.
    /// </summary>
    /// <seealso cref="StructureMap.Configuration.DSL.Registry" />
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
            For<IApplicationUsageLogProvider>().Use<ApplicationUsageLogProvider>().AlwaysUnique();
        }

        #endregion
    }
}
