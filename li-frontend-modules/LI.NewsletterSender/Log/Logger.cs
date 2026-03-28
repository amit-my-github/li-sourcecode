using LI.Logging.Log4NetLogger;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Threading;

namespace LI.NewsletterSender.Log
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
            log4net.GlobalContext.Properties["Application"] = "LI.NewsletterSender";
            ApplicationLogSettings.LoggerName = "NewsletterSenderLogger";
            ApplicationLogSettings.ConfigurationFilePath = AppDomain.CurrentDomain.BaseDirectory + @"Config\NewsletterSenderLog4Net.config";
        }

        /// <summary>
        /// Errors the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Error(LogData logData)
        {
            WriteNewsletterSenderLog(LogType.Error, logData);
        }

        /// <summary>
        /// Information the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Info(LogData logData)
        {
            WriteNewsletterSenderLog(LogType.Info, logData);
        }

        /// <summary>
        /// Warnings the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Warning(LogData logData)
        {
            WriteNewsletterSenderLog(LogType.Warning, logData);
        }

        /// <summary>
        /// Debugs the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Debug(LogData logData)
        {
            WriteNewsletterSenderLog(LogType.Debug, logData);
        }

        /// <summary>
        /// Writes the log.
        /// </summary>
        /// <param name="logType">Type of the log.</param>
        /// <param name="logData">The log data.</param>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Console.WriteLine(System.String)")]
        [ExcludeFromCodeCoverage]
        private static void WriteNewsletterSenderLog(LogType logType, LogData logData)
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
            var messageText = "[Thread]=" + Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture) + " " + (logData.Message ?? string.Empty);
            if (logData.DossierId.HasValue)
            {
                messageText += @" [DOSSIER ID]=" + Convert.ToString(logData.DossierId.Value, CultureInfo.InvariantCulture);
            }
            messageText += logData.OtherDetails ?? string.Empty;
            return messageText;
        }
        
        #endregion
    }
}
