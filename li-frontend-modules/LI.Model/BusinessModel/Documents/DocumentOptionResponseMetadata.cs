namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Document option response metadata
    /// </summary>
    public class DocumentOptionResponseMetadata
    {
        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public string SourceId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to show in original source.
        /// </summary>
        /// <value>
        /// <c>true, if show in original source; otherwise, false</c>.
        /// </value>
        public bool ShowInOriginalSource { get; set; }

        /// <summary>
        /// Gets or sets the permalink URL.
        /// </summary>
        /// <value>
        /// The permalink URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string PermalinkUrl { get; set; }

        /// <summary>
        /// Gets or sets the without fallback URL.
        /// </summary>
        /// <value>
        /// The without fallback URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string WithoutFallbackUrl { get; set; }

        /// <summary>
        /// Gets or sets the without highlighting URL.
        /// </summary>
        /// <value>
        /// The without highlighting URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string WithoutHighlightingUrl { get; set; }

        /// <summary>
        /// Gets or sets the related dossier count.
        /// </summary>
        /// <value>
        /// The related dossier count.
        /// </value>
        public int RelatedDossierCount { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has bookmark.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance has bookmark; otherwise, <c>false</c>.
        /// </value>
        public bool HasBookmark { get; set; }

        /// <summary>
        /// Gets or sets the library catalog identifier.
        /// </summary>
        /// <value>
        /// The library catalog identifier.
        /// </value>
        public long? LibraryCatalogId { get; set; }

        /// <summary>
        /// Gets or sets the library catalog book availability.
        /// </summary>
        /// <value>
        /// The library catalog book availability.
        /// </value>
        public string LibraryCatalogBookAvailability { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is document.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is document; otherwise, <c>false</c>.
        /// </value>
        public bool IsDocument { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is source.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is source; otherwise, <c>false</c>.
        /// </value>
        public bool IsSource { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is ecli group.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is ecli group; otherwise, <c>false</c>.
        /// </value>
        public bool IsEcliGroup { get; set; }

        /// <summary>
        /// Gets or sets the group value.
        /// </summary>
        /// <value>
        /// The group value.
        /// </value>
        public string GroupValue { get; set; }

        /// <summary>
        /// Gets or sets the internal content identifier.
        /// </summary>
        /// <value>
        /// The internal content identifier.
        /// </value>
        public long InternalContentId { get; set; }

    }
}
