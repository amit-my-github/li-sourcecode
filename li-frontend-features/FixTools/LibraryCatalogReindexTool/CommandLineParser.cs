using LibraryCatalogReindexTool.Common;
using LibraryCatalogReindexTool.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LibraryCatalogReindexTool
{
    /// <summary>
    /// Command line parser class
    /// </summary>
    /// <seealso cref="ICommandLineParser" />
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

        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified arguments.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <returns>
        /// Returns true, if success; Otherwise, false.
        /// </returns>
        public bool Parse(IEnumerable<string> args)
        {
            if (args != null)
            {
                foreach (var arg in args)
                {
                    if (arg.StartsWith(CommandLineArgument.CompanyId, StringComparison.OrdinalIgnoreCase))
                    {
                        CompanyId = GetCompanyId(arg);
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
        /// Gets the company identifier.
        /// </summary>
        /// <param name="arg">The argument.</param>
        /// <returns>
        /// Returns company identifier
        /// </returns>
        private static int GetCompanyId(string arg)
        {
            var cmdPart = arg.Split("=".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            return cmdPart.Length > 1 ? Convert.ToInt32(cmdPart[1], CultureInfo.InvariantCulture) : 0;
        }

        /// <summary>
        /// Shows the message.
        /// </summary>
        private void ShowMessage()
        {
            Console.WriteLine(MessageConstants.InvalidArgument);
            Console.WriteLine(MessageConstants.Usage);
            Console.WriteLine(MessageConstants.Example1);
            Console.WriteLine(MessageConstants.Example2);
            _logger.Warning(new LogData { OtherDetails = @"Invalid command line argument." });
        }

        #endregion
    }
}
