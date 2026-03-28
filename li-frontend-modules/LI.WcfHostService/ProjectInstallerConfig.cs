using System.Configuration;
using System.Globalization;
using System.Reflection;

namespace LI.WcfHostService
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
                var service = Assembly.GetAssembly(typeof (ProjectInstaller));
                var config = ConfigurationManager.OpenExeConfiguration(service.Location);
                if (config.AppSettings.Settings[key] != null)
                {
                    return config.AppSettings.Settings[key].Value;
                }

                switch (key.Trim().ToLower(CultureInfo.CurrentCulture))
                {
                    case "servicename":
                        return "LIWcfHostService";
                    case "servicedisplayname":
                        return "Legal Intelligence - WCF Services Host";
                    default:
                        return "LIWcfHostService";
                }
            }
            return key;
        }
    }
}
