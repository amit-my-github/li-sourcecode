using ParliamentHistoryAlertMigrationTool.Ioc;
using ParliamentHistoryAlertMigrationTool.Mapping;
using StructureMap;
using System.Globalization;

namespace ParliamentHistoryAlertMigrationTool
{
    /// <summary>
    /// Program class
    /// </summary>
    class Program
    {
        /// <summary>
        /// Defines the entry point of the application.
        /// </summary>
        /// <param name="args">The arguments.</param>
        static void Main(string[] args)
        {
            Initialization();
            var processor = ObjectFactory.GetInstance<IProcessor>();
            processor.Process(args);
        }

        /// <summary>
        /// Initializations this instance.
        /// </summary>
        private static void Initialization()
        {
            var culture = CultureInfo.CreateSpecificCulture("en-US");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            AutoMapperConfiguration.Configure();
            ContainerBootstrapper.Initialize();
        }
    }
}
