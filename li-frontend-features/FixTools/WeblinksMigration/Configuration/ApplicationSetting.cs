using System.Configuration;

namespace WeblinksMigration.Configuration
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

        #endregion
    }
}
