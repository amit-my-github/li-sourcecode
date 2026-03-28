using DossierNoteUrlFixer.Logging;
using StructureMap.Configuration.DSL;

namespace DossierNoteUrlFixer.Ioc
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
            For<ICrabManager>().Use<CrabManager>();
            For<IProcessor>().Use<Processor>().Ctor<ILookupFixer>("solrLookupFixer").Is<SolrLookupFixer>().Ctor<ILookupFixer>("databaseLookupFixer").Is<DatabaseLookupFixer>();
        }

        #endregion
    }
}
