namespace LI.Web.ViewModel
{
    /// <summary>
    /// Catalog document View model
    /// </summary>
    public class CatalogDocumentViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the library catalog.
        /// </summary>
        /// <value>
        /// The library catalog.
        /// </value>
        public LibraryCatalogDocumentViewModel LibraryCatalog { get; set; }

        /// <summary>
        /// Gets or sets the document URL.
        /// </summary>
        /// <value>
        /// The document URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string DocumentUrl { get; set; }

        /// <summary>
        /// Gets or sets the current user identifier.
        /// </summary>
        /// <value>
        /// The current user identifier.
        /// </value>
        public int CurrentUserId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow to borrow library catalog.
        /// </summary>
        /// <value>
        ///   true, if this instance is allow to borrow library catalog; otherwise, false.
        /// </value>
        public bool? IsAllowToBorrowLibraryCatalog { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether from public page.
        /// </summary>
        /// <value>
        ///   true if from public page otherwise,false .
        /// </value>
        public bool FromPublicPage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether from catalog admin page.
        /// </summary>
        /// <value>
        ///   <c>true</c> if from catalog admin page otherwise, <c>false</c>.
        /// </value>
        public bool FromCatalogAdminPage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show place code.
        /// </summary>
        /// <value>
        ///   true, if this instance is show place code otherwise return false.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ShowPlace")]
        public bool IsShowPlaceCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show location.
        /// </summary>
        /// <value>
        ///   true, if there is any location value available otherwise return false.
        /// </value>
        public bool IsShowLocation { get; set; }

        #endregion
    }
}