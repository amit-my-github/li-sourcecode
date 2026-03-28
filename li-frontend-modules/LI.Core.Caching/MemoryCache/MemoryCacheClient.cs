using System;
using System.Runtime.Caching;

namespace LI.Core.Caching.MemoryCache
{
    /// <summary>
    /// Memory cache client class
    /// </summary>
    public static class MemoryCacheClient
    {
        #region Member variables

        /// <summary>
        /// The default cache
        /// </summary>
        private static readonly ObjectCache DefaultCache = new System.Runtime.Caching.MemoryCache("LIMemoryCache");

        #endregion

        #region Methods

        /// <summary>
        /// Puts the specified key.
        /// </summary>
        /// <typeparam name="T">Type of value.</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        public static void Put<T>(string key, T value)
        {
            DefaultCache.Set(key, value, ObjectCache.InfiniteAbsoluteExpiration);
        }

        /// <summary>
        /// Puts the specified key.
        /// </summary>
        /// <typeparam name="T">Type of value.</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <param name="policy">The policy.</param>
        public static void Put<T>(string key, T value, CacheItemPolicy policy)
        {
            DefaultCache.Set(key, value, policy);
        }

        /// <summary>
        /// Puts the specified key.
        /// </summary>
        /// <typeparam name="T">Type of value.</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <param name="absoluteExpiration">The absolute expiration.</param>
        public static void Put<T>(string key, T value, DateTimeOffset absoluteExpiration)
        {
            DefaultCache.Set(key, value, absoluteExpiration);
        }

        /// <summary>
        /// Gets the item.
        /// </summary>
        /// <typeparam name="T">Type of value.</typeparam>
        /// <param name="key">The key.</param><returns>
        /// Returns item's value
        /// </returns>
        public static T GetItem<T>(string key)
        {
            return (T)DefaultCache.Get(key);
        }

        /// <summary>
        /// Removes the specified key.
        /// </summary>
        /// <param name="key">The key.</param>
        public static void Remove(string key)
        {
            if (DefaultCache.Contains(key))
            {
                DefaultCache.Remove(key);
            }
        }

        #endregion
    }
}
