namespace LibraryCollectionAccessInserterTool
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
        /// <param name="filePath">The file path.</param>
        /// <returns>
        /// Returns true, if all command line arguments are valid, otherwise false.
        /// </returns>
        bool Validate(string filePath);

        #endregion
    }
}