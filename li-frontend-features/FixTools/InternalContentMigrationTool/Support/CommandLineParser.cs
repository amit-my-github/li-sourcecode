using InternalContentMigrationTool.Logging;
using LI.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InternalContentMigrationTool.Support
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
                    else if (arg.StartsWith("-ic", StringComparison.OrdinalIgnoreCase))
                    {
                        var cmdPart = arg.Split(":".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                        if (cmdPart.Length > 1 && !string.IsNullOrWhiteSpace(cmdPart[1]))
                        {
                            var companies = cmdPart[1].Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).Where(x => !string.IsNullOrWhiteSpace(x) && x.IsNumeric()).Select(x => Convert.ToInt32(x)).ToList();
                            if (companies.Count > 0)
                            {
                                CommandLineArgument.IgnoreCompanyIds.AddRange(companies);
                            }
                        }
                    }
                    else if (arg.StartsWith("-au", StringComparison.OrdinalIgnoreCase))
                    {
                        CommandLineArgument.AllowUpdate = true;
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
            Console.WriteLine("Usage: InternalContentMigrationTool [companyIds] [-i:ignore company identifiers]");
            Console.WriteLine("Example to migrate old internal contents: InternalContentMigrationTool");
            Console.WriteLine("Example to ignore company ids 1 and 2: InternalContentMigrationTool -i:1,2");
            Console.WriteLine("Example: InternalContentMigrationTool companyIds:1,2");
            Console.WriteLine("Example to process and ignore: InternalContentMigrationTool companyIds:1,2 -i:3");
            Console.WriteLine("Example to migrate old internal contents and update existing internal content records: InternalContentMigrationTool -au");
            _logger.Warning(new LogData { OtherDetails = @"Invalid command line argument." });
        }

        #endregion
    }
}
