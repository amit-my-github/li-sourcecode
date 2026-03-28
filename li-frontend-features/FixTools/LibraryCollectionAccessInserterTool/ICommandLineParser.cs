namespace LibraryCollectionAccessInserterTool
{
    /// <summary>
    /// Command Line Parser Interface.
    /// </summary>
    public interface ICommandLineParser
    {
        #region Properties

        /// <summary>
        /// Gets or sets the file path.
        /// </summary>
        /// <value>
        /// The file path.
        /// </value>
        string ExcelFilePath { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified arguments.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <returns>
        /// Returns true when all arguments are valid
        /// </returns>
        bool Parse(string[] args);

        #endregion
    }
}