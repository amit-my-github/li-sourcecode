namespace LI.BusinessLayer.AcademicBookshop.Data
{
    /// <summary>
    /// Intershop service request
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
    public class IntershopServiceRequest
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
        /// Gets or sets the method.
        /// </summary>
        /// <value>
        /// The method.
        /// </value>
        public string Method { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is update order address request.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is update order address request; otherwise, <c>false</c>.
        /// </value>
        public bool IsUpdateOrderAddressRequest { get; set; }

        /// <summary>
        /// Gets or sets the body data.
        /// </summary>
        /// <value>
        /// The body data.
        /// </value>
        public string BodyData { get; set; }
        
        /// <summary>
        /// Gets or sets the authentication token.
        /// </summary>
        /// <value>
        /// The authentication token.
        /// </value>
        public string AuthenticationToken { get; set; }

        /// <summary>
        /// Gets or sets the admin token.
        /// </summary>
        /// <value>
        /// The admin token.
        /// </value>
        public string AdminToken { get; set; }

        #endregion
    }
}
