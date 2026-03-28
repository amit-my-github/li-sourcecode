using System.Configuration;

namespace DocumentSourceCorrectionTool.Configuration
{
    /// <summary>
    /// Application setting class
    /// </summary>
    public class ApplicationSetting
    {
        #region Properties

        /// <summary>
        /// Gets the application usage solr instance URL.
        /// </summary>
        /// <value>
        /// The application usage solr instance URL.
        /// </value>
        public static string AppUsageSolrInstanceUrl
        {
            get { return ConfigurationManager.AppSettings["AppUsageSolrInstanceUrl"]; }
        }

        #endregion
    }
}
