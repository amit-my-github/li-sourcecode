namespace LI.Web.Model
{
    /// <summary>
    /// Social media share request class.
    /// </summary>
    public class SocialMediaShareRequest
    {
        /// <summary>
        /// Gets or sets the type of the share.
        /// </summary>
        /// <value>
        /// The type of the share.
        /// </value>
        public string ShareType { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }
        
        /// <summary>
        /// Gets or sets the is pending note.
        /// </summary>
        /// <value>
        /// The is pending note.
        /// </value>
        public bool? IsPendingNote { get; set; }
    }
}