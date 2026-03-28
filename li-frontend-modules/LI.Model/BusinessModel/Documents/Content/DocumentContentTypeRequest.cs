namespace LI.Model.BusinessModel.Documents.Content
{
    /// <summary>
    /// Document content type request class
    /// </summary>
    public class DocumentContentTypeRequest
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
        /// Gets or sets a value indicating whether [get content type from HTTP request].
        /// </summary>
        /// <value>
        ///   true, if get content type from HTTP request otherwise, false.
        /// </value>
        public bool GetContentTypeFromHttpRequest { get; set; }

        /// <summary>
        /// Gets or sets the user agent.
        /// </summary>
        /// <value>
        /// The user agent.
        /// </value>
        public string UserAgent { get; set; }

        #endregion
    }
}