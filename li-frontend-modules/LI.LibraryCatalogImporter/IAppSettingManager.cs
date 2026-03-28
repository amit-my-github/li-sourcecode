namespace LI.LibraryCatalogImporter
{
    /// <summary>
    /// App setting manager interface
    /// </summary>
    public interface IAppSettingManager
    {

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
    }
}