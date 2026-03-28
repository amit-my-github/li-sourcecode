using LI.Logging.Log4NetLogger;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Threading;

namespace LI.AlertsSelector.Log
{
    /// <summary>
    /// Logger class
    /// </summary>
    public class Logger : ILogger
    {
        #region Methods

        /// <summary>
        /// Initializes the logging.
        /// </summary>
        public void InitializeLogging()
        {
            log4net.GlobalContext.Properties["Application"] = "LI.AlertsSelector";
            ApplicationLogSettings.LoggerName = "AlertSelectorLogger";
            ApplicationLogSettings.ConfigurationFilePath = AppDomain.CurrentDomain.BaseDirectory + @"Config\AlertsSelectorLog4Net.config";
        }

        /// <summary>
        /// Errors the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Error(LogData logData)
        {
            WriteAlertsSelectorLog(LogType.Error, logData);
        }

        /// <summary>
        /// Information the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Info(LogData logData)
        {
            WriteAlertsSelectorLog(LogType.Info, logData);
        }

        /// <summary>
        /// Warnings the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Warning(LogData logData)
        {
            WriteAlertsSelectorLog(LogType.Warning, logData);
        }

        /// <summary>
        /// Debugs the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Debug(LogData logData)
        {
            WriteAlertsSelectorLog(LogType.Debug, logData);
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
            var messageText = "[Thread]=" + Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture) + " " + (logData.Message ?? string.Empty);
            if (logData.AlertId.HasValue)
            {
                messageText += @" [ALERT ID]=" + Convert.ToString(logData.AlertId.Value, CultureInfo.InvariantCulture);
            }
            if (!string.IsNullOrWhiteSpace(logData.AlertName))
            {
                messageText += @" [ALERT NAME]=" + logData.AlertName;
            }
            if (!string.IsNullOrWhiteSpace(logData.UserEmailAddress))
            {
                messageText += @" [OWNER EMAIL]=" + logData.UserEmailAddress;
            }
            if (!string.IsNullOrWhiteSpace(logData.SubSite))
            {
                messageText += @" [SUB SITE]=" + logData.SubSite;
            }
            if (!string.IsNullOrWhiteSpace(logData.Source))
            {
                messageText += @" [SOURCE]=" + logData.Source;
            }
            if (!string.IsNullOrWhiteSpace(logData.SearchType))
            {
                messageText += @" [SEARCH TYPE]=" + logData.SearchType;
            }
            if (!string.IsNullOrWhiteSpace(logData.TitleId))
            {
                messageText += @" [TITLE ID]=" + logData.TitleId;
            }
            if (!string.IsNullOrWhiteSpace(logData.ViewId))
            {
                messageText += @" [VIEW ID]=" + logData.ViewId;
            }
            messageText += logData.OtherDetails ?? string.Empty;
            return messageText;
        }
        
        /// <summary>
        /// Writes the log.
        /// </summary>
        /// <param name="logType">Type of the log.</param>
        /// <param name="logData">The log data.</param>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Console.WriteLine(System.String)")]
        [ExcludeFromCodeCoverage]
        private static void WriteAlertsSelectorLog(LogType logType, LogData logData)
        {
            var messageText = ConstructMessage(logData);

            if (ApplicationLogManager.Logger.IsDebugEnabled || logType == LogType.Error)
            {
                Console.WriteLine(logType + @": " + messageText);
            }
            ApplicationLogManager.WriteLog(logType, messageText);
        }

        #endregion
    }
}