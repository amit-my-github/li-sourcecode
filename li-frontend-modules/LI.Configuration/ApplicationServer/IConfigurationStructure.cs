using System.Collections.Generic;
using System.Xml.Linq;

namespace LI.Configuration.ApplicationServer
{
    /// <summary>
    /// Interface for the configuration structure.
    /// </summary>
    public interface IConfigurationStructure
    {
        #region Methods

        /// <summary>
        /// Gets the base path.
        /// </summary><returns>
        /// Returns base path
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        string GetBasePath();

        /// <summary>
        /// Determines whether [is base folder exist].
        /// </summary><returns>
        /// <c>true</c> if [is base folder exist]; otherwise, <c>false</c>.
        /// </returns>
        bool IsBaseFolderExist();

        /// <summary>
        /// Gets the web site directories.
        /// </summary><returns>
        /// Returns web site directories name
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetWebsiteDirectories();

        /// <summary>
        /// Reads the placeholder file.
        /// </summary>
        /// <param name="placeholderFile">The placeholder file.</param>
        /// <returns>
        /// Returns Xml document
        /// </returns>
        XDocument ReadPlaceholderFile(string placeholderFile);

        /// <summary>
        /// Reads the config file.
        /// </summary>
        /// <param name="configFile">The config file.</param><returns>
        /// Returns Xml document
        /// </returns>
        XDocument ReadConfigFile(string configFile);

        #endregion
    }
}

