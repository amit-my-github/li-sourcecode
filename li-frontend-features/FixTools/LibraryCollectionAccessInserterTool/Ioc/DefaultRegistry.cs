using LibraryCollectionAccessInserterTool.Logging;
using StructureMap.Configuration.DSL;

namespace LibraryCollectionAccessInserterTool.Ioc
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
            For<IProcessor>().Use<Processor>().AlwaysUnique();
            For<ILogger>().Use<Logger>().AlwaysUnique();
            For<ICommandLineParser>().Use<CommandLineParser>().AlwaysUnique();
            For<ICommandLineValidator>().Use<CommandLineValidator>().AlwaysUnique();
        }

        #endregion
    }
}