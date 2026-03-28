using System.Configuration;
using System.Diagnostics.CodeAnalysis;

namespace LI.LibraryCatalogImporter
{
    /// <summary>
    /// App Setting Wrapper Class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class AppSettingManager : IAppSettingManager
    {
       
        /// <summary>
        /// Gets the key internal.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="key">The key.</param>
        /// <returns>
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
        /// <param name="defaultValue">The default value.</param>
        /// <returns>
        /// Returns value
        /// </returns>
        public T GetKeyInternal<T>(string key, T defaultValue)
        {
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
        private static T GetValue<T>(string key, T defaultValue)
        {
            object value = null;
            var keyExists = false;
            if (ConfigurationManager.AppSettings.Count > 0)
            {
                value = ConfigurationManager.AppSettings.Get(key);
                keyExists = value != null;
            }
            if (keyExists)
            {
                return Configuration.ApplicationServer.CommonFunctions.GetValue(value, defaultValue);
            }
            return defaultValue != null ? defaultValue : default(T);
        }
    }
}