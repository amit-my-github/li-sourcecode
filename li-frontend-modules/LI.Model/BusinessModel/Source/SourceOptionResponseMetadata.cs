namespace LI.Model.BusinessModel.Source
{
    /// <summary>
    /// Source option response metadata class
    /// </summary>
    public class SourceOptionResponseMetadata
    {
        #region Properties

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int SourceId { get; set; }

        /// <summary>
        /// Gets or sets the display code.
        /// </summary>
        /// <value>
        /// The display code.
        /// </value>
        public string DisplayCode { get; set; }

        /// <summary>
        /// Gets or sets the show alert link.
        /// </summary>
        /// <value>
        /// The show alert link.
        /// </value>
        public bool ShowAlertLink { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is book.
        /// </summary>
        /// <value>
        /// True if this instance is book otherwise false.
        /// </value>
        public bool IsBook { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is fallback on.
        /// </summary>
        /// <value>
        /// True if this instance is fallback on; otherwise false.
        /// </value>
        public bool IsFallbackOn { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether, source is on homepage.
        /// </summary>
        /// <value>
        /// True, if source is on homepage; otherwise, false.
        /// </value>
        public bool IsSourceOnHomepage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this source is on book shelf.
        /// </summary>
        /// <value>
        /// True if this Source is on book shelf; otherwise, false.
        /// </value>
        public bool IsSourceInBookshelf { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has bookmark.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance has bookmark; otherwise, <c>false</c>.
        /// </value>
        public bool HasBookmark { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether, catalog is on homepage.
        /// </summary>
        /// <value>
        /// True, if catalog is on homepage; otherwise, false.
        /// </value>
        public bool IsCatalogOnHomepage { get; set; }

        #endregion
    }
}
