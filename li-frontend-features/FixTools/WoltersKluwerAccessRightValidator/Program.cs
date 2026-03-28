using StructureMap;
using System.Globalization;
using WoltersKluwerAccessRightValidator.Ioc;

namespace WoltersKluwerAccessRightValidator
{
    /// <summary>
    /// Program class
    /// </summary>
    public class Program
    {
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
