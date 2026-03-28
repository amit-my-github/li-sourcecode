using System.Configuration;

namespace FixSearchSuggestionLogTool.Configuration
{
    /// <summary>
    /// Application setting class
    /// </summary>
    public class ApplicationSetting
    {
        #region Properties

        /// <summary>
        /// Gets the logging master solr instance URL.
        /// </summary>
        /// <value>
        /// The logging master solr instance URL.
        /// </value>
        public static string LoggingMasterSolrInstanceUrl => ConfigurationManager.AppSettings["LoggingMasterSolrInstanceUrl"];

        /// <summary>
        /// Gets the solr request timeout.
        /// </summary>
        /// <value>
        /// The solr request timeout.
        /// </value>
        public static int SolrRequestTimeout => 120000;

        /// <summary>
        /// Gets the size of the bunch.
        /// </summary>
        /// <value>
        /// The size of the bunch.
        /// </value>
        public static int BunchSize => 100;

        /// <summary>
        /// The update batch size
        /// </summary>
        public static int UpdateBatchSize => 200;

        #endregion
    }
}
