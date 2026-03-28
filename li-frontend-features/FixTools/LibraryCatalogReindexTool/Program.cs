using LibraryCatalogReindexTool.Ioc;
using LibraryCatalogReindexTool.Mapping;
using StructureMap;
using System.Globalization;

namespace LibraryCatalogReindexTool
{
    /// <summary>
    /// Program class
    /// </summary>
    static class Program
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
            LI.BusinessLayer.Ioc.ContainerBootstrapper.Initialize();
            AutoMapperConfiguration.Configure();
            ContainerBootstrapper.Initialize();
        }
    }
}
