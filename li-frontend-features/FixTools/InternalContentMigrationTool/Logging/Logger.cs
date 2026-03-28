using LI.Logging.Log4NetLogger;
using System;
using System.Globalization;
using System.Text;
using System.Threading;

namespace InternalContentMigrationTool.Logging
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
        private void WriteLog(LogType logType, LogData logData)
        {
            var messageText = new StringBuilder("[Thread]: " + Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture)); 
            messageText.Append(logData.CompanyId > 0 ? string.Format(CultureInfo.InvariantCulture, " [CompanyId]: {0}", logData.CompanyId) : string.Empty);
            messageText.Append(!string.IsNullOrWhiteSpace(logData.CompanyName) ? string.Format(CultureInfo.InvariantCulture, " [CompanyName]: {0}", logData.CompanyName) : string.Empty);
            messageText.Append(" [Message]: " + logData.Message ?? string.Empty);
            messageText.Append(logData.OtherDetails ?? string.Empty);
            if (ApplicationLogManager.Logger.IsDebugEnabled)
            {
                Console.WriteLine(logType + @": " + messageText);
            }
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


        #endregion
    }
}