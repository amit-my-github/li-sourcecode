using LI.Logging.Log4NetLogger;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace LI.PerformanceMetricDataCollector.Log
{
    /// <summary>
    /// Logger class
    /// </summary>
    /// <seealso cref="ILogger" />
    public class Logger : ILogger
    {
        #region Methods

        /// <summary>
        /// Initializes the logging.
        /// </summary>
        public void InitializeLogging()
        {
            log4net.GlobalContext.Properties["Application"] = "LI.PerformanceMetricDataCollector";
            ApplicationLogSettings.LoggerName = "PerformanceMetricDataCollectorLogger";
            ApplicationLogSettings.ConfigurationFilePath = AppDomain.CurrentDomain.BaseDirectory + @"Config\PerformanceMetricDataCollectorLog4Net.config";
        }

        /// <summary>
        /// Errors the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Error(LogData logData)
        {
            Write(LogType.Error, logData);
        }

        /// <summary>
        /// Information the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Info(LogData logData)
        {
            Write(LogType.Info, logData);
        }

        /// <summary>
        /// Warnings the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Warning(LogData logData)
        {
            Write(LogType.Warning, logData);
        }

        /// <summary>
        /// Debugs the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Debug(LogData logData)
        {
            Write(LogType.Debug, logData);
        }

        /// <summary>
        /// Writes the log.
        /// </summary>
        /// <param name="logType">Type of the log.</param>
        /// <param name="logData">The log data.</param>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Console.WriteLine(System.String)")]
        [ExcludeFromCodeCoverage]
        private static void Write(LogType logType, LogData logData)
        {
            var messageText = ConstructMessage(logData);

            if (ApplicationLogManager.Logger.IsDebugEnabled || logType == LogType.Error)
            {
                Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", logType, messageText));
            }
            ApplicationLogManager.WriteLog(logType, messageText);
        }

        /// <summary>
        /// Constructs the message.
        /// </summary>
        /// <param name="logData">The log data.</param>
        /// <returns>
        /// Returns constructed message
        /// </returns>
        private static string ConstructMessage(LogData logData)
        {
            StringBuilder messageText = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(logData.Message))
            {
                messageText.Append(logData.Message);
            }
            foreach (var prop in logData.GetType().GetProperties())
            {
                var objectValue = prop.GetValue(logData, null)?.ToString();
                if (!string.IsNullOrWhiteSpace(objectValue) && !string.Equals(prop.Name, "Message", StringComparison.OrdinalIgnoreCase))
                {
                    messageText.Append($" [{prop.Name}] = {objectValue}");
                }
            }
            return messageText.Length > 0 ? messageText.ToString() : string.Empty;
        }

        #endregion
    }
}
