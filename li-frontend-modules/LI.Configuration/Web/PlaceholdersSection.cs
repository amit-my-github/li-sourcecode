using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.Xml;

namespace LI.Configuration.Web
{
    /// <summary>
    /// Placeholders section class
    /// </summary>
    /// <seealso cref="IConfigurationSectionHandler" />
    [ExcludeFromCodeCoverage]
    public class PlaceholdersSection : IConfigurationSectionHandler
    {
        #region Methods

        /// <summary>
        /// Creates a configuration section handler.
        /// </summary>
        /// <param name="parent">Parent object.</param>
        /// <param name="configContext">Configuration context object.</param>
        /// <param name="section">Section XML node.</param><returns>
        /// The created section handler object.
        /// </returns>
        public object Create(object parent, object configContext, XmlNode section)
        {
            return GetPlaceholderSettings(section);
        }

        /// <summary>
        /// Gets the placeholder settings.
        /// </summary>
        /// <param name="settings">The settings.</param><returns>
        /// Returns Placeholder settings
        /// </returns>
        private static PlaceholderSettings GetPlaceholderSettings(XmlNode settings)
        {
            var result = new PlaceholderSettings();
            var files = new Dictionary<int, string>();
            if (settings!=null && settings.ChildNodes.Count > 0)
            {
                foreach (XmlNode node in settings.ChildNodes)
                {
                    if (string.Equals(node.Name, Constants.XmlTags.File, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(node.InnerText))
                    {
                        files.Add(files.Count + 1, node.InnerText.Trim());
                    }
                }
            }
            result.Files = files;
            return result;
        }

        #endregion
    }
}
