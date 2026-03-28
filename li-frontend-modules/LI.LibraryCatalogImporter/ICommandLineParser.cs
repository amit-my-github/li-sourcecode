namespace LI.LibraryCatalogImporter
{
    /// <summary>
    /// Command Line Parser Interface.
    /// </summary>
    public interface ICommandLineParser
    {

        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the file path.
        /// </summary>
        /// <value>
        /// The file path.
        /// </value>
        string ImportFilePath { get; set; }

        /// <summary>
        /// Gets or sets the type of the import.
        /// </summary>
        /// <value>
        /// The type of the import.
        /// </value>
        string ImportType { get; set; }

        /// <summary>
        /// Gets or sets the mode.
        /// </summary>
        /// <value>
        /// The mode.
        /// </value>
        string Mode { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the image lookup path.
        /// </summary>
        /// <value>
        /// The image lookup path.
        /// </value>
        string ImageLookupPath { get; set; }

        /// <summary>
        /// Gets or sets the PDF lookup path.
        /// </summary>
        /// <value>
        /// The PDF lookup path.
        /// </value>
        string PdfLookupPath { get; set; }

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