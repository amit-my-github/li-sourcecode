using LI.Core.Common.Constants;
using LI.PerformanceMetricDataCollector.Data;
using LI.PerformanceMetricDataCollector.Log;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.PerformanceMetricDataCollector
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
        /// <returns>
        /// Returns true if success; otherwise false
        /// </returns>
        public bool Parse(IEnumerable<string> args)
        {
            if (args != null)
            {
                foreach (var arg in args)
                {
                    if (arg.StartsWith("-metricDates", StringComparison.OrdinalIgnoreCase))
                    {
                        var cmdPart = arg.Split(":".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                        if (cmdPart.Length > 1)
                        {
                            var transactionDates = cmdPart[1].Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                            if (transactionDates.Length > 0)
                            {
                                CommandLineData.TransactionDates = new List<DateTime>();
                                foreach (var transactionDate in transactionDates)
                                {
                                    if (DateTime.TryParseExact(transactionDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime output) && output != DateTime.MinValue && output < DateTime.Today)
                                    {
                                        CommandLineData.TransactionDates.Add(output.Date);
                                    }
                                }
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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "metricDates")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "PerformanceMetricDataCollector")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Console.WriteLine(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.PerformanceMetricDataCollector.Log.LogData.set_Message(System.String)")]
        private void ShowMessage()
        {
            Console.WriteLine("Argument supplied is invalid.");
            Console.WriteLine("Help! How to use this tool?");
            Console.WriteLine("1.To get performance metric of yesterday: LI.PerformanceMetricDataCollector");
            Console.WriteLine("2.To get performance metric of specific dates: LI.PerformanceMetricDataCollector -metricDates:30-12-2021,31-12-2021");
            Console.WriteLine("Note: Date must of past and don't add space after ',' when supplied multiple dates.");
            _logger.Warning(new LogData { Message = @"Invalid command line argument." });
        }

        #endregion
    }
}
