namespace LI.LibraryCatalogImporter
{
    /// <summary>
    /// Command Line Validator Interface.
    /// </summary>
    public interface ICommandLineValidator
    {

        #region Methods

        /// <summary>
        /// Validates all command line arguments.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="mode">The mode.</param>
        /// <param name="importFilePath">The file path.</param>
        /// <param name="imageLookupPath">The image lookup path.</param>
        /// <param name="importType">Type of the import.</param>
        /// <param name="pdfLookupPath">The PDF lookup path.</param>
        /// <returns>
        /// Returns true, if all command line arguments are valid, otherwise false.
        /// </returns>
        bool Validate(int companyId, string mode, string importFilePath, string imageLookupPath, string importType, string pdfLookupPath);

        #endregion
    }
}