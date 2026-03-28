using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace LI.Configuration.ApplicationServer.Config
{
    /// <summary>
    /// Config reader class
    /// </summary>
    public class ConfigReader : IConfigReader
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigReader" /> class.
        /// </summary>
        public ConfigReader()
        {
            ConfigStructure = new ConfigurationStructure();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Config structure
        /// </summary>
        public IConfigurationStructure ConfigStructure { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Reads the specified config name.
        /// </summary>
        /// <param name="configurationFile">The configuration file.</param>
        /// <param name="configurations">The configurations.</param>
        /// <returns>Returns configurations</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        public Dictionary<string, Dictionary<string, Dictionary<string, string>>> Read(string configurationFile, Dictionary<string, Dictionary<string, Dictionary<string, string>>> configurations)
        {
            var subSites = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            var basePath = ConfigStructure.GetBasePath();
            if (ConfigStructure.IsBaseFolderExist())
            {
                Dictionary<string, string> basePlaceholders = null;
                var baseConfigKey = ParseConfig(configurationFile, basePath, null, ref basePlaceholders);

                // Add default config
                if (baseConfigKey?.Count > 0)
                {
                    subSites.Add(Constants.ConfigurationData.DefaultConfigKey, baseConfigKey);
                }
                var dirs = ConfigStructure.GetWebsiteDirectories();
                Dictionary<string, string> localPlaceHolders = null;
                if (dirs?.Count > 0)
                {
                    foreach (var siteDir in dirs)
                    {
#pragma warning disable S1075 // URIs should not be hardcoded
                        var siteConfigKey = ParseConfig(configurationFile, basePath + CommonFunctions.GetWebsiteDirectoryName(siteDir) + @"\", basePlaceholders, ref localPlaceHolders);
#pragma warning restore S1075 // URIs should not be hardcoded
                        subSites.Add(siteDir, siteConfigKey);
                    }
                }
            }
            else
            {
#pragma warning disable S112 // General exceptions should never be thrown
                throw new Exception("\"" + basePath + "\" directory doesn't exist.");
#pragma warning restore S112 // General exceptions should never be thrown
            }

            if (configurations == null)
            {
                configurations = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>(StringComparer.OrdinalIgnoreCase);
            }
            if (configurations.ContainsKey(configurationFile))
            {
                configurations[configurationFile] = subSites;
            }
            else
            {
                configurations.Add(configurationFile, subSites);
            }
            return configurations;
        }

        /// <summary>
        /// Parse the placeholder file.
        /// </summary>
        /// <param name="placeholderFile">The placeholder file.</param>
        /// <param name="placeholders">The placeholders.</param>
        /// <returns>Returns placeholders</returns>
        public Dictionary<string, string> ParsePlaceholder(string placeholderFile, Dictionary<string, string> placeholders)
        {
            if (!string.IsNullOrWhiteSpace(placeholderFile) && placeholders != null)
            {
                var xmlDoc = ConfigStructure.ReadPlaceholderFile(placeholderFile);
                if (xmlDoc != null)
                {
                    var placeholderTags = xmlDoc.Descendants(Constants.PlaceholderXmlTags.Placeholder).Where(p => p.HasAttributes).Select(p => new { Key = p.Attribute(Constants.PlaceholderXmlTags.NameAttribute)?.Value.Trim(), Value = p.Attribute(Constants.PlaceholderXmlTags.ValueAttribute) != null ? p.Attribute(Constants.PlaceholderXmlTags.ValueAttribute)?.Value : p.Value }).ToList();
                    if (placeholderTags.Count > 0)
                    {
                        foreach (var item in placeholderTags)
                        {
                            if (placeholders.ContainsKey(item.Key))
                            {
                                placeholders[item.Key] = item.Value;
                            }
                            else
                            {
                                placeholders.Add(item.Key, item.Value);
                            }
                        }
                    }
                }
            }
            return placeholders;
        }

        /// <summary>
        /// Parse the config file.
        /// </summary>
        /// <param name="configName">Name of the config.</param>
        /// <param name="configPath">The config path.</param>
        /// <param name="basePlaceholders">The base placeholders.</param>
        /// <param name="localPlaceHolders">The local place holders.</param><returns>
        /// Returns config items
        /// </returns>
        private Dictionary<string, string> ParseConfig(string configName, string configPath, Dictionary<string, string> basePlaceholders, ref Dictionary<string, string> localPlaceHolders)
        {
            var keys = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var configFile = configPath + configName;
            var xmlDoc = ConfigStructure.ReadConfigFile(configFile);
            if (xmlDoc != null)
            {
                var placeholders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                var placeHolderFiles = GetPlaceholderFiles(xmlDoc);
                if (placeHolderFiles?.Count > 0)
                {
                    foreach (var phFile in placeHolderFiles)
                    {
                        var file = phFile;
                        if (!Path.IsPathRooted(file))
                        {
                            //Get Full path
                            file = Path.GetFullPath(configPath + file);
                        }
                        ParsePlaceholder(file, placeholders);
                    }
                }
                // Get config keys
                var parametersTags = xmlDoc.Descendants(Constants.ConfigurationDataXmlTags.Parameters).Select(x => x).ToList();
                if (parametersTags.Count > 0)
                {
                    var parameterTags = parametersTags[0].Descendants(Constants.ConfigurationDataXmlTags.Parameter).Where(p => p.HasAttributes).Select(p => new { Key = p.Attribute(Constants.ConfigurationDataXmlTags.NameAttribute)?.Value.Trim(), Value = p.Attribute(Constants.ConfigurationDataXmlTags.ValueAttribute) != null ? p.Attribute(Constants.ConfigurationDataXmlTags.ValueAttribute)?.Value : p.Value }).ToList();
                    if (parameterTags.Count > 0)
                    {
                        foreach (var item in parameterTags)
                        {
                            var keyValue = CommonFunctions.ReplacePlaceholder(item.Value, placeholders, basePlaceholders);
                            if (keys.ContainsKey(item.Key))
                            {
                                keys[item.Key] = keyValue;
                            }
                            else
                            {
                                keys.Add(item.Key, keyValue);
                            }
                        }
                    }
                }
                localPlaceHolders = placeholders;
            }
            return keys;
        }

        /// <summary>
        /// Gets the place holder files.
        /// </summary>
        /// <param name="xmlDoc">The XML document.</param>
        /// <returns>
        /// Returns place holder file.
        /// </returns>
        private static List<string> GetPlaceholderFiles(XDocument xmlDoc)
        {
            var placeHolderFiles = new List<string>();
            var placeholdersTags = xmlDoc.Descendants(Constants.ConfigurationDataXmlTags.Placeholders).Select(x => x).ToList();
            if (placeholdersTags.Count > 0)
            {
                var includedTags = placeholdersTags[0].Descendants(Constants.ConfigurationDataXmlTags.Include).Select(x => x);
                placeHolderFiles.AddRange(includedTags.Where(x => !string.IsNullOrWhiteSpace(x.Value)).Select(x => x.Value.Trim()));
            }
            return placeHolderFiles;
        }

        #endregion
    }
}

