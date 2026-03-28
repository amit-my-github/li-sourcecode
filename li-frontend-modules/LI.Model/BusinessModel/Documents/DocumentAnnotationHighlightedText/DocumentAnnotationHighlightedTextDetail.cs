namespace LI.Model.BusinessModel.Documents.DocumentAnnotationHighlightedText
{
    /// <summary>
    /// Document highlighted annotation detail class
    /// </summary>
    public class DocumentAnnotationHighlightedTextDetail
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int SourceId { get; set; }

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        public int PageNumber { get; set; }

        /// <summary>
        /// Gets or sets the highlighted text.
        /// </summary>
        /// <value>
        /// The highlighted text.
        /// </value>
        public string HighlightedText { get; set; }

        /// <summary>
        /// Gets or sets the annotation identifier.
        /// </summary>
        /// <value>
        /// The annotation identifier.
        /// </value>
        public string AnnotationId { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the dossier note text.
        /// </summary>
        /// <value>
        /// The dossier note text.
        /// </value>
        public string DossierNoteText { get; set; }

        /// <summary>
        /// Gets or sets the dossier note identifier.
        /// </summary>
        /// <value>
        /// The dossier note identifier.
        /// </value>
        public long? DossierNoteId { get; set; }  

        /// <summary>
        /// Gets or sets the added date.
        /// </summary>
        /// <value>
        /// The added date.
        /// </value>
        public System.DateTime AddedDate { get; set; }

        #endregion
    }
}
