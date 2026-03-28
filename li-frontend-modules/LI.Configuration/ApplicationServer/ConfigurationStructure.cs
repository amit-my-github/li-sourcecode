using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace LI.Configuration.ApplicationServer
{
    /// <summary>
    /// Configuration structure class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class ConfigurationStructure : IConfigurationStructure
    {
        #region Methods

        /// <summary>
        /// Gets the base path.
        /// </summary><returns>
        /// Returns base path
        /// </returns>
        public string GetBasePath()
        {
            return AppDomain.CurrentDomain.BaseDirectory.TrimEnd(@"\".ToCharArray()) + @"\Config\";
        }

        /// <summary>
        /// Gets the web site directories.
        /// </summary><returns>
        /// Returns web site directories name
        /// </returns>
        public ICollection<string> GetWebsiteDirectories()
        {
            var baseDir = new DirectoryInfo(GetBasePath());
            return (from d in baseDir.GetDirectories()
                    where d.Name.ToUpper(CultureInfo.CurrentCulture).StartsWith(CommonFunctions.WebsiteFolderPrefix, StringComparison.OrdinalIgnoreCase)
                    select Regex.Replace(d.Name, CommonFunctions.WebsiteFolderPrefix, string.Empty, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60))).ToList();
        }

        /// <summary>
        /// Determines whether base folder exist.
        /// </summary><returns>
        /// <c>true</c> if base folder exist; otherwise, <c>false</c>.
        /// </returns>
        public bool IsBaseFolderExist()
        {
            return Directory.Exists(GetBasePath());
        }

        /// <summary>
        /// Reads the config file.
        /// </summary>
        /// <param name="configFile">The config file.</param><returns>
        /// Returns Xml document
        /// </returns>
        public XDocument ReadConfigFile(string configFile)
        {
            return File.Exists(configFile) ? XDocument.Load(configFile) : null;
        }

        /// <summary>
        /// Reads the placeholder file.
        /// </summary>
        /// <param name="placeholderFile">The placeholder file.</param><returns>
        /// Returns Xml document
        /// </returns>
        public XDocument ReadPlaceholderFile(string placeholderFile)
        {
            return File.Exists(placeholderFile) ? XDocument.Load(placeholderFile) : null;
        }

        #endregion
    }
}

