using System.Configuration;
using System.Globalization;
using System.Reflection;

namespace LI.MQListenerService
{
    /// <summary>
    /// Project installer configuration class
    /// </summary>
    public static class ProjectInstallerConfig
    {
        /// <summary>
        /// Gets the configuration value.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>
        /// Returns value
        /// </returns>
        public static string GetConfigValue(string key)
        {
            if (!string.IsNullOrWhiteSpace(key))
            {
                Assembly service = Assembly.GetAssembly(typeof (ProjectInstaller));
                Configuration config = ConfigurationManager.OpenExeConfiguration(service.Location);
                if (config.AppSettings.Settings[key] != null)
                {
                    return config.AppSettings.Settings[key].Value;
                }

                switch (key.Trim().ToLower(CultureInfo.CurrentCulture))
                {
                    case "servicename":
                        return "LIMQListenerService";
                    case "servicedisplayname":
                        return "Legal Intelligence - Messaging Queue Listener";
                    default:
                        return "LIMQListenerService";
                }
            }
            return key;
        }
    }
}
