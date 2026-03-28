using DocumentSourceCorrectionTool.Ioc;
using StructureMap;
using System.Globalization;

namespace DocumentSourceCorrectionTool
{
    /// <summary>
    /// Program class
    /// </summary>
    class Program
    {
        /// <summary>
        /// Mains the specified arguments.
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
            DependencyConfiguration.Configure();
        }
    }
}
