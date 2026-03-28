using System;
using AlertsPowerFilterAnalyzer.Log;

namespace AlertsPowerFilterAnalyzer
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
        /// Initializes a new instance of the CommandLineParser class.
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
        public bool Parse(string[] args)
        {
            if (args != null && args.Length==1)
            {
                var command = args[0].Split(":".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                if (command.Length == 2 && string.Equals(command[0], "mode", StringComparison.OrdinalIgnoreCase) && (string.Equals(command[1], "display", StringComparison.OrdinalIgnoreCase) || string.Equals(command[1], "migrate", StringComparison.OrdinalIgnoreCase)))
                {
                    if (string.Equals(command[1], "migrate", StringComparison.OrdinalIgnoreCase))
                    {
                        CommandLineData.IsMigrateAlert = true;
                    }
                    return true;
                }
            }
            ShowMessage();
            return false;
        }

        /// <summary>
        /// Shows the message.
        /// </summary>
        private void ShowMessage()
        {
            Console.WriteLine("Argument supplied by the user is invalid.");
            Console.WriteLine("Usage: AlertsPowerFilterAnalyzer mode:display|migrate");
            Console.WriteLine("Example: AlertsPowerFilterAnalyzer mode:display");
            Console.WriteLine("Example: AlertsPowerFilterAnalyzer mode:migrate");
            _logger.Warning(new LogData { OtherDetails = @"Invalid command line argument." });
        }

        #endregion
    }
}
