using LI.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using WoltersKluwerAccessRightValidator.Logging;

namespace WoltersKluwerAccessRightValidator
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

        #region Methods

        /// <summary>
        /// Parses the specified arguments.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <returns>Returns true if success; otherwise false</returns>
        public bool Parse(IEnumerable<string> args)
        {
            if (args != null)
            {
                foreach (var arg in args)
                {
                    if (arg.StartsWith("companyIds", StringComparison.OrdinalIgnoreCase))
                    {
                        var cmdPart = arg.Split(":".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                        if (cmdPart.Length > 1 && !string.IsNullOrWhiteSpace(cmdPart[1]))
                        {
                            var companies = cmdPart[1].Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).Where(x => !string.IsNullOrWhiteSpace(x) && x.IsNumeric()).Select(x => Convert.ToInt32(x)).ToList();
                            if (companies.Count > 0)
                            {
                                CommandLineArgument.CompanyIds.AddRange(companies);
                            }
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
        private void ShowMessage()
        {
            Console.WriteLine("Argument supplied by the user is invalid.");
            Console.WriteLine("Usage: WoltersKluwerAccessRightValidator [companyIds]");
            Console.WriteLine("Example: WoltersKluwerAccessRightValidator");
            Console.WriteLine("Example: WoltersKluwerAccessRightValidator companyIds:1,2");
            _logger.Warning(new LogData { OtherDetails = @"Invalid command line argument." });
        }

        #endregion
    }
}
