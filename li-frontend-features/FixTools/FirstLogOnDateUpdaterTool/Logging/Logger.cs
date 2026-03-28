using LI.Logging.Log4NetLogger;
using System;
using System.Text;

namespace FirstLogOnDateUpdaterTool.Logging
{
    /// <summary>
    /// Logger class
    /// </summary>
    /// <seealso cref="FirstLogOnDateUpdaterTool.Logging.ILogger" />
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

        /// <summary>
        /// Constructs the message.
        /// </summary>
        /// <param name="logData">The log data.</param>
        /// <returns>
        /// Returns constructed message
        /// </returns>
        private static string ConstructMessage(LogData logData)
        {
            var messageText = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(logData.Message))
            {
                messageText.Append(logData.Message);
            }
            foreach (var prop in logData.GetType().GetProperties())
            {
                var objectValue = prop.GetValue(logData, null)?.ToString();
                if (!string.IsNullOrWhiteSpace(objectValue) && !string.Equals(prop.Name, "Message", StringComparison.OrdinalIgnoreCase))
                {
                    messageText.Append($" [{prop.Name}]={objectValue} ");
                }
            }
            return messageText.Length > 0 ? messageText.ToString() : string.Empty;
        }

        #endregion
    }
}
