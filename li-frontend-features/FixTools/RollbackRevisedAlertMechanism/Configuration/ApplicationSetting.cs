using System;
using System.Configuration;
using System.Globalization;

namespace RollbackRevisedAlertMechanism.Configuration
{
    /// <summary>
    /// Application setting class
    /// </summary>
    public static class ApplicationSetting
    {
        #region Properties

        /// <summary>
        /// Gets the database connection string.
        /// </summary>
        /// <value>
        /// The database connection string.
        /// </value>
        public static string DatabaseConnectionString => ConfigurationManager.AppSettings["DatabaseConnectionString"];
        
        /// <summary>
        /// Gets the solr awareness box URL master.
        /// </summary>
        /// <value>
        /// The solr awareness box URL master.
        /// </value>
        public static string SolrAwarenessBoxUrlMaster => ConfigurationManager.AppSettings["SolrAwarenessBoxUrlMaster"];

        /// <summary>
        /// Gets the solr request timeout.
        /// </summary>
        /// <value>
        /// The solr request timeout.
        /// </value>
        public static int SolrRequestTimeout => 600000;
        
        /// <summary>
        /// Gets the size of the bunch.
        /// </summary>
        /// <value>
        /// The size of the bunch.
        /// </value>
        public static int BunchSize => Convert.ToInt32(ConfigurationManager.AppSettings["BunchSize"], CultureInfo.InvariantCulture);

        /// <summary>
        /// The maximum degree of parallelism for user
        /// </summary>
        public const int MaxDegreeOfParallelismForUser = 4;

        #endregion
    }
}
