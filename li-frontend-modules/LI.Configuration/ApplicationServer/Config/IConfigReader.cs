using System.Collections.Generic;

namespace LI.Configuration.ApplicationServer.Config
{
    /// <summary>
    /// Interface for the configuration reader.
    /// </summary>
    public interface IConfigReader
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the config structure.
        /// </summary>
        /// <value>
        /// The config structure.
        /// </value>
        IConfigurationStructure ConfigStructure { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Reads the specified configuration file.
        /// </summary>
        /// <param name="configurationFile">The configuration file.</param>
        /// <param name="configurations">The configurations.</param>
        /// <returns>Returns configurations</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        Dictionary<string, Dictionary<string, Dictionary<string, string>>> Read(string configurationFile, Dictionary<string, Dictionary<string, Dictionary<string, string>>> configurations);

        /// <summary>
        /// Parse the placeholder file.
        /// </summary>
        /// <param name="placeholderFile">The placeholder file.</param>
        /// <param name="placeholders">The placeholders.</param>
        /// <returns>Returns placeholders</returns>
        Dictionary<string, string> ParsePlaceholder(string placeholderFile, Dictionary<string, string> placeholders);

        #endregion
    }
}

