namespace LI.Web.ViewModel
{
    /// <summary>
    /// View model for dossier result
    /// </summary>
    public class ShareViaLinkViewModel
    {
        #region Properties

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
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is share via link.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is share via link; otherwise, <c>false</c>.
        /// </value>
        public bool IsShareViaLink { get; set; }

        /// <summary>
        /// Gets or Sets the ActionMessageViewModel
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        #endregion
    }
}