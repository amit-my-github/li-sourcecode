using System;
using System.Collections.Generic;
using System.Threading;

namespace LI.Configuration.ApplicationServer.Config
{
    /// <summary>
    /// Config manager class
    /// </summary>
    public class ConfigManager : IConfigManager
    {
        #region Member variables

        /// <summary>
        /// Dictionary of config
        /// </summary>
        private static Dictionary<string, Dictionary<string, Dictionary<string, string>>> _configs;

        /// <summary>
        /// Read/Write lock
        /// </summary>
        private static readonly ReaderWriterLockSlim Locker = new ReaderWriterLockSlim();

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes the <see cref="ConfigManager" /> class.
        /// </summary>
        public ConfigManager()
        {
            Reader = new ConfigReader();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the reader.
        /// </summary>
        /// <value>
        /// The reader.
        /// </value>
        public IConfigReader Reader { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Reloads the config.
        /// </summary>
        /// <param name="configName">Name of the config.</param>
        public void ReloadConfig(string configName)
        {
            Locker.EnterWriteLock();
            try
            {
                _configs = Reader.Read(configName, _configs);
            }
            finally
            {
                Locker.ExitWriteLock();
            }
        }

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        public T GetKeyInternal<T>(string configName, string key, string siteCode)
        {
            bool keyExits;
            var value = GetValue(configName, key, siteCode, default(T), out keyExits);
            if (keyExits)
            {
                return value;
            }
            throw new Exception("Config key:" + key + " doesn't found.");
        }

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
        public T GetKeyInternal<T>(string configName, string key, string siteCode, T defaultValue)
        {
            bool keyExits;
            return GetValue(configName, key, siteCode, defaultValue, out keyExits);
        }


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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public T GetKeyInternal<T>(string configName, string key, string siteCode, T defaultValue, bool useDefaultOnError)
        {
            bool keyExits;
            if (useDefaultOnError)
            {
                try
                {
                    return GetValue(configName, key, siteCode, defaultValue, out keyExits);
                }
                catch
                {
                    return defaultValue;
                }
            }
            return GetValue(configName, key, siteCode, defaultValue, out keyExits);
        }

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="configName">Name of the configuration.</param>
        /// <param name="key">The key.</param>
        /// <param name="siteCode">The site code.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <param name="keyExits">if set to <c>true</c> key exits.</param>
        /// <returns>Returns value</returns>
        private T GetValue<T>(string configName, string key, string siteCode, T defaultValue, out bool keyExits)
        {
            object value = null;
            keyExits = false;
            Locker.EnterUpgradeableReadLock();
            try
            {
                if (_configs == null || !_configs.ContainsKey(configName))
                {
                    ReloadConfig(configName);
                }
                if (_configs != null && _configs.Count > 0 && _configs.ContainsKey(configName) && _configs[configName] != null && _configs[configName].Count > 0)
                {
                    if (_configs[configName].ContainsKey(Constants.ConfigurationData.DefaultConfigKey) && _configs[configName][Constants.ConfigurationData.DefaultConfigKey] != null && _configs[configName][Constants.ConfigurationData.DefaultConfigKey].Count > 0 && _configs[configName][Constants.ConfigurationData.DefaultConfigKey].ContainsKey(key))
                    {
                        value = _configs[configName][Constants.ConfigurationData.DefaultConfigKey][key];
                        keyExits = true;
                    }
                    if (!string.IsNullOrWhiteSpace(siteCode) && _configs[configName].ContainsKey(siteCode) && _configs[configName][siteCode] != null && _configs[configName][siteCode].Count > 0 && _configs[configName][siteCode].ContainsKey(key))
                    {
                        value = _configs[configName][siteCode][key];
                        keyExits = true;
                    }
                }
                if (keyExits)
                {
                    return CommonFunctions.GetValue(value, defaultValue);
                }
                else if (defaultValue != null)
                {
                    return defaultValue;
                }
                else
                {
                    return default(T);
                }
            }
            finally
            {
                Locker.ExitUpgradeableReadLock();
            }
        }

        #endregion
    }
}
