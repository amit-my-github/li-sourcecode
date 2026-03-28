using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace LI.Resources.Localization.Core
{
    /// <summary>
    /// ResX resource reader class
    /// </summary>
    /// <seealso cref="IResourceReader" />
    public class ResXResourceReader : IResourceReader
    {
        #region Methods

        /// <summary>
        /// Reads the specified file.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <returns>
        /// Returns key and value pair of resource
        /// </returns>
        [ExcludeFromCodeCoverage]
        public IDictionary<string, string> Read(string file)
        {
            var resources = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (File.Exists(file))
            {
                using (var reader = new System.Resources.ResXResourceReader(file))
                {
                    foreach (DictionaryEntry entry in reader)
                    {
                        if (resources.ContainsKey(entry.Key.ToString()))
                        {
                            resources[entry.Key.ToString()] = entry.Value.ToString();
                        }
                        else
                        {
                            resources.Add(entry.Key.ToString(), entry.Value.ToString());
                        }
                    }
                }
            }
            return resources;
        }

        #endregion
    }
}
