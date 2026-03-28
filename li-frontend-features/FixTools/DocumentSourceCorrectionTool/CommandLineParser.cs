using DocumentSourceCorrectionTool.Logging;
using System;
using System.Collections.Generic;

namespace DocumentSourceCorrectionTool
{
    /// <summary>
    /// Command line parser class
    /// </summary>
    public class CommandLineParser : ICommandLineParser
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CommandLineParser"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        public CommandLineParser(ILogger logger)
        {
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified arguments.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <returns>
        /// Returns true if success; otherwise false
        /// </returns>
        public bool Parse(IEnumerable<string> args)
        {
            if (args != null)
            {
                foreach (var arg in args)
                {
                    if (arg.StartsWith("mode", StringComparison.OrdinalIgnoreCase))
                    {
                        var cmdPart = arg.Split(":".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                        if (cmdPart.Length > 1 && string.Equals(cmdPart[1], "process", StringComparison.OrdinalIgnoreCase))
                        {
                            CommandLineData.ProcessData = true;
                        }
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
        /// Shows the message.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "DocumentSourceCorrectionTool")]
        private void ShowMessage()
        {
            Console.WriteLine("Argument supplied by the user is invalid.");
            Console.WriteLine("Usage: DocumentSourceCorrectionTool mode:display|process");
            Console.WriteLine("Example: DocumentSourceCorrectionTool mode:display");
            Console.WriteLine("Example: DocumentSourceCorrectionTool mode:process");
            _logger.Warning(new LogData { OtherDetails = @"Invalid command line argument." });
        }

        #endregion
    }
}
