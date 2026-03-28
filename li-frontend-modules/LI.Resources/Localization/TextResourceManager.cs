using LI.Resources.Localization.Core;
using StructureMap;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace LI.Resources.Localization
{
    /// <summary>
    /// Text resource manager class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public static class TextResourceManager
    {
        #region Member variables

        /// <summary>
        /// The manager
        /// </summary>
        private static readonly IResourceManager Manager = InitializeResourceManager();

        #endregion
        
        #region Methods

        /// <summary>
        /// Gets the resource.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns resource
        /// </returns>
        public static string GetResource(string key, string uiCultureCode)
        {
            var value = key;
            try
            {
                value = Manager.GetResource(key, CultureInfo.CreateSpecificCulture(!string.IsNullOrWhiteSpace(uiCultureCode) ? uiCultureCode : System.Threading.Thread.CurrentThread.CurrentUICulture.Name));
            }
            catch (ResourceNotFoundException exception)
            {
                Logging.Log4NetLogger.ApplicationLogManager.Logger.Warn(exception.Message);
            }
            return value;
        }

        /// <summary>
        /// Clears this instance.
        /// </summary>
        public static void Clear()
        {
            Manager.Clear();
        }

        /// <summary>
        /// Initializes the resource manager.
        /// </summary>
        /// <returns>Returns resource manager</returns>
        private static IResourceManager InitializeResourceManager()
        {
            var manager = ObjectFactory.Container.GetInstance<IResourceManager>();
            manager.FileNameSuffix = "TextResources";
            return manager;
        }

        #endregion
    }
}
