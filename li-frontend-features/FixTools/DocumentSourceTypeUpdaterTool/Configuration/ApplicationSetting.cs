using System;
using System.Configuration;
using System.Globalization;

namespace DocumentSourceTypeUpdaterTool.Configuration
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
        public static string DatabaseConnectionString => ConfigurationManager.AppSettings["DatabaseConnectionString"];

        /// <summary>
        /// Gets the solr application usage master URL.
        /// </summary>
        /// <value>
        /// The solr application usage master URL.
        /// </value>
        public static string SolrAppUsageMasterUrl => ConfigurationManager.AppSettings["SolrAppUsageMasterUrl"];

        /// <summary>
        /// Gets the solr cloud search core URL.
        /// </summary>
        /// <value>
        /// The solr cloud search core URL.
        /// </value>
        public static string SolrCloudSearchCoreUrl => ConfigurationManager.AppSettings["SolrCloudSearchCoreUrl"];

        /// <summary>
        /// Gets the size of the bunch.
        /// </summary>
        /// <value>
        /// The size of the bunch.
        /// </value>
        public static int BunchSize => Convert.ToInt32(ConfigurationManager.AppSettings["BunchSize"], CultureInfo.InvariantCulture);

        /// <summary>
        /// Gets the size of the rows.
        /// </summary>
        /// <value>
        /// The size of the rows.
        /// </value>
        public static int RowsSize => Convert.ToInt32(ConfigurationManager.AppSettings["RowsSize"], CultureInfo.InvariantCulture);

        /// <summary>
        /// Gets the solr request timeout.
        /// </summary>
        /// <value>
        /// The solr request timeout.
        /// </value>
        public static int SolrRequestTimeout => 900000;

        /// <summary>
        /// Gets the size of the source batch.
        /// </summary>
        /// <value>
        /// The size of the source batch.
        /// </value>
        public static int SourceBatchSize => 200;

        #endregion
    }
}
