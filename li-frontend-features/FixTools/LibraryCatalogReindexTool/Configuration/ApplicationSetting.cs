using System.Configuration;

namespace LibraryCatalogReindexTool.Configuration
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
        /// Gets the own cloud path for file upload.
        /// </summary>
        /// <value>
        /// The own cloud path for file upload.
        /// </value>
        public static string OwnCloudPathForFileUpload => ConfigurationManager.AppSettings["OwnCloudPathForFileUpload"];

        /// <summary>
        /// Gets the own cloud user name for file upload.
        /// </summary>
        /// <value>
        /// The own cloud user name for file upload.
        /// </value>
        public static string OwnCloudUserNameForFileUpload => ConfigurationManager.AppSettings["OwnCloudUserNameForFileUpload"];

        /// <summary>
        /// Gets the own cloud password for file upload.
        /// </summary>
        /// <value>
        /// The own cloud password for file upload.
        /// </value>
        public static string OwnCloudPasswordForFileUpload => ConfigurationManager.AppSettings["OwnCloudPasswordForFileUpload"];

        #endregion
    }
}
