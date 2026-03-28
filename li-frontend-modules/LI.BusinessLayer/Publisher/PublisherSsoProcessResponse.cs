namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Publisher sso process response class
    /// </summary>
    public class PublisherSsoProcessResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is sso recognized.
        /// </summary>
        /// <value>
        ///   true, if this instance is sso recognized; otherwise, false.
        /// </value>
        public bool IsSsoORecognized { get; set; }

        /// <summary>
        /// Gets or sets the sso protocol.
        /// </summary>
        /// <value>
        /// The sso protocol.
        /// </value>
        public string SsoProtocol { get; set; }

        /// <summary>
        /// Gets or sets the document URL.
        /// </summary>
        /// <value>
        /// The document URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string DocumentUrl { get; set; }

        #endregion
    }
}