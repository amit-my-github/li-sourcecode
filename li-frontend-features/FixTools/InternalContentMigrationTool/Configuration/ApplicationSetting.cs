using System;
using System.Configuration;
using System.Globalization;

namespace InternalContentMigrationTool.Configuration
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
        /// Gets the solr cloud search core URL.
        /// </summary>
        /// <value>
        /// The solr cloud search core URL.
        /// </value>
        public static string SolrCloudSearchCoreUrl => ConfigurationManager.AppSettings["SolrCloudSearchCoreUrl"];

        /// <summary>
        /// Gets the internal content access code.
        /// </summary>
        /// <value>
        /// The internal content access code.
        /// </value>
        public static string InternalContentAccessCode => ConfigurationManager.AppSettings["InternalContentAccessCode"];

        /// <summary>
        /// Gets the solr request timeout.
        /// </summary>
        /// <value>
        /// The solr request timeout.
        /// </value>
        public static int SolrRequestTimeout => 900000;

        /// <summary>
        /// Gets the size of the internal content batch.
        /// </summary>
        /// <value>
        /// The size of the internal content batch.
        /// </value>
        public static int InternalContentBatchSize => 200;

        #endregion
    }
}
