using LI.LibraryCatalogImporter.Parser.Data;
using System.Collections.Generic;

namespace LI.LibraryCatalogImporter
{
    /// <summary>
    /// Catalog Importer Interface
    /// </summary>
    public interface ICatalogImporter
    {
        /// <summary>
        /// Imports the specified library catalogs.
        /// </summary>
        /// <param name="libraryCatalogs">The library catalogs.</param>
        /// <param name="imageLookupPath">The image lookup path.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="pdfLookupPath">The PDF lookup path.</param>
        /// <param name="importType">Type of the import.</param>
        /// <returns>
        /// Push catalog information to database and solr one by one.
        /// </returns>
        void Import(ICollection<LibraryCatalog> libraryCatalogs, string imageLookupPath, string fileName, string pdfLookupPath, string importType);
    }
}