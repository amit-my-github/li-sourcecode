using LI.Core.Caching.DistributedCache;
using LI.Core.Caching.MemoryCache;
using System;
using System.Globalization;

namespace LI.Core.Caching.CustomCache
{
    /// <summary>
    /// Custom cache client class
    /// </summary>
    public class CustomCacheClient : ICustomCacheClient
    {
        #region Member variables

        /// <summary>
        /// The main version key
        /// </summary>
        private const string MainVersionKey = "CC_{0}_ExpireOn";

        /// <summary>
        /// The grace period in minute
        /// </summary>
        private const int GracePeriod = 60;

        /// <summary>
        /// The expire value
        /// </summary>
        private const string ExpireValue = "XXXX";

        /// <summary>
        /// The distributed cache client
        /// </summary>
        private readonly IDistributedCacheClient _distributedCacheClient;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomCacheClient" /> class.
        /// </summary>
        /// <param name="distributedCacheClient">The distributed cache client.</param>
        public CustomCacheClient(IDistributedCacheClient distributedCacheClient)
        {
            _distributedCacheClient = distributedCacheClient;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Puts the specified key.
        /// </summary>
        /// <typeparam name="T">Type of value.</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <returns>
        ///   <c>true</c> if the specified key is successfully stored; otherwise, <c>false</c>.
        /// </returns>
        public bool Put<T>(string key, T value)
        {
            return Put(key, value, DateTime.Now.AddHours(24));
        }

        /// <summary>
        /// Puts the specified key.
        /// </summary>
        /// <typeparam name="T">Type of value.</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <param name="expiryAt">The expiry at.</param>
        /// <returns>
        ///   <c>true</c> if the specified key is successfully stored; otherwise, <c>false</c>.
        /// </returns>
        public bool Put<T>(string key, T value, DateTime expiryAt)
        {
            return Put(key, value, expiryAt, false);
        }

        /// <summary>
        /// Puts the specified key.
        /// </summary>
        /// <typeparam name="T">Type of value.</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <param name="expiryAt">The expiry at.</param>
        /// <param name="updateExpiryForcefully">if set to <c>true</c> [update expiry forcefully].</param>
        /// <returns>
        ///   <c>true</c> if the specified key is successfully stored; otherwise, <c>false</c>.
        /// </returns>
        public bool Put<T>(string key, T value, DateTime expiryAt, bool updateExpiryForcefully)
        {
            var version = GetVersionKey(key);
            if (string.IsNullOrWhiteSpace(version) || string.Equals(version, ExpireValue))
            {
                version = Guid.NewGuid().ToString();
                updateExpiryForcefully = true;
            }
            if (updateExpiryForcefully)
            {
                MemoryCacheClient.Put(key, new CustomCacheItem<T>
                    {
                        Version = version,
                        Data = value
                    }, new DateTimeOffset(expiryAt));
                return _distributedCacheClient.Store(string.Format(CultureInfo.InvariantCulture, MainVersionKey, key), version, expiryAt);
            }
            MemoryCacheClient.Put(key, new CustomCacheItem<T>
                {
                    Version = version,
                    Data = value
                }, new DateTimeOffset(expiryAt));
            return true;
        }

        /// <summary>
        /// Gets the item.
        /// </summary>
        /// <typeparam name="T">Type of value.</typeparam>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns value
        /// </returns>
        public T GetItem<T>(string key)
        {
            var version = GetVersionKey(key);
            var data = MemoryCacheClient.GetItem<CustomCacheItem<T>>(key);
            return IsValidCache(data, version) ? data.Data : default(T);
        }

        /// <summary>
        /// Removes the specified key.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>
        ///   <c>true</c> if the specified key is successfully removed; otherwise, <c>false</c>.
        /// </returns>
        public bool Remove(string key)
        {
            if (_distributedCacheClient.Store(string.Format(CultureInfo.InvariantCulture, MainVersionKey, key), ExpireValue, DateTime.Now.AddMinutes(GracePeriod)))
            {
                MemoryCacheClient.Remove(key);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Sets the expired.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>
        ///   <c>true</c> if the specified key is successfully expired; otherwise, <c>false</c>.
        /// </returns>
        public bool SetExpired(string key)
        {
            return Remove(key);
        }

        /// <summary>
        /// Gets the version key.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns version key
        /// </returns>
        private string GetVersionKey(string key)
        {
            return _distributedCacheClient.GetItem<string>(string.Format(CultureInfo.InvariantCulture, MainVersionKey, key));
        }

        /// <summary>
        /// Determines whether [the specified cache is valid].
        /// </summary>
        /// <typeparam name="T">Type of data</typeparam>
        /// <param name="data">The data.</param>
        /// <param name="version">The version.</param>
        /// <returns>Returns true if valid; otherwise false</returns>
        private static bool IsValidCache<T>(CustomCacheItem<T> data, string version)
        {
            var isValid = false;
            if (!string.IsNullOrWhiteSpace(version) && data != null && string.Equals(data.Version, version))
            {
                isValid = true;
            }
            else if (string.IsNullOrWhiteSpace(version) && data != null && data.AddedOn > DateTime.Now.AddMinutes(-1 * GracePeriod))
            {
                //Due to hiccup distributed cache not working properly and version key from distributed cache may not available. This is handle by this block and prevent unnecessary cache fill-up
                isValid = true;
            }
            return isValid;
        }

        #endregion
    }
}
