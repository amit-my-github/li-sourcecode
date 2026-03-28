using LibraryCollectionAccessInserterTool.Logging;
using System;
using System.IO;

namespace LibraryCollectionAccessInserterTool
{
    /// <summary>
    /// Command Line Validator Class.
    /// </summary>
    public class CommandLineValidator : ICommandLineValidator
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The excel
        /// </summary>
        private const string Excel = ".xlsx";

        #endregion

        #region Constructor and finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="CommandLineValidator"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        public CommandLineValidator(ILogger logger)
        {
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Validates all command line arguments.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <returns>
        /// Returns true, if all command line arguments are valid, otherwise false.
        /// </returns>
        public bool Validate(string filePath)
        {
            var fileExtensions = Path.GetExtension(filePath);
            if (!File.Exists(filePath))
            {
                _logger.Error(new LogData { Message = $"{filePath} file does not exist!." });
                return false;
            }
            if (fileExtensions != null && !string.Equals(fileExtensions, Excel, StringComparison.OrdinalIgnoreCase))
            {
                _logger.Error(new LogData { Message = $"{fileExtensions } file extension does not supported!." });
                return false;
            }
            return true;
        }

        #endregion
    }
}