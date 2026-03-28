namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Http token request class
    /// </summary>
    public class HttpTokenRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the name of the protocol.
        /// </summary>
        /// <value>
        /// The name of the protocol.
        /// </value>
        public string ProtocolName { get; set; }

        /// <summary>
        /// Gets or sets the key.
        /// </summary>
        /// <value>
        /// The key.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string RequestUrl { get; set; }

        /// <summary>
        /// Gets or sets the post request parameters.
        /// </summary>
        /// <value>
        /// The post request parameters.
        /// </value>
        public string PostRequestParameters { get; set; }

        #endregion
    }
}