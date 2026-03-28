using System.Configuration;

namespace DossierNoteUrlFixer.Configuration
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
        /// Gets the solr instance used for dossier note storage.
        /// </summary>
        /// <value>
        /// The solr instance used for dossier note storage.
        /// </value>
        public static string SolrInstanceUsedForDossierNoteStorage
        {
            get { return ConfigurationManager.AppSettings["SolrInstanceUsedForDossierNoteStorage"]; }
        }

        /// <summary>
        /// Gets the crab URL.
        /// </summary>
        /// <value>
        /// The crab URL.
        /// </value>
        public static string CrabUrl
        {
            get { return ConfigurationManager.AppSettings["CrabUrl"]; }
        }

        /// <summary>
        /// Gets the dossier note URL format.
        /// </summary>
        /// <value>
        /// The dossier note URL format.
        /// </value>
        public static string DossierNoteUrlFormat
        {
            get { return ConfigurationManager.AppSettings["DossierNoteUrlFormat"]; }
        }

        #endregion
    }
}
