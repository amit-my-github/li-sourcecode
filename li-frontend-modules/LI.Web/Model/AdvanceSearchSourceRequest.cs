namespace LI.Web.Model
{
    /// <summary>
    /// Advance search source request class
    /// </summary>
    public class AdvanceSearchSourceRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the display mode.
        /// </summary>
        /// <value>
        /// The display mode.
        /// </value>
        public string DisplayMode { get; set; }

        /// <summary>
        /// Gets or sets the group filter.
        /// </summary>
        /// <value>
        /// The group filter.
        /// </value>
        public string GroupFilter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether include catalog.
        /// </summary>
        /// <value>
        ///   <c>true</c> if include catalog; otherwise, <c>false</c>.
        /// </value>
        public bool IncludeCatalog { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether include library book.
        /// </summary>
        /// <value>
        ///   <c>true</c> if include library book; otherwise, <c>false</c>.
        /// </value>
        public bool IncludeLibraryBook { get; set; }

        #endregion
    }
}