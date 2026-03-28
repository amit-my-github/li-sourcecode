using EmailDomainUpdaterTool.Ioc;
using EmailDomainUpdaterTool.Mapping;
using StructureMap;
using System.Globalization;

namespace EmailDomainUpdaterTool
{
    /// <summary>
    /// program class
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
            AutoMapperConfiguration.Configure();
            LI.SolrClient.Ioc.ContainerBootstrapper.Initialize();
        }
    }
}
