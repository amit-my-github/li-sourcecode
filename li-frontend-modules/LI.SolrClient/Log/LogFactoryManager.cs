using LI.Logging.Log4NetLogger;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace LI.SolrClient.Log
{
    /// <summary>
    /// Log factory manager class
    /// </summary>
    [ExcludeFromCodeCoverage]
    internal static class LogFactoryManager
    {
        #region Member variables

        /// <summary>
        /// The factory
        /// </summary>
        private static readonly ILogFactory Factory = InitializeLogFactory();

        #endregion

        #region Methods
        
        /// <summary>
        /// Returns a logger with the specified name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns log
        /// </returns>
        public static ILog GetLogger(string name)
        {
            return Factory.GetLogger(name);
        }

        /// <summary>
        /// Initializes the log factory.
        /// </summary>
        /// <returns>Returns log factory</returns>
        private static ILogFactory InitializeLogFactory()
        {
            var configPath = AppDomain.CurrentDomain.BaseDirectory.TrimEnd(@"\".ToCharArray()) + @"\Config\SolrClientLog4Net.config";
            if (!File.Exists(configPath)) return new NullLoggerFactory();
            log4net.Config.XmlConfigurator.Configure(new FileInfo(configPath));
            return new Log4NetFactory();
        }

        #endregion
    }
}
