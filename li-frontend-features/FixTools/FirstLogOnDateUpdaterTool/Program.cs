using FirstLogOnDateUpdaterTool.Ioc;
using StructureMap;
using System.Globalization;

namespace FirstLogOnDateUpdaterTool
{
    class Program
    {
        #region Methods

        /// <summary>
        /// Defines the entry point of the application.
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

        #endregion
    }
}
