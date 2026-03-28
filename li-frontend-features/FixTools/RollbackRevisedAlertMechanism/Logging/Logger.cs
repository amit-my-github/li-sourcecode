using LI.Logging.Log4NetLogger;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Threading;

namespace RollbackRevisedAlertMechanism.Logging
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
            ApplicationLogSettings.LoggerName = "DefaultLogger";
            ApplicationLogSettings.ConfigurationFilePath = AppDomain.CurrentDomain.BaseDirectory + @"Log4Net.config";
        }

        /// <summary>
        /// Errors the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        public void Error(LogData logData)
        {
            WriteLog(LogType.Error, logData);
        }

        /// <summary>
        /// Information the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        public void Info(LogData logData)
        {
            WriteLog(LogType.Info, logData);
        }

        /// <summary>
        /// Warnings the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        public void Warning(LogData logData)
        {
            WriteLog(LogType.Warning, logData);
        }

        /// <summary>
        /// Debugs the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        public void Debug(LogData logData)
        {
            WriteLog(LogType.Debug, logData);
        }

        /// <summary>
        /// Writes the log.
        /// </summary>
        /// <param name="logType">Type of the log.</param>
        /// <param name="logData">The log data.</param>
        private static void WriteLog(LogType logType, LogData logData)
        {
            var messageText = ConstructMessage(logData);
            if (ApplicationLogManager.Logger.IsDebugEnabled || logType == LogType.Error)
            {
                Console.WriteLine(logType + @": " + messageText);
            }
            WriteLog(logType, messageText);
        }

        /// <summary>
        /// Writes the log.
        /// </summary>
        /// <param name="logType">Type of the log.</param>
        /// <param name="messageText">The message text.</param>
        [ExcludeFromCodeCoverage]
        private static void WriteLog(LogType logType, string messageText)
        {
            switch (logType)
            {
                case LogType.Info:
                    ApplicationLogManager.Logger.Info(messageText);
                    break;
                case LogType.Warning:
                    ApplicationLogManager.Logger.Warn(messageText);
                    break;
                case LogType.Error:
                    ApplicationLogManager.Logger.Error(messageText);
                    break;
                case LogType.Debug:
                    ApplicationLogManager.Logger.Debug(messageText);
                    break;
            }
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
            var messageText = new StringBuilder("[Thread]=" + Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture));
            if (!string.IsNullOrWhiteSpace(logData.ViewId))
            {
                messageText.Append(@" [VIEW ID]=" + logData.ViewId);
            }
            if (logData.AlertId > 0)
            {
                messageText.Append(@" [ALERT ID]=" + Convert.ToString(logData.AlertId, CultureInfo.InvariantCulture));
            }
            if (logData.UserId > 0)
            {
                messageText.Append(@" [USER ID]=" + logData.UserId.ToString(CultureInfo.InvariantCulture));
            }
            if (!string.IsNullOrWhiteSpace(logData.Source))
            {
                messageText.Append(@" [SOURCE]=" + logData.Source);
            }
            if (!string.IsNullOrWhiteSpace(logData.Message))
            {
                messageText.Append(" " + logData.Message);
            }
            if (!string.IsNullOrWhiteSpace(logData.OtherDetails))
            {
                messageText.Append(" " + logData.OtherDetails);
            }
            return messageText.ToString();
        }

        #endregion
    }
}