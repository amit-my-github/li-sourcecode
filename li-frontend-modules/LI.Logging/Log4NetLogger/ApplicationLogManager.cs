using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace LI.Logging.Log4NetLogger
{
    /// <summary>
    /// Application log manager class
    /// </summary>
    public static class ApplicationLogManager
    {
        /// <summary>
        /// The factory
        /// </summary>
        private static ILogFactory _factory;

        /// <summary>
        /// The logger
        /// </summary>
        private static ILog _logger;


        /// <summary>
        /// Initializes the <see cref="ApplicationLogManager"/> class.
        /// </summary>
        [SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline")]
#pragma warning disable S3963 // "static" fields should be initialized inline
        static ApplicationLogManager()
#pragma warning restore S3963 // "static" fields should be initialized inline
        {
            if (ApplicationLogSettings.UseApplicationConfiguration.HasValue && ApplicationLogSettings.UseApplicationConfiguration.Value)
            {
                log4net.Config.XmlConfigurator.Configure();
                _factory = new Log4NetFactory();
            }
            else
            {
                var configPath = string.IsNullOrWhiteSpace(ApplicationLogSettings.ConfigurationFilePath) ? AppDomain.CurrentDomain.BaseDirectory.TrimEnd(@"\".ToCharArray()) + @"\Config\ApplicationLog4Net.config" : ApplicationLogSettings.ConfigurationFilePath;
                if (File.Exists(configPath))
                {
                    log4net.Config.XmlConfigurator.Configure(new FileInfo(configPath));
                    // use the log4net logger if exist
                    _factory = new Log4NetFactory();
                }
                else
                {
                    _factory = new NullLoggerFactory();
                }
            }
        }

        /// <summary>
        /// Assigns a new logger factory programmatically.
        /// </summary>
        /// <param name="factory">The factory.</param>
        /// <exception cref="ArgumentNullException">factory</exception>
        public static void AssignFactory(ILogFactory factory)
        {
            _factory = factory ?? throw new ArgumentNullException("factory");
            _logger = null;
        }

        /// <summary>
        /// Gets the logger.
        /// </summary>
        /// <value>
        /// The logger.
        /// </value>
        public static ILog Logger
        {
            get { return _logger ?? (_logger = _factory.GetLogger(string.IsNullOrWhiteSpace(ApplicationLogSettings.LoggerName) ? "ApplicationLogger" : ApplicationLogSettings.LoggerName)); }
        }

        /// <summary>
        /// Writes the alerts selector log.
        /// </summary>
        /// <param name="logType">Type of the log.</param>
        /// <param name="messageText">The message text.</param>
        [ExcludeFromCodeCoverage]
        public static void WriteLog(LogType logType, string messageText)
        {
            switch (logType)
            {
                case LogType.Info:
                    Logger.Info(messageText);
                    break;
                case LogType.Warning:
                    Logger.Warn(messageText);
                    break;
                case LogType.Error:
                    Logger.Error(messageText);
                    break;
                case LogType.Debug:
                    Logger.Debug(messageText);
                    break;
            }
        }
    }
}
