using LI.AlertsSelector.Log;
using LI.Core.Extensions;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
namespace LI.AlertsSelector
{
    /// <summary>
    /// Command line parser class
    /// </summary>
    public class CommandLineManager : ICommandLineManager
    {
        #region Member variables

        /// <summary>
        /// The read only log manager
        /// </summary>
        private ILogger _logger;

        #endregion

        #region Properties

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
        /// Gets or sets the command line last check date.
        /// </summary>
        /// <value>
        /// The command line last check date.
        /// </value>
        public DateTime? LastCheckDate { get; set; }

        /// <summary>
        /// Gets or sets the logger.
        /// </summary>
        /// <value>
        /// The logger.
        /// </value>
        public ILogger Logger
        {
            get { return _logger ?? (_logger = ObjectFactory.GetInstance<ILogger>()); }
            set { _logger = value; }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is intraday.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is intraday; otherwise, <c>false</c>.
        /// </value>
        public bool Intraday { get; set; }

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="CommandLineManager"/> class.
        /// </summary>
        public CommandLineManager()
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
        /// Return boolean flag value, indicate that whether user supply arguments are valid or not
        /// </returns>
        public bool Parser(string[] args)
        {
            if (args != null)
            {
                foreach (var arg in args)
                {
                    if (arg.StartsWith("alertId", StringComparison.OrdinalIgnoreCase))
                    {
                        GetAlertIds(arg);
                    }
                    else if (arg.StartsWith("userId", StringComparison.OrdinalIgnoreCase))
                    {
                        GetUserIds(arg);
                    }
                    else if (arg.StartsWith("lastCheckDate", StringComparison.OrdinalIgnoreCase))
                    {
                        GetLastAlertCheckDate(arg);
                    }
                    else if (arg.StartsWith("intraday", StringComparison.OrdinalIgnoreCase))
                    {
                        IsIntradayAlerts(arg);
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
        /// Gets the user ids.
        /// </summary>
        /// <param name="arg">The argument.</param>
        private void GetAlertIds(string arg)
        {
            var cmdPart = arg.Split(":".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            if (cmdPart.Length > 1)
            {
                AlertIds = cmdPart[1].ToUniqueList<int>(",") as List<int>;
            }
        }

        /// <summary>
        /// Gets the user ids.
        /// </summary>
        /// <param name="arg">The argument.</param>
        private void GetUserIds(string arg)
        {
            var cmdPart = arg.Split(":".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            if (cmdPart.Length > 1)
            {
                UserIds = cmdPart[1].ToUniqueList<int>(",") as List<int>;
            }
        }

        /// <summary>
        /// Gets the last alert check date.
        /// </summary>
        /// <param name="arg">The argument.</param>
        private void GetLastAlertCheckDate(string arg)
        {
            var cmdPart = arg.Split(":".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            if (cmdPart.Length > 1 && DateTime.TryParseExact(cmdPart[1], "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parseDate))
            {
                LastCheckDate = parseDate;
            }
        }

        /// <summary>
        /// Shows the message.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Console.WriteLine(System.String)")]
        private void ShowMessage()
        {
            Console.WriteLine(Common.MessageConstants.InvalidArgument);
            Console.WriteLine(Common.MessageConstants.ArgumentUsage);
            Console.WriteLine(Common.MessageConstants.ArgumentExample1);
            Console.WriteLine(Common.MessageConstants.ArgumentExample2);
            Console.WriteLine(Common.MessageConstants.ArgumentExample3);
            Console.WriteLine(Common.MessageConstants.ArgumentExample4);
            Logger.Warning(new LogData { OtherDetails = @"Invalid command line argument." });
        }

        /// <summary>
        /// Determines whether the specified argument is intraday alerts.
        /// </summary>
        /// <param name="arg">The argument.</param>
        private void IsIntradayAlerts(string arg)
        {
            var cmdPart = arg.Split(":".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            if (cmdPart.Length > 1)
            {
                Intraday = cmdPart[1].ToBoolean();
            }
        }

        #endregion

    }
}