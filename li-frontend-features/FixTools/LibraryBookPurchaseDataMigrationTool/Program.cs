using LibraryBookPurchaseDataMigrationTool.Ioc;
using StructureMap;
using System.Globalization;

namespace LibraryBookPurchaseDataMigrationTool
{
    /// <summary>
    /// Program class
    /// </summary>
    class Program
    {
        /// <summary>
        /// Method define an entry point of the application.
        /// </summary>
        static void Main()
        {
            Initialization();
            var processor = ObjectFactory.GetInstance<IProcessor>();
            processor.Process();
        }

        /// <summary>
        /// Initializations this instance.
        /// </summary>
        private static void Initialization()
        {
            var culture = CultureInfo.CreateSpecificCulture("en-US");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            ContainerBootstrapper.Initialize();
            LI.SolrClient.Ioc.ContainerBootstrapper.Initialize();
        }
    }
}
