using LI.StatisticsAggregator.Log;
using StructureMap;
using System;
using System.Globalization;

namespace LI.StatisticsAggregator
{
    /// <summary>
    /// Command line manager class.
    /// </summary>
    public class CommandLineArgument : ICommandLineArgument
    {

        #region Member variables

        /// <summary>
        /// The read only log manager.
        /// </summary>
        private ILogger _logger;

        #endregion

        #region Property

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
        /// Gets or sets the logger.
        /// </summary>
        /// <value>
        /// The logger.
        /// </value>

        public static ProcessModeType ProcessMode { get; set; } = ProcessModeType.Report;

        #endregion

        #region Method

        /// <summary>
        /// Parses the command line arguments.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Console.WriteLine(System.String)")]
        public bool Parser(string[] args)
        {
            try
            {
                if (args?.Length > 2)
                {
                    PrintUsage();
                    return false;
                }
                if (args != null)
                {
                    for (int i = 0; i < args.Length - 1; i++)
                    {
                        if (args[i].Trim().ToLower(CultureInfo.CurrentCulture) == "-mode" || args[i].Trim().ToLower(CultureInfo.CurrentCulture) == "mode")
                        {
                            i++;
                            if (string.Equals(args[i].Trim().ToLower(CultureInfo.CurrentCulture), ProcessModeType.Report.ToString(), StringComparison.OrdinalIgnoreCase))
                            {
                                ProcessMode = ProcessModeType.Report;
                            }
                            else if (string.Equals(args[i].Trim().ToLower(CultureInfo.CurrentCulture), ProcessModeType.Process.ToString(), StringComparison.OrdinalIgnoreCase))
                            {
                                ProcessMode = ProcessModeType.Process;
                            }
                            else
                            {
                                PrintUsage();
                                return false;
                            }

                        }
                    }
                }
                else
                {
                    PrintUsage();
                    return false;

                }
                return true;
            }
            catch (Exception ex)
            {
                Logger.Error(new LogData { Message = ex.ToString() });
                return false;
            }

        }

        /// <summary>
        /// Gets or sets the logger.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "StatisticsAggregator")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "LI.StatisticsAggregator")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Console.WriteLine(System.String)")]
        public void PrintUsage()
        {
            Console.WriteLine(@"Invalid Command Line Argument ");
            Console.WriteLine(@"Usage: LI.StatisticsAggregator -mode <Report | Process>");
            Console.WriteLine(@"Example1: LI.StatisticsAggregator –mode Report");
            Console.WriteLine(@"Example2: LI.StatisticsAggregator –mode Process");
            Logger.Warning(new LogData { OtherDetails = @"Invalid command line argument." });
        }

        #endregion
    }
}

