using FixSearchSuggestionLogTool.Ioc;
using StructureMap;
using System.Globalization;

namespace FixSearchSuggestionLogTool
{
    /// <summary>
    /// Program class
    /// </summary>
    class Program
    {
        #region Methods
        
        /// <summary>
        /// Defines the entry point of the application.
        /// </summary>
        /// <param name="args">The arguments.</param>
        static void Main(string[] args)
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

        #endregion
    }
}
