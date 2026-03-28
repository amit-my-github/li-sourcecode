using System;

namespace LI.Core.Caching.DistributedCache
{
    /// <summary>
    /// Interface for the distributed cache client.
    /// </summary>
    public interface IDistributedCacheClient
    {
        /// <summary>
        /// Gets the specified key.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <returns>Returns value of key</returns>
        T GetItem<T>(string key);

        /// <summary>
        /// Stores the specified key.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <returns>Returns true if success; otherwise false.</returns>
        bool Store<T>(string key, T value);

        /// <summary>
        /// Stores the specified key.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <param name="expiresAt">The expires at.</param>
        /// <returns>Returns true if success; otherwise false.</returns>
        bool Store<T>(string key, T value, DateTime expiresAt);

        /// <summary>
        /// Stores the specified key.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <param name="validFor">The valid for.</param>
        /// <returns>Returns true if success; otherwise false.</returns>
        bool Store<T>(string key, T value, TimeSpan validFor);

        /// <summary>
        /// Removes the specified key.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>Returns true if success; otherwise false.</returns>
        bool Remove(string key);

        /// <summary>
        /// Flushes all.
        /// </summary>
        void FlushAll();
    }
}
