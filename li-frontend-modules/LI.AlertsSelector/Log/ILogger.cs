namespace LI.AlertsSelector.Log
{
    /// <summary>
    /// I logger class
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