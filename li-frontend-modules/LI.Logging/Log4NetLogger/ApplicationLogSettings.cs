namespace LI.Logging.Log4NetLogger
{
    /// <summary>
    /// Application log settings class
    /// </summary>
    public static class ApplicationLogSettings
    {
        /// <summary>
        /// Gets or sets the configuration file path.
        /// </summary>
        /// <value>
        /// The configuration file path.
        /// </value>
        public static string ConfigurationFilePath { get; set; }

        /// <summary>
        /// Gets or sets the use application configuration.
        /// </summary>
        /// <value>
        /// The use application configuration.
        /// </value>
        public static bool? UseApplicationConfiguration { get; set; }

        /// <summary>
        /// Gets or sets the name of the logger.
        /// </summary>
        /// <value>
        /// The name of the logger.
        /// </value>
        public static string LoggerName { get; set; }
    }
}
