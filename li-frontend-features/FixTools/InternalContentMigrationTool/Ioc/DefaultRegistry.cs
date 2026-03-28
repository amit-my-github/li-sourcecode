using InternalContentMigrationTool.Logging;
using InternalContentMigrationTool.Support;
using LI.SolrClient;
using StructureMap.Configuration.DSL;

namespace InternalContentMigrationTool.Ioc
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
            For<ISolrSearcher>().Use<SolrSearcher>();
            For<ILogger>().Use<Logger>();
            For<ICommandLineParser>().Use<CommandLineParser>();
            For<IProcessor>().Use<Processor>();
        }

        #endregion
    }
}
