namespace LI.Configuration.Web
{
    /// <summary>
    /// Interface for AppSettingManager 
    /// </summary>
    public interface IAppSettingManager
    {
        #region Methods

        /// <summary>
        /// Reloads the config.
        /// </summary>
        void ReloadConfig();

        /// <summary>
        /// Gets the key internal.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="key">The key.</param><returns>
        /// Returns value
        /// </returns>
        T GetKeyInternal<T>(string key);

        /// <summary>
        /// Gets the key internal.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="defaultValue">The default value.</param><returns>
        /// Returns value
        /// </returns>
        T GetKeyInternal<T>(string key, T defaultValue);

        /// <summary>
        /// Gets the key internal.
        /// </summary>
        /// <typeparam name="T">Tyoe</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <param name="useDefaultOnError">if set to <c>true</c> use default on error.</param><returns>
        /// Returns value
        /// </returns>
        T GetKeyInternal<T>(string key, T defaultValue, bool useDefaultOnError);

        #endregion
    }
}
