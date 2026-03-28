namespace LI.Configuration.ApplicationServer.Config
{
    /// <summary>
    /// Interface for the config manager.
    /// </summary>
    public interface IConfigManager
    {
        #region Properties

        /// <summary>
        /// Gets or sets the reader.
        /// </summary>
        /// <value>
        /// The reader.
        /// </value>
        IConfigReader Reader { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Reloads the config.
        /// </summary>
        /// <param name="configName">Name of the config.</param>
        void ReloadConfig(string configName);

        /// <summary>
        /// Gets the key internal.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="configName">Name of the config.</param>
        /// <param name="key">The key.</param>
        /// <param name="siteCode">The site code.</param>
        /// <returns>
        /// Returns value
        /// </returns>
        T GetKeyInternal<T>(string configName, string key, string siteCode);

        /// <summary>
        /// Gets the key internal.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="configName">Name of the config.</param>
        /// <param name="key">The key.</param>
        /// <param name="siteCode">The site code.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <returns>
        /// Returns value
        /// </returns>
        T GetKeyInternal<T>(string configName, string key, string siteCode, T defaultValue);

        /// <summary>
        /// Gets the key internal.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="configName">Name of the config.</param>
        /// <param name="key">The key.</param>
        /// <param name="siteCode">The site code.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <param name="useDefaultOnError">if set to <c>true</c> use default on error.</param>
        /// <returns>
        /// Returns value
        /// </returns>
        T GetKeyInternal<T>(string configName, string key, string siteCode, T defaultValue, bool useDefaultOnError);

        #endregion 
    }
}

