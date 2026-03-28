namespace LI.SolrClient.Commands
{
    /// <summary>
    /// Connection data class
    /// </summary>
    public class ConnectionData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the type of the content.
        /// </summary>
        /// <value>
        /// The type of the content.
        /// </value>
        public string ContentType { get; set; }

        /// <summary>
        /// Gets or sets the timeout.
        /// </summary>
        /// <value>
        /// The timeout.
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
