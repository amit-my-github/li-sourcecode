using CustomerSegmentUpdaterTool.Ioc;
using CustomerSegmentUpdaterTool.Mapping;
using StructureMap;
using System.Globalization;

namespace CustomerSegmentUpdaterTool
{
    static class Program
    {
        /// <summary>
        /// Method define an entry point of the application.
        /// </summary>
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
            ContainerBootstrapper.Initialize();
            AutoMapperConfiguration.Configure();
            LI.SolrClient.Ioc.ContainerBootstrapper.Initialize();
        }
    }
}
