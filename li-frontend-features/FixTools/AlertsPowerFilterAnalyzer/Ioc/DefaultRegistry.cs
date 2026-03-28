using AlertsPowerFilterAnalyzer.Log;
using StructureMap.Configuration.DSL;
namespace AlertsPowerFilterAnalyzer.Ioc
{
    public class DefaultRegistry : Registry
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the DefaultRegistry class.
        /// </summary>
        public DefaultRegistry() 
        {
            For<ILogger>().Use<Logger>();
            For<IProcessor>().Use<Processor>();
            For<ISearchTextAnalyzer>().Use<SearchTextAnalyzer>();
            For<ISearchTextCleaner>().Use<SearchTextCleaner>();
            For<IMetaMatchProcessor>().Use<MetaMatchProcessor>();
            For<IEtikettaAnalyzer>().Use<EtikettaAnalyzer>();
            For<IMetaFilterMatchProcessor>().Use<MetaFilterMatchProcessor>();
            For<LI.Configuration.ApplicationServer.IMetaSearchConfig>().Use<LI.BusinessLogic.Modules.General.MetaSearchConfigManager>();
            For<IAlertUpdater>().Use<AlertUpdater>();
            For<ICommandLineParser>().Use<CommandLineParser>();
        }

        #endregion
    }
}