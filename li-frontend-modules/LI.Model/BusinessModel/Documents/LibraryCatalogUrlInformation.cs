namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Library catalog url information.
    /// </summary>
    public class LibraryCatalogUrlInformation
    {
        #region Methods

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

        #endregion
    }
}
