using RollbackRevisedAlertMechanism.Ioc;
using System.Globalization;
using StructureMap;

namespace RollbackRevisedAlertMechanism
{
    /// <summary>
    /// Program class
    /// </summary>
    class Program
    {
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
            DependencyConfiguration.Configure();
        }
    }
}
