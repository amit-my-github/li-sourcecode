namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Email result document meta data class
    /// </summary>
    public class EmailResultDocumentMetadata
    {
        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the type of the special document.
        /// </summary>
        /// <value>
        /// The type of the special document.
        /// </value>
        public string SpecialDocumentType { get; set; }

        /// <summary>
        /// Gets or sets the is pending note.
        /// </summary>
        /// <value>
        /// The is pending note.
        /// </value>
        public bool? IsPendingNote { get; set; }
    }
}
