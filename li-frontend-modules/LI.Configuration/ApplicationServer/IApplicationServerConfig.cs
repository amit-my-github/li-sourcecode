namespace LI.Configuration.ApplicationServer
{
    /// <summary>
    /// Interface for the application server configuration.
    /// </summary>
    public interface IApplicationServerConfig
    {
        #region Methods

        /// <summary>
        /// Reloads configuration.
        /// </summary>
        void Reload();

        /// <summary>
        /// Gets the key.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="siteCode">The site code.</param><returns>
        /// Returns value
        /// </returns>
        T GetKey<T>(string key, string siteCode);

        /// <summary>
        /// Gets the key.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="siteCode">The site code.</param>
        /// <param name="defaultValue">The default value.</param><returns>
        /// Returns value
        /// </returns>
        T GetKey<T>(string key, string siteCode, T defaultValue);

        /// <summary>
        /// Gets the key.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="siteCode">The site code.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <param name="useDefaultOnError">if set to <c>true</c> [use default on error].</param><returns>
        /// Returns value
        /// </returns>
        T GetKey<T>(string key, string siteCode, T defaultValue, bool useDefaultOnError);

        #endregion
    }
}

