using System.Collections.Generic;
using LI.LibraryCatalogImporter.Parser.Data;

namespace LI.LibraryCatalogImporter.Parser
{
    /// <summary>
    /// Catalog Parse Interface.
    /// </summary>
    public interface ICatalogParser
    {
        /// <summary>
        /// Parses the specified mode.
        /// </summary>
        /// <param name="importFilePath">The import file path.</param>
        /// <returns>
        /// Returns LibraryCatalog objects list based of excel.
        /// </returns>
        ICollection<LibraryCatalog> Parse(string importFilePath);
    }
}