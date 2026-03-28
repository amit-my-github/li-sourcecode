using LI.Configuration.ApplicationServer.Constants;

namespace LI.BusinessLayer.Configuration
{
    /// <summary>
    /// Application configuration manager class
    /// </summary>
    public static class ApplicationConfigurationManager
    {
        #region Member variables

        /// <summary>
        /// The manager
        /// </summary>
        private static LI.Configuration.ApplicationServer.Config.IConfigManager _manager = new LI.Configuration.ApplicationServer.Config.ConfigManager();

        /// <summary>
        /// The configuration file
        /// </summary>
        private const string ConfigFile = ConfigurationData.ConfigFileName;

        #endregion

        #region Methods

        /// <summary>
        /// Sets the manager.
        /// </summary>
        /// <param name="manager">The manager.</param>
        public static void SetManager(LI.Configuration.ApplicationServer.Config.IConfigManager manager)
        {
            _manager = manager;
        }
        
        /// <summary>
        /// Gets the key.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns value
        /// </returns>
        public static T GetKey<T>(string key, string subSiteCode)
        {
            return _manager.GetKeyInternal<T>(ConfigFile, key, subSiteCode);
        }

        /// <summary>
        /// Gets the key.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <returns>
        /// Returns value
        /// </returns>
        public static T GetKey<T>(string key, string subSiteCode, T defaultValue)
        {
            return _manager.GetKeyInternal(ConfigFile, key, subSiteCode, defaultValue);
        }
        
        #endregion

    }
}