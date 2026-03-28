using System.Collections.Generic;

namespace LI.Resources.Localization.Core
{
    /// <summary>
    /// Interface for the resource reader.
    /// </summary>
    public interface IResourceReader
    {
        #region Methods

        /// <summary>
        /// Reads the specified file.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <returns>Returns key and value pair of resource</returns>
        IDictionary<string, string> Read(string file);

        #endregion
    }
}
