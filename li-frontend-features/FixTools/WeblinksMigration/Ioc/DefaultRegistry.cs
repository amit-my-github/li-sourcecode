using StructureMap.Configuration.DSL;
using WeblinksMigration.Logging;

namespace WeblinksMigration.Ioc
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
            For<ICrabProcessor>().Use<CrabProcessor>();
            For<IProcessor>().Use<Processor>().Ctor<ILookupFixer>("databaseLookupFixer").Is<DatabaseLookupFixer>();
        }

        #endregion
    }
}
