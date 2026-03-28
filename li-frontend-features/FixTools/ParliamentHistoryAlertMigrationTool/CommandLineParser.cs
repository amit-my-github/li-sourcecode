using LI.Core.Extensions;
using ParliamentHistoryAlertMigrationTool.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ParliamentHistoryAlertMigrationTool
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
                    if (arg.StartsWith("-process", StringComparison.OrdinalIgnoreCase))
                    {
                        var cmdPart = arg.Split(":".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                        if (cmdPart.Length > 1 && string.Equals(cmdPart[1], "true", StringComparison.OrdinalIgnoreCase))
                        {
                            CommandLineArgument.IsProcessMode = true;
                        }
                    }
                    else if (arg.StartsWith("-companyId", StringComparison.OrdinalIgnoreCase))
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
                    else if (arg.StartsWith("-userId", StringComparison.OrdinalIgnoreCase))
                    {
                        var cmdPart = arg.Split(":".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                        if (cmdPart.Length > 1 && !string.IsNullOrWhiteSpace(cmdPart[1]))
                        {
                            var users = cmdPart[1].Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).Where(x => !string.IsNullOrWhiteSpace(x) && x.IsNumeric()).Select(x => Convert.ToInt32(x)).ToList();
                            if (users.Count > 0)
                            {
                                CommandLineArgument.UserIds.AddRange(users);
                            }
                        }
                    }
                    else if (arg.StartsWith("-alertId", StringComparison.OrdinalIgnoreCase))
                    {
                        var cmdPart = arg.Split(":".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                        if (cmdPart.Length > 1 && !string.IsNullOrWhiteSpace(cmdPart[1]))
                        {
                            var alerts = cmdPart[1].Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).Where(x => !string.IsNullOrWhiteSpace(x) && x.IsNumeric()).Select(x => Convert.ToInt32(x)).ToList();
                            if (alerts.Count > 0)
                            {
                                CommandLineArgument.AlertIds.AddRange(alerts);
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
            Console.WriteLine("Usage: ParliamentHistoryAlertMigrationTool [-process] [-companyId] [-userId] [-alertId]");
            Console.WriteLine("Example: ParliamentHistoryAlertMigrationTool");
            Console.WriteLine("Example: ParliamentHistoryAlertMigrationTool -process:true");
            Console.WriteLine("Example: ParliamentHistoryAlertMigrationTool -process:true -companyId:1,2");
            Console.WriteLine("Example: ParliamentHistoryAlertMigrationTool -process:true -userId:1 -alertId:1,2,3");
            _logger.Warning(new LogData { OtherDetails = @"Invalid command line argument." });
        }

        #endregion
    }
}
