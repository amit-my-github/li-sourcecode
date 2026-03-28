using System.Configuration;

namespace AlertsPowerFilterAnalyzer.Configuration
{
    /// <summary>
    /// Application setting class
    /// </summary>
    public class ApplicationSetting
    {
        #region Properties

        /// <summary>
        /// Gets the database connection string.
        /// </summary>
        /// <value>
        /// The database connection string.
        /// </value>
        public static string DatabaseConnectionString
        {
            get { return ConfigurationManager.AppSettings["DatabaseConnectionString"]; }
        }

        /// <summary>
        /// Gets the etiketta URL.
        /// </summary>
        /// <value>
        /// The etiketta URL.
        /// </value>
        public static string EtikettaUrl
        {
            get { return ConfigurationManager.AppSettings["EtikettaURL"]; }
        }

        /// <summary>
        /// Gets the etiketta request timeout.
        /// </summary>
        /// <value>
        /// The etiketta request timeout.
        /// </value>
        public static string EtikettaRequestTimeout
        {
            get { return ConfigurationManager.AppSettings["EtikettaRequestTimeout"]; }
        }

        /// <summary>
        /// Gets the maximum degree of parallelism.
        /// </summary>
        /// <value>
        /// The maximum degree of parallelism.
        /// </value>
        public static string MaxDegreeOfParallelism
        {
            get { return ConfigurationManager.AppSettings["MaxDegreeOfParallelism"]; }
        }


        /// <summary>
        /// Gets the type of the log.
        /// </summary>
        /// <value>
        /// The type of the log.
        /// </value>
        public static string LogType
        {
            get { return ConfigurationManager.AppSettings["LogType"]; }
        }
        
        #endregion
    }
}