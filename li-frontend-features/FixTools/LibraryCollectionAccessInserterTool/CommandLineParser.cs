using LibraryCollectionAccessInserterTool.Logging;
using System;

namespace LibraryCollectionAccessInserterTool
{
    /// <summary>
    /// Command Line Parser Class.
    /// </summary>
    public class CommandLineParser : ICommandLineParser
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The file path
        /// </summary>
        public const string FilePath = "filePath";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CommandLineParser" /> class.
        /// <param name="logger">The logger.</param>
        /// </summary>
        public CommandLineParser(ILogger logger)
        {
            _logger = logger;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the file path.
        /// </summary>
        /// <value>
        /// The file path.
        /// </value>
        public string ExcelFilePath { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified arguments.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <returns>
        /// Returns true if all mandatory command line parameters are valid, otherwise false.
        /// </returns>
        public bool Parse(string[] args)
        {
            if (args != null)
            {
                foreach (var arg in args)
                {
                    if (arg.StartsWith(FilePath, StringComparison.OrdinalIgnoreCase))
                    {
                        ExcelFilePath = GetFilePath(arg);
                    }
                    else
                    {
                        ShowMessage();
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Gets the file path.
        /// </summary>
        /// <param name="arg">The argument.</param>
        /// <returns>
        /// Returns catalog importer file path.
        /// </returns>
        private static string GetFilePath(string arg)
        {
            var cmdPart = arg.Split("=".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            return cmdPart.Length > 0 ? cmdPart[1] : string.Empty;
        }

        /// <summary>
        /// Shows the message.
        /// </summary>
        private void ShowMessage()
        {
            Console.WriteLine(Common.MessageConstants.InvalidArgument);
            Console.WriteLine(Common.MessageConstants.GeneralMessage);
            Console.WriteLine(Common.MessageConstants.MandatoryArgument);
            Console.WriteLine(Common.MessageConstants.SupportedFile);
            Console.WriteLine(Common.MessageConstants.ArgumentUsage);
            _logger.Warning(new LogData { OtherDetails = @"Invalid command line argument." });
        }

        #endregion
    }
}