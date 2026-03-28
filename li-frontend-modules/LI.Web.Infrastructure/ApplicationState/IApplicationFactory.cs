namespace LI.Web.Infrastructure.ApplicationState
{
    /// <summary>
    /// Interface for the ApplicationFactory
    /// </summary>
    public interface IApplicationFactory
    {
        /// <summary>
        /// Gets the item.
        /// </summary>
        /// <typeparam name="T">The Type - T</typeparam>
        /// <param name="key">The Application key.</param>
        /// <returns>Returns Application Data</returns>
        T GetItem<T>(string key);

        /// <summary>
        /// Gets the item.
        /// </summary>
        /// <typeparam name="T">The Type - T</typeparam>
        /// <param name="key">The Application key.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <returns>Returns Application Data</returns>
        T GetItem<T>(string key, T defaultValue);

        /// <summary>
        /// Sets the item.
        /// </summary>
        /// <typeparam name="T">The type T</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        void SetItem<T>(string key, T value);

        /// <summary>
        /// Removes the specified key.
        /// </summary>
        /// <param name="key">The key.</param>
        void Remove(string key);

        /// <summary>
        /// Removes all Application key.
        /// </summary>
        void RemoveAll();
    }
}
