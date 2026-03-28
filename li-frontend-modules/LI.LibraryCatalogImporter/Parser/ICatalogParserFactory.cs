namespace LI.LibraryCatalogImporter.Parser
{
    /// <summary>
    /// Catalog Parser Factory Interface
    /// </summary>
    public interface ICatalogParserFactory
    {
        /// <summary>
        /// Gets the catalog parser.
        /// </summary>
        /// <param name="importType">Type of the import.</param>
        /// <returns>
        /// Returns catalog parser instance.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICatalogParser GetCatalogParser(string importType);
    }
}