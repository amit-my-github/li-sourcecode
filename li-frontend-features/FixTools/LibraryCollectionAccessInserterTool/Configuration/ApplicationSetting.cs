using System.Configuration;

namespace LibraryCollectionAccessInserterTool.Configuration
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

        #endregion
    }
}