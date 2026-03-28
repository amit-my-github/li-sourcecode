using System;

namespace LI.Core.Caching.CustomCache
{
    /// <summary>
    /// Interface for the custom cache client.
    /// </summary>
    public interface ICustomCacheClient
    {
        #region Methods

        /// <summary>
        /// Puts the specified key.
        /// </summary>
        /// <typeparam name="T">Type of value.</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <returns><c>true</c> if the specified key is successfully stored; otherwise, <c>false</c>.</returns>
        bool Put<T>(string key, T value);

        /// <summary>
        /// Puts the specified key.
        /// </summary>
        /// <typeparam name="T">Type of value.</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <param name="expiryAt">The expiry at.</param>
        /// <returns><c>true</c> if the specified key is successfully stored; otherwise, <c>false</c>.</returns>
        bool Put<T>(string key, T value, DateTime expiryAt);

        /// <summary>
        /// Puts the specified key.
        /// </summary>
        /// <typeparam name="T">Type of value.</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <param name="expiryAt">The expiry at.</param>
        /// <param name="updateExpiryForcefully">if set to <c>true</c> [update expiry forcefully].</param>
        /// <returns><c>true</c> if the specified key is successfully stored; otherwise, <c>false</c>.</returns>
        bool Put<T>(string key, T value, DateTime expiryAt, bool updateExpiryForcefully);

        /// <summary>
        /// Gets the item.
        /// </summary>
        /// <typeparam name="T">Type of value.</typeparam>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns value
        /// </returns>
        T GetItem<T>(string key);

        /// <summary>
        /// Removes the specified key.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns><c>true</c> if the specified key is successfully removed; otherwise, <c>false</c>.</returns>
        bool Remove(string key);

        /// <summary>
        /// Sets the expired.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>
        /// <c>true</c> if the specified key is successfully expired; otherwise, <c>false</c>.
        /// </returns>
        bool SetExpired(string key);

        #endregion
    }
}
