namespace LI.Core.Net
{
    /// <summary>
    /// URL cleanup class
    /// </summary>
    public class UrlCleanupResult

    {
        #region Properties

        /// <summary>
        /// Gets or sets the bookmark.
        /// </summary>
        /// <value>
        /// The bookmark.
        /// </value>
        public string Bookmark { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        #endregion
    }
}
