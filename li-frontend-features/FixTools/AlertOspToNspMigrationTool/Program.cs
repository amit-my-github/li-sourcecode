using AlertOspToNspMigrationTool.Ioc;
using AlertOspToNspMigrationTool.Mapping;
using StructureMap;
using System.Globalization;

namespace AlertOspToNspMigrationTool
{
    /// <summary>
    /// Program class
    /// </summary>
    class Program
    {
        /// <summary>
        /// Main method of program.
        /// </summary>
        /// <param name="args">The arguments.</param>
        static void Main(string[] args)
        {
            Initialization();
            var processor = ObjectFactory.GetInstance<IProcessor>();
            processor.Process(args);
        }

        private static void Initialization()
        {
            var culture = CultureInfo.CreateSpecificCulture("en-US");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            AutoMapperConfiguration.Configure();
            ContainerBootstrapper.Initialize();
        }
    }
}
