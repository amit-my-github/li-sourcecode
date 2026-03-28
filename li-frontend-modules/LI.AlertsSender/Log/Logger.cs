using LI.Logging.Log4NetLogger;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Threading;

namespace LI.AlertsSender.Log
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
            log4net.GlobalContext.Properties["Application"] = "LI.AlertsSender";
            ApplicationLogSettings.LoggerName = "AlertsSenderLogger";
            ApplicationLogSettings.ConfigurationFilePath = AppDomain.CurrentDomain.BaseDirectory + @"Config\AlertsSenderLog4Net.config";
        }

        /// <summary>
        /// Errors the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Error(LogData logData)
        {
            WriteLog(LogType.Error, logData);
        }

        /// <summary>
        /// Information the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Info(LogData logData)
        {
            WriteLog(LogType.Info, logData);
        }

        /// <summary>
        /// Warnings the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Warning(LogData logData)
        {
            WriteLog(LogType.Warning, logData);
        }

        /// <summary>
        /// Debugs the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Debug(LogData logData)
        {
            WriteLog(LogType.Debug, logData);
        }

        /// <summary>
        /// Writes the log.
        /// </summary>
        /// <param name="logType">Type of the log.</param>
        /// <param name="logData">The log data.</param>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Console.WriteLine(System.String)")]
        [ExcludeFromCodeCoverage]
        private static void WriteLog(LogType logType, LogData logData)
        {
            var messageText = ConstructMessage(logData);
            if (ApplicationLogManager.Logger.IsDebugEnabled || logType == LogType.Error)
            {
                Console.WriteLine(logType + @": " + messageText);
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
            var messageText = new StringBuilder("[Thread]=" + Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture) + " " + (logData.Message ?? string.Empty));
            if (logData.AlertId > 0)
            {
                messageText.Append(@" [ALERT ID]=" + Convert.ToString(logData.AlertId, CultureInfo.InvariantCulture));
            }
            if (!string.IsNullOrWhiteSpace(logData.AlertName))
            {
                messageText.Append(@" [ALERT NAME]=" + logData.AlertName);
            }
            if (!string.IsNullOrWhiteSpace(logData.UserEmailAddress))
            {
                messageText.Append(@" [EMAIL]=" + logData.UserEmailAddress);
            }
            if (!string.IsNullOrWhiteSpace(logData.SubSite))
            {
                messageText.Append(@" [SUB SITE]=" + logData.SubSite);
            }
            if (!string.IsNullOrWhiteSpace(logData.Source))
            {
                messageText.Append(@" [SOURCE]=" + logData.Source);
            }
            if (!string.IsNullOrWhiteSpace(logData.SearchType))
            {
                messageText.Append(@" [SEARCH TYPE]=" + logData.SearchType);
            }
            if (!string.IsNullOrWhiteSpace(logData.TitleId))
            {
                messageText.Append(@" [TITLE ID]=" + logData.TitleId);
            }
            if (logData.UserId.HasValue)
            {
                messageText.Append(@" [USER ID]=" + logData.UserId.Value.ToString(CultureInfo.InvariantCulture) + " ");
            }
            messageText.Append(logData.OtherDetails ?? string.Empty);
            return messageText.ToString();
        }

        #endregion
    }
}
