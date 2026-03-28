namespace LI.LibraryCatalogImporter
{
    /// <summary>
    /// Library Catalog Import Processor Interface
    /// </summary>
    public interface ILibraryCatalogImportProcessor
    {
        /// <summary>
        /// Processes this instance.
        /// </summary>
        /// <param name="mode">The mode.</param>
        /// <param name="filePath">The file path.</param>
        /// <param name="imageLookupPath">The image lookup path.</param>
        /// <param name="importType">Type of the import.</param>
        /// <param name="pdfLookupPath">The PDF lookup path.</param>
        void Process(string mode, string filePath, string imageLookupPath, string importType, string pdfLookupPath);

    }
}