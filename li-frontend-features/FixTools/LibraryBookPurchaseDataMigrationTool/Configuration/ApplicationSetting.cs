using System;
using System.Configuration;
using System.Globalization;

namespace LibraryBookPurchaseDataMigrationTool.Configuration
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
        public static string SolrAppUsageMasterUrl => ConfigurationManager.AppSettings["SolrAppUsageMasterUrl"];

        /// <summary>
        /// Gets the size of the bunch.
        /// </summary>
        /// <value>
        /// The size of the bunch.
        /// </value>
        public static int BunchSize => Convert.ToInt32(ConfigurationManager.AppSettings["BunchSize"], CultureInfo.InvariantCulture);

        /// <summary>
        /// Gets the solr request timeout.
        /// </summary>
        /// <value>
        /// The solr request timeout.
        /// </value>
        public static int SolrRequestTimeout => 600000;

        /// <summary>
        /// Gets the migrate till production release.
        /// </summary>
        /// <value>
        /// The migrate till production release.
        /// </value>
        public static string MigrateTillProductionRelease => ConfigurationManager.AppSettings["MigrateTillProductionRelease"];

        #endregion
    }
}
