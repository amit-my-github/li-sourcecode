using LI.Core.IO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Search.Configuration
{
    /// <summary>
    /// Placeholder provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IPlaceholderProvider" />
    public class PlaceholderProvider : BusinessBase, IPlaceholderProvider
    {
        #region Member variables

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        /// <summary>
        /// The name attribute
        /// </summary>
        private const string NameAttribute = "name";

        /// <summary>
        /// The value attribute
        /// </summary>
        private const string ValueAttribute = "value";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PlaceholderProvider"/> class.
        /// </summary>
        /// <param name="fileWrapper">The file wrapper.</param>
        public PlaceholderProvider(IFileWrapper fileWrapper)
        {
            _fileWrapper = fileWrapper;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the placeholder.
        /// </summary>
        /// <param name="files">The files.</param>
        /// <returns>
        /// Returns placeholders
        /// </returns>
        public IDictionary<string, string> GetPlaceholder(ICollection<string> files)
        {
            var placehoders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (files != null && files.Count > 0)
            {
                foreach (var file in files)
                {
                    var xmlDocument = _fileWrapper.ReadXml(file);
                    if (xmlDocument == null) continue;
                    var tags = xmlDocument.Descendants("placeholder").Where(p => p.HasAttributes).Select(p =>
                    {
                        var nameAttribute = p.Attribute(NameAttribute);
                        var valueAttribute = p.Attribute(ValueAttribute);
                        return nameAttribute != null ? new {Key = nameAttribute.Value.Trim(), Value = valueAttribute?.Value ?? p.Value} : null;
                    }).ToList();
                    if (tags.Count <= 0) continue;
                    foreach (var tag in tags.Where(tag => tag != null))
                    {
                        if (placehoders.ContainsKey(tag.Key))
                        {
                            placehoders[tag.Key] = tag.Value;
                        }
                        else
                        {
                            placehoders.Add(tag.Key, tag.Value);
                        }
                    }
                }
            }
            return placehoders;
        }

        #endregion
    }
}
