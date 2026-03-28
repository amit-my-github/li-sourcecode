using Amazon.ElastiCacheCluster;
using Enyim.Caching;
using Enyim.Caching.Configuration;
using Enyim.Caching.Memcached;
using LI.Core.Caching.DistributedCache.Configuration;
using LI.Logging.Log4NetLogger;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Threading;

namespace LI.Core.Caching.DistributedCache
{
    /// <summary>
    /// Default memcached client class
    /// </summary>
    /// <seealso cref="IDistributedCacheClient" />
    public class DefaultMemcachedClient : IDistributedCacheClient
    {
        #region Member variables

        /// <summary>
        /// The client
        /// </summary>
        private static IMemcachedClient _client;

        /// <summary>
        /// Read/Write lock
        /// </summary>
        private static readonly ReaderWriterLockSlim Locker = new ReaderWriterLockSlim();

        /// <summary>
        /// The key prefix
        /// </summary>
        private static string _keyPrefix = string.Empty;

        #endregion

        #region Methods

        /// <summary>
        /// Gets the specified key.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns value of key
        /// </returns>
        public T GetItem<T>(string key)
        {
            InitializeClient();
            var data = _client.Get<string>(GetKey(key));
            return data == null ? default : JsonConvert.DeserializeObject<T>(data);
        }

        /// <summary>
        /// Stores the specified key.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool Store<T>(string key, T value)
        {
            InitializeClient();
            var result = _client.Store(StoreMode.Set, GetKey(key), SerializeObject(value));
            if (!result)
            {
                ApplicationLogManager.Logger.Warn($"Memcached client - Unable to store {key} key.");
            }
            return result;
        }

        /// <summary>
        /// Stores the specified key.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <param name="expiresAt">The expires at.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool Store<T>(string key, T value, DateTime expiresAt)
        {
            InitializeClient();
            var result = _client.Store(StoreMode.Set, GetKey(key), SerializeObject(value), expiresAt);
            if (!result)
            {
                ApplicationLogManager.Logger.Warn($"Memcached client - Unable to store {key} key.");
            }
            return result;
        }

        /// <summary>
        /// Stores the specified key.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <param name="validFor">The valid for.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool Store<T>(string key, T value, TimeSpan validFor)
        {
            InitializeClient();
            var result = _client.Store(StoreMode.Set, GetKey(key), SerializeObject(value), validFor);
            if (!result)
            {
                ApplicationLogManager.Logger.Warn($"Memcached client - Unable to store {key} key.");
            }
            return result;
        }

        /// <summary>
        /// Removes the specified key.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool Remove(string key)
        {
            InitializeClient();
            return _client.Remove(GetKey(key));
        }

        /// <summary>
        /// Flushes all.
        /// </summary>
        public void FlushAll()
        {
            InitializeClient();
            _client.FlushAll();
        }

        /// <summary>
        /// Serializes the object.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string SerializeObject<T>(T value)
        {
            return JsonConvert.SerializeObject(value);
        }

        /// <summary>
        /// Gets the key.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string GetKey(string key)
        {
            return !string.IsNullOrWhiteSpace(_keyPrefix) ? $"{_keyPrefix}_{key}" : key;
        }

        /// <summary>
        /// Initializes the client.
        /// </summary>
        /// <exception cref="MemcachedClientException">
        /// Missing ElastiCacheCluster configuration.
        /// or
        /// Missing Servers configuration.
        /// </exception>
        private static void InitializeClient()
        {
            if (IsClientInitialized()) return;
            Locker.EnterUpgradeableReadLock();
            try
            {
                if (_client == null)
                {
                    Locker.EnterWriteLock();
                    try
                    {
                        ApplicationLogManager.Logger.Info("Initializing memcached client...");
                        var configuration = GetConfiguration();
                        if (configuration.EnableAWSElastiCache)
                        {
                            if (configuration.ElastiCacheCluster != null)
                            {
                                var config = new ElastiCacheClusterConfig(configuration.ElastiCacheCluster.Host, configuration.ElastiCacheCluster.Port)
                                {
                                    SocketPool = { ConnectionTimeout = TimeSpan.FromSeconds(configuration.ConnectionTimeout), MaxPoolSize = configuration.MaxPoolSize },
                                    KeyTransformer = new TigerHashKeyTransformer()
                                };
                                _client = new MemcachedClient(config);
                            }
                            else
                            {
                                throw new MemcachedClientException("Missing elasti cache cluster configuration.");
                            }
                        }
                        else
                        {
                            if (configuration.Servers != null && configuration.Servers.Count > 0)
                            {
                                var config = new MemcachedClientConfiguration
                                {
                                    SocketPool = { ConnectionTimeout = TimeSpan.FromSeconds(configuration.ConnectionTimeout), MaxPoolSize = configuration.MaxPoolSize },
                                    KeyTransformer = new TigerHashKeyTransformer()
                                };
                                foreach (var server in configuration.Servers)
                                {
                                    config.AddServer(server.Host, server.Port);
                                }
                                _client = new MemcachedClient(config);
                            }
                            else
                            {
                                throw new MemcachedClientException("Missing Servers configuration.");
                            }
                        }

                        _keyPrefix = configuration.KeyPrefix;
                    }
                    finally
                    {
                        Locker.ExitWriteLock();
                    }
                }
            }
            finally
            {
                Locker.ExitUpgradeableReadLock();
            }
        }

        /// <summary>
        /// Determines whether client is initialized.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if client is initialized; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsClientInitialized()
        {
            return _client != null;
        }

        /// <summary>
        /// Gets the configuration.
        /// </summary>
        /// <returns>
        /// Returns Memcached configuration
        /// </returns>
        /// <exception cref="MemcachedClientException">Missing MemcachedConfiguration.json file.</exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "MemcachedConfiguration")]
        private static MemcachedConfiguration GetConfiguration()
        {
            var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Config\MemcachedConfiguration.json");
            if (!File.Exists(filePath))
            {
                throw new MemcachedClientException("Missing MemcachedConfiguration.json file.");
            }
            var content = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<MemcachedConfiguration>(content);
        }

        #endregion
    }
}
