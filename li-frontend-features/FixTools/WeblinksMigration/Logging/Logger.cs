using LI.Logging.Log4NetLogger;
using System;

namespace WeblinksMigration.Logging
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

        /// <summary>
        /// Writes the log.
        /// </summary>
        /// <param name="logType">Type of the log.</param>
        /// <param name="logData">The log data.</param>
        private void WriteLog(LogType logType, LogData logData)
        {
            var messageText = logData.Message ?? string.Empty;
            if (logData.WeblinkId > 0  )
            {
                messageText += @" [Weblink ID]=" + Convert.ToString(logData.WeblinkId);
            }
            if (!string.IsNullOrWhiteSpace(logData.WeblinkTitle))
            {
                messageText += @" [Title]=" + logData.WeblinkTitle;
            }
            if (logData.DossierId > 0)
            {
                messageText += @" [DossierID]=" + Convert.ToString(logData.DossierId);
            }
            if (logData.UserId > 0)
            {
                messageText += @" [UserID]=" + Convert.ToString(logData.UserId);
            }

            if (logData.NoteId > 0)
            {
                messageText += @" [NoteID]=" + Convert.ToString(logData.NoteId);
            }
            messageText += logData.OtherDetails ?? string.Empty;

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


        #endregion
    }
}