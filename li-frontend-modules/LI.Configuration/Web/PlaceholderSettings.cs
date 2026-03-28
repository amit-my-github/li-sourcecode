using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;

namespace LI.Configuration.Web
{
    /// <summary>
    /// Placeholder settings class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class PlaceholderSettings : IPlaceholderSettings
    {
        #region Properties

        /// <summary>
        /// Gets or sets the files.
        /// </summary>
        /// <value>
        /// The files.
        /// </value>
        [SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public Dictionary<int, string> Files { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Reads the placeholder settings.
        /// </summary>
        public void ReadPlaceholderSettings()
        {
            var settings = new PlaceholderSettings();
            if (ConfigurationManager.GetSection(Constants.XmlTags.Placeholders) != null)
            {
                settings = (PlaceholderSettings) ConfigurationManager.GetSection(Constants.XmlTags.Placeholders);
            }
            Files = settings.Files;
        }

        #endregion
    }
}
