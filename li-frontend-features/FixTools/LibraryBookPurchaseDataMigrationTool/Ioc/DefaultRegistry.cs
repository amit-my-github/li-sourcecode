using LibraryBookPurchaseDataMigrationTool.Logging;
using StructureMap.Configuration.DSL;

namespace LibraryBookPurchaseDataMigrationTool.Ioc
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
            For<IApplicationUsageLogProcessor>().Use<ApplicationUsageLogProcessor>().AlwaysUnique();
            For<ISolrDocumentProvider>().Use<SolrDocumentProvider>().AlwaysUnique();
        }

        #endregion
    }
}
