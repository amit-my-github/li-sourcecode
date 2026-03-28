using LI.Logging.Log4NetLogger;
using System;
using System.Threading;

namespace AlertsPowerFilterAnalyzer.Log
{
    /// <summary>
    /// Logger class
    /// </summary>
    public class Logger : ILogger
    {
        #region Nested Enums, Structs, and Classes

        /// <summary>
        /// Log type enum
        /// </summary>
        public enum LogType
        {
            /// <summary>
            /// The information
            /// </summary>
            Info,
            /// <summary>
            /// The warning
            /// </summary>
            Warning,
            /// <summary>
            /// The error
            /// </summary>
            Error,
            /// <summary>
            /// The debug
            /// </summary>
            Debug
        }

        #endregion

        #region Methods

        /// <summary>
        /// Initializes the logging.
        /// </summary>
        public void InitializeLogging()
        {
            ApplicationLogSettings.LoggerName = Configuration.ApplicationSetting.LogType == "Default" ? "DefaultLogger" : "CommaSeparateLogger";
            ApplicationLogSettings.ConfigurationFilePath = AppDomain.CurrentDomain.BaseDirectory + @"Log4Net.config";
        }

        /// <summary>
        /// Writes the log.
        /// </summary>
        /// <param name="logType">Type of the log.</param>
        /// <param name="logData">The log data.</param>
        private void WriteLog(LogType logType, LogData logData)
        {
            string messageText = Configuration.ApplicationSetting.LogType == "Default" ? GetMessage(logData) : GetCommaSeperatedMessage(logData);
            if (ApplicationLogManager.Logger.IsDebugEnabled)
            {
                Console.WriteLine(logType.ToString() + @": " + messageText);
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
        /// Gets the message.
        /// </summary>
        /// <param name="logData">The log data.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private string GetMessage(LogData logData)
        {
            var messageText = "[Thread]=" + Thread.CurrentThread.ManagedThreadId + " " + (logData.Message ?? string.Empty);
            if (logData.AlertId.HasValue)
            {
                messageText += @"   [ALERT ID]=" + Convert.ToString(logData.AlertId.Value);
            }
            if (!string.IsNullOrWhiteSpace(logData.AlertName))
            {
                messageText += @"   [ALERT NAME]=" + logData.AlertName;
            }
            if (!string.IsNullOrWhiteSpace(logData.SendNotification))
            {
                messageText += @"   [SEND EMAIL]=" + logData.SendNotification;
            }
            if (!string.IsNullOrWhiteSpace(logData.SearchText))
            {
                messageText += @"   [SEARCH TEXT]=" + logData.SearchText;
            }
            if (!string.IsNullOrWhiteSpace(logData.SearchType))
            {
                messageText += @"   [SEARCH TYPE]=" + logData.SearchType;
            }
            if (!string.IsNullOrWhiteSpace(logData.Words))
            {
                messageText += @"   [POWER FILTER]=" + logData.Words;
            }
            if (!string.IsNullOrWhiteSpace(logData.UserId))
            {
                messageText += @"   [USER ID]=" + logData.UserId;
            }
            if (!string.IsNullOrWhiteSpace(logData.UserName))
            {
                messageText += @"   [USER NAME]=" + logData.UserName;
            }
            if (!string.IsNullOrWhiteSpace(logData.CompanyName))
            {
                messageText += @"   [COMPANY NAME]=" + logData.CompanyName;
            }
            if (logData.IsAlertMigrated.HasValue)
            {
                messageText += @"   [IS MIGRATED]=" + (logData.IsAlertMigrated.Value ? "Yes" : "No");    
            }

            messageText += logData.OtherDetails ?? string.Empty;
            return messageText;
        }

        /// <summary>
        /// Gets the comma seperated message.
        /// </summary>
        /// <param name="logData">The log data.</param>
        /// <returns>
        /// Returns message with comma seperated values
        /// </returns>
        private string GetCommaSeperatedMessage(LogData logData)
        {
            var messageText = string.Empty;
            if (logData.AlertId.HasValue)
            {
                messageText += Convert.ToString(logData.AlertId.Value);
            }
            if (!string.IsNullOrWhiteSpace(logData.AlertName))
            {
                if (logData.AlertName.Contains(","))
                {
                    logData.AlertName = "\"" + logData.AlertName.Replace("\"", "\"\"") + "\"";
                }
                messageText += @"," + logData.AlertName;
            }
            if (!string.IsNullOrWhiteSpace(logData.SendNotification))
            {
                messageText += @"," + logData.SendNotification;
            }
            if (!string.IsNullOrWhiteSpace(logData.SearchText))
            {
                if (logData.SearchText.Contains(","))
                {
                    logData.SearchText = "\"" + logData.SearchText.Replace("\"", "\"\"") + "\"";
                }
                messageText += @"," + logData.SearchText;
            }
            if (!string.IsNullOrWhiteSpace(logData.SearchType))
            {
                messageText += @"," + logData.SearchType;
            }
            if (!string.IsNullOrWhiteSpace(logData.Words))
            {
                if (logData.Words.Contains(","))
                {
                    logData.Words = "\"" + logData.Words.Replace("\"", "\"\"") + "\"";
                }
                messageText += @"," + logData.Words;
            }
            if (!string.IsNullOrWhiteSpace(logData.UserId))
            {
                messageText += @"," + logData.UserId;
            }
            if (!string.IsNullOrWhiteSpace(logData.UserName))
            {
                if (logData.UserName.Contains(","))
                {
                    logData.UserName = "\"" + logData.UserName.Replace("\"", "\"\"") + "\"";
                }
                messageText += @"," + logData.UserName;
            }
            if (!string.IsNullOrWhiteSpace(logData.CompanyName))
            {
                if (logData.CompanyName.Contains(","))
                {
                    logData.CompanyName = "\"" + logData.CompanyName.Replace("\"", "\"\"") + "\"";
                }
             
                messageText += @"," + logData.CompanyName;
            }
            if (logData.IsAlertMigrated.HasValue)
            {
                messageText += logData.IsAlertMigrated.Value ? @",Yes" : @",No";    
            }
            
            messageText += logData.OtherDetails ?? string.Empty;

            return messageText;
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
        /// Informations the specified log data.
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

        #endregion
    }
}