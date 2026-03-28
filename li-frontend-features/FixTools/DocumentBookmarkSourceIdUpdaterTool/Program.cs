using DocumentBookmarkSourceIdUpdaterTool.Ioc;
using StructureMap;
using System.Globalization;

namespace DocumentBookmarkSourceIdUpdaterTool
{
    /// <summary>
    /// Program class
    /// </summary>
    class Program
    {
        #region Methods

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
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CreateSpecificCulture("en-US");
            DependencyConfiguration.Configure();
        }

        #endregion
    }
}
