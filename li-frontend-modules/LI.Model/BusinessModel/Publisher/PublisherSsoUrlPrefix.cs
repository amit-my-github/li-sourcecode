namespace LI.Model.BusinessModel.Publisher
{
    /// <summary>
    /// Publisher sso URL prefix class
    /// </summary>
    public class PublisherSsoUrlPrefix
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the URL prefix.
        /// </summary>
        /// <value>
        /// The URL prefix.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string UrlPrefix { get; set; }
    }
}
