using System.Configuration;

namespace FirstLogOnDateUpdaterTool.Configuration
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
        /// Gets the solr application usage master URL.
        /// </summary>
        /// <value>
        /// The solr application usage master URL.
        /// </value>
        public static string SecurityLoggingMasterSolrInstanceUrl => ConfigurationManager.AppSettings["SecurityLoggingMasterSolrInstanceUrl"];
        
        /// <summary>
        /// Gets the solr request timeout.
        /// </summary>
        /// <value>
        /// The solr request timeout.
        /// </value>
        public static int SolrRequestTimeout => 600000;

        #endregion
    }
}
