using LI.AlertsSender.Common;
using LI.AlertsSender.Log;
using LI.Core.Extensions;
using System;
using System.Collections.Generic;

namespace LI.AlertsSender
{
    /// <summary>
    /// Command line parser class
    /// </summary>
    public class CommandLineParser : ICommandLineParser
    {
        #region Contants

        /// <summary>
        /// The user identifier
        /// </summary>
        private const string UserId = "userid";

        /// <summary>
        /// The alert identifier
        /// </summary>
        private const string AlertId = "alertid";

        #endregion

        #region Member variables

        /// <summary>
        /// The _log manager
        /// </summary>
        private ILogger _logger;

        #endregion

        #region public properties

        /// <summary>
        /// Gets or sets the alert ids.
        /// </summary>
        /// <value>
        /// The alert ids.
        /// </value>
        public List<int> AlertIds { get; set; }

        /// <summary>
        /// Gets or sets the user ids.
        /// </summary>
        /// <value>
        /// The user ids.
        /// </value>
        public List<int> UserIds { get; set; }

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILogger Logger
        {
            get { return _logger ?? (_logger = new Logger()); }
            set { _logger = value; }
        }

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="CommandLineParser"/> class.
        /// </summary>
        public CommandLineParser()
        {
            AlertIds = new List<int>();
            UserIds = new List<int>();
        }

        #endregion

        #region Method

        /// <summary>
        /// Parses the command line arguments.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Console.WriteLine(System.String)")]
        public bool Parser(string[] args)
        {
            if (args != null)
            {
                foreach (var arg in args)
                {
                    string[] cmdPart;
                    if (arg.StartsWith(AlertId, StringComparison.OrdinalIgnoreCase))
                    {
                        cmdPart = arg.Split(":".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                        if (cmdPart.Length > 1)
                        {
                            AlertIds = cmdPart[1].ToUniqueList<int>(",") as List<int>;
                        }
                    }
                    else if (arg.StartsWith(UserId, StringComparison.OrdinalIgnoreCase))
                    {
                        cmdPart = arg.Split(":".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                        if (cmdPart.Length > 1)
                        {
                            UserIds = cmdPart[1].ToUniqueList<int>(",") as List<int>;
                        }
                    }
                    else
                    {
                        Console.WriteLine(MessageConstants.InvalidArgument);
                        Console.WriteLine(MessageConstants.ArgumentUsage);
                        Console.WriteLine(MessageConstants.ArgumentExample1);
                        Console.WriteLine(MessageConstants.ArgumentExample2);
                        Logger.Warning(new LogData { OtherDetails = @"Invalid command line argument." });
                        return false;
                    }
                }
            }
            return true;
        }

        #endregion
    }
}