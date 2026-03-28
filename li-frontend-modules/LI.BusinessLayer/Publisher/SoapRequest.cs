namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    ///  Soap request class
    /// </summary>
    public class SoapRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the sso identifier.
        /// </summary>
        /// <value>
        /// The sso identifier.
        /// </value>
        public long SsoId { get; set; }

        /// <summary>
        /// Gets or sets the proxy class file path.
        /// </summary>
        /// <value>
        /// The proxy class file path.
        /// </value>
        public string ProxyClassPath { get; set; }

        /// <summary>
        /// Gets or sets the type of the proxy class.
        /// </summary>
        /// <value>
        /// The type of the proxy class.
        /// </value>
        public string ProxyClassType { get; set; }

        /// <summary>
        /// Gets or sets the name of the SOAP function.
        /// </summary>
        /// <value>
        /// The name of the SOAP function.
        /// </value>
        public string SoapFunctionName { get; set; }

        /// <summary>
        /// Gets or sets the session request variable.
        /// </summary>
        /// <value>
        /// The session request variable.
        /// </value>
        public string SessionRequestVariable { get; set; }

        /// <summary>
        /// Gets or sets the initial session request URL.
        /// </summary>
        /// <value>
        /// The initial session request URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string InitialSessionRequestUrl { get; set; }

        /// <summary>
        /// Gets or sets the ip address.
        /// </summary>
        /// <value>
        /// The ip address.
        /// </value>
        public string IpAddress { get; set; }

        #endregion
    }
}