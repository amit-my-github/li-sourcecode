using System;

namespace LI.SolrClient.Configuration
{
    /// <summary>
    /// Solr configuration class
    /// </summary>
    public class SolrConfiguration
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrConfiguration"/> class.
        /// </summary>
        /// <param name="url">The URL.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        public SolrConfiguration(string url)
            : this(url, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrConfiguration" /> class.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="timeout">The timeout in milliseconds.</param>
        /// <exception cref="ArgumentNullException">url</exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        public SolrConfiguration(string url, int timeout)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                throw  new ArgumentNullException(nameof(url));
            }
            Url = url;
            Timeout = timeout;
            SchemaPath = "schema?wt=json";
            PingPath = "admin/ping";
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the solr query URL.
        /// </summary>
        /// <value>
        /// The solr query URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the ping path.
        /// </summary>
        /// <value>
        /// The ping path.
        /// </value>
        public string PingPath { get; set; }

        /// <summary>
        /// Gets or sets the schema path.
        /// </summary>
        /// <value>
        /// The schema path.
        /// </value>
        public string SchemaPath { get; set; }

        /// <summary>
        /// Gets or sets the request timeout in milliseconds.
        /// </summary>
        /// <value>
        /// The request timeout.
        /// </value>
        public int Timeout { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether retry on timeout.
        /// </summary>
        /// <value>
        ///   <c>true</c> if retry on timeout; otherwise, <c>false</c>.
        /// </value>
        public bool RetryOnTimeout { get; set; }

        /// <summary>
        /// Gets or sets the retry interval in milliseconds.
        /// </summary>
        /// <value>
        /// The retry interval in milliseconds.
        /// </value>
        public int? RetryInterval { get; set; }

        #endregion
    }
}
