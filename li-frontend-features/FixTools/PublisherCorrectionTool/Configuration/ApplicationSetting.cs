using System;
using System.Configuration;
using System.Globalization;

namespace PublisherCorrectionTool.Configuration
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
        public static string LoggingMasterSolrInstanceUrl
        {
            get { return ConfigurationManager.AppSettings["LoggingMasterSolrInstanceUrl"]; }
        }

        /// <summary>
        /// Creates new publisher name.
        /// </summary>
        /// <value>
        /// The new name of the publisher.
        /// </value>
        public static string NewPublisherName
        {
            get { return ConfigurationManager.AppSettings["NewPublisherName"]; }
        }

        /// <summary>
        /// Gets the old name of the publisher.
        /// </summary>
        /// <value>
        /// The old name of the publisher.
        /// </value>
        public static string OldPublisherName
        {
            get { return ConfigurationManager.AppSettings["OldPublisherName"]; }
        }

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
        public static int SolrRequestTimeout => 600000;

        #endregion
    }
}
