namespace ParliamentHistoryAlertMigrationTool.Logging
{
    /// <summary>
    /// Interface for the logger.
    /// </summary>
    public interface ILogger
    {
        #region Methods

        /// <summary>
        /// Initializes the logging.
        /// </summary>
        void InitializeLogging();

        /// <summary>
        /// Errors the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Error")]
        void Error(LogData logData);

        /// <summary>
        /// Informations the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        void Info(LogData logData);
        
        /// <summary>
        /// Warnings the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        void Warning(LogData logData);

        /// <summary>
        /// Debugs the specified log data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        void Debug(LogData logData);

        #endregion
    }
}
