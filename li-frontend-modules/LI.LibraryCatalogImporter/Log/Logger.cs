using LI.Logging.Log4NetLogger;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace LI.LibraryCatalogImporter.Log
{
    /// <summary>
    /// Logger class
    /// </summary>
    public class Logger : ILogger
    {
        #region Property

        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        /// <value>
        /// The name of the file.
        /// </value>
        public string FileName { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Initializes the logging.
        /// </summary>
        public void InitializeLogging()
        {
            ApplicationLogSettings.LoggerName = "LibraryCatalogImporterLogger";
            ApplicationLogSettings.ConfigurationFilePath = AppDomain.CurrentDomain.BaseDirectory + @"Config\LibraryCatalogImporterLog4Net.config";
        }

        /// <summary>
        /// Errors the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Error(LogData logData)
        {
            WriteLibraryCatalogLog(LogType.Error, logData);
        }

        /// <summary>
        /// Information the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Info(LogData logData)
        {
            WriteLibraryCatalogLog(LogType.Info, logData);
        }

        /// <summary>
        /// Warnings the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Warning(LogData logData)
        {
            WriteLibraryCatalogLog(LogType.Warning, logData);
        }

        /// <summary>
        /// Debugs the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [ExcludeFromCodeCoverage]
        public void Debug(LogData logData)
        {
            WriteLibraryCatalogLog(LogType.Debug, logData);
        }

        /// <summary>
        /// Constructs the message.
        /// </summary>
        /// <param name="logData">The log data.</param>
        /// <returns>
        /// Returns constructed message
        /// </returns>
        private string ConstructMessage(LogData logData)
        {

            StringBuilder messageText = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(FileName))
            {
                messageText.Append(FileName);
                messageText.Append(' ', 2);
            }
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

        /// <summary>
        /// Writes the log.
        /// </summary>
        /// <param name="logType">Type of the log.</param>
        /// <param name="logData">The log data.</param>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Console.WriteLine(System.String)")]
        [ExcludeFromCodeCoverage]
        private void WriteLibraryCatalogLog(LogType logType, LogData logData)
        {
            var messageText = ConstructMessage(logData);

            if (ApplicationLogManager.Logger.IsDebugEnabled || logType == LogType.Error)
            {
                Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", logType, messageText));
            }
            ApplicationLogManager.WriteLog(logType, messageText);
        }

        #endregion
    }
}