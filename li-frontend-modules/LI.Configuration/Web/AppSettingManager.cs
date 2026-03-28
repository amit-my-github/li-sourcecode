using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;

namespace LI.Configuration.Web
{
    /// <summary>
    /// App setting manager class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class AppSettingManager : IAppSettingManager
    {
        #region Member variables

        /// <summary>
        /// Dictionary of regular expression config
        /// </summary>
        private static Dictionary<string, string> _configKeys;

        /// <summary>
        /// PlaceHolder files
        /// </summary>
        private static List<string> _placeholderFiles;

        /// <summary>
        /// Watcher list
        /// </summary>
        private static List<FileSystemWatcher> _watcherList;

        /// <summary>
        /// Read/Write lock
        /// </summary>
        private static readonly ReaderWriterLockSlim Locker = new ReaderWriterLockSlim();

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets or sets the log file path.
        /// </summary>
        /// <value>
        /// The log file path.
        /// </value>
        public static string LogFilePath { get; set; }

        /// <summary>
        /// Gets or sets the application setting file path.
        /// </summary>
        /// <value>
        /// The application setting file path.
        /// </value>
        public static string AppSettingFilePath { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Reloads the config.
        /// </summary>
        public void ReloadConfig()
        {
            Locker.EnterWriteLock();
            try
            {
                _placeholderFiles = new List<string>();
                _configKeys = Read();
                ConfigureFileSystemWatcher();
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
        /// <param name="key">The key.</param><returns>
        /// Returns value
        /// </returns>
        public T GetKeyInternal<T>(string key)
        {
            return GetValue(key, default(T));
        }

        /// <summary>
        /// Gets the key internal.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="defaultValue">The default value.</param><returns>
        /// Returns value
        /// </returns>
        public T GetKeyInternal<T>(string key, T defaultValue)
        {
            return GetValue(key, defaultValue);
        }

        /// <summary>
        /// Gets the key internal.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <param name="useDefaultOnError">if set to <c>true</c> [use default on error].</param><returns>
        /// Returns value
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public T GetKeyInternal<T>(string key, T defaultValue, bool useDefaultOnError)
        {
            if (useDefaultOnError)
            {
                try
                {
                    return GetValue(key, defaultValue);
                }
                catch
                {
                    return defaultValue;
                }
            }
            return GetValue(key, defaultValue);
        }

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="defaultValue">The default value.</param><returns>
        /// Returns value
        /// </returns>
        private T GetValue<T>(string key, T defaultValue)
        {
            object value = null;
            var keyExists = false;

            Locker.EnterUpgradeableReadLock();
            try
            {
                if (_configKeys == null)
                {
                    ReloadConfig();
                }
                if (_configKeys?.Count > 0 && _configKeys.ContainsKey(key))
                {
                    value = _configKeys[key];
                    keyExists = true;
                }
                if (keyExists)
                {
                    return ApplicationServer.CommonFunctions.GetValue(value, defaultValue);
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

        /// <summary>
        /// Reads config.
        /// </summary>
        /// <returns>The configs.</returns>
        private static Dictionary<string, string> Read()
        {
            var keys = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (ConfigurationManager.AppSettings.Count > 0)
            {
                var placehoderSetting = new PlaceholderSettings();
                placehoderSetting.ReadPlaceholderSettings();
                var placeholders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                if (placehoderSetting.Files != null && placehoderSetting.Files.Count > 0)
                {
                    var files = placehoderSetting.Files.OrderBy(f => f.Key).Select(f => f.Value).ToList();
                    foreach (var phFile in files)
                    {
                        var file = phFile;
                        if (!Path.IsPathRooted(file))
                        {
                            file = Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory + file);
                        }
                        var reader = new ApplicationServer.Config.ConfigReader();
                        placeholders = reader.ParsePlaceholder(file, placeholders);
                        _placeholderFiles.Add(file);
                    }
                }
                foreach (string key in ConfigurationManager.AppSettings)
                {
                    var keyValue = ApplicationServer.CommonFunctions.ReplacePlaceholder(ConfigurationManager.AppSettings[key], placeholders, null);
                    if (keys.ContainsKey(key))
                    {
                        keys[key] = keyValue;
                    }
                    else
                    {
                        keys.Add(key, keyValue);
                    }
                }
            }
            return keys;
        }

        /// <summary>
        /// Configures the file system watcher.
        /// </summary>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Configuration.Web.AppSettingManager.LogMessage(System.String)")]
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private void ConfigureFileSystemWatcher()
        {
            try
            {
                // Reset old watcher
                if (_watcherList?.Count > 0)
                {
                    foreach (var w in _watcherList)
                    {
                        w.EnableRaisingEvents = false;
                        w.Dispose();
                    }
                }
                _watcherList = new List<FileSystemWatcher>();

                var appSettingsBasePath = AppDomain.CurrentDomain.BaseDirectory;
                if (!string.IsNullOrWhiteSpace(AppSettingFilePath))
                {
                    appSettingsBasePath = AppSettingFilePath.TrimEnd(@"\".ToCharArray()) + @"\";
                }

                var watcher = new FileSystemWatcher
                {
                    Path = appSettingsBasePath,
                    Filter = "AppSettings.config",
                    NotifyFilter = NotifyFilters.CreationTime | NotifyFilters.LastWrite | NotifyFilters.Size,
                    IncludeSubdirectories = true
                };
                watcher.Changed += ConfigurationChanged;
                watcher.Renamed += ConfigurationChanged;
                watcher.Deleted += ConfigurationChanged;
                watcher.Created += ConfigurationChanged;
                watcher.EnableRaisingEvents = true;
                _watcherList.Add(watcher);

                if (_placeholderFiles != null && _placeholderFiles.Count > 0)
                {
                    foreach (string phFile in _placeholderFiles)
                    {
                        if (!string.IsNullOrWhiteSpace(phFile))
                        {
                            var i = phFile.LastIndexOf(@"\", StringComparison.Ordinal);
                            if (i > -1)
                            {
                                watcher = new FileSystemWatcher
                                {
                                    Path = phFile.Substring(0, i),
                                    Filter = phFile.Substring(i + 1),
                                    NotifyFilter = NotifyFilters.CreationTime | NotifyFilters.LastWrite | NotifyFilters.Size,
                                    IncludeSubdirectories = true
                                };
                                watcher.Changed += ConfigurationChanged;
                                watcher.Renamed += ConfigurationChanged;
                                watcher.Deleted += ConfigurationChanged;
                                watcher.Created += ConfigurationChanged;
                                watcher.EnableRaisingEvents = true;
                                _watcherList.Add(watcher);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage("[Description]: " + ex.Message);
            }
          
        }

        /// <summary>
        /// Configurations the changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="FileSystemEventArgs" /> instance containing the event data.</param>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Configuration.Web.AppSettingManager.LogMessage(System.String)")]
        private void ConfigurationChanged(object sender, FileSystemEventArgs e)
        {
            Thread.Sleep(2000);
            ReloadConfig();
            LogMessage("[Description]: Configuration reloaded." + Environment.NewLine + "[Reason]: " + e.FullPath + " " + e.ChangeType);
        }

        /// <summary>
        /// Logs the message.
        /// </summary>
        /// <param name="message">The message.</param>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Configuration.Web.AppSettingManager.LogMessage(System.String)")]
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private static void LogMessage(string message)
        {
            if (!string.IsNullOrWhiteSpace(LogFilePath))
            {
                try
                {
                    if (!File.Exists(LogFilePath))
                    {
                        var dir = Path.GetDirectoryName(LogFilePath);
                        if (!string.IsNullOrWhiteSpace(dir) && !Directory.Exists(dir))
                        {
                            Directory.CreateDirectory(dir);
                        }
                    }
                    File.AppendAllText(LogFilePath, @"[" + DateTime.Now.ToString(CultureInfo.InvariantCulture) + @"]" + Environment.NewLine + message + Environment.NewLine);
                }
                catch
                {
                    // ignored
                }
            }
        }

        #endregion
    }
}
