namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Document information class
    /// </summary>
    public class DossierDocument
    {
        #region Properties

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

         /// <summary>
         /// Gets or sets the type of the document.
         /// </summary>
         /// <value>
         /// The type of the document.
         /// </value>
        public string DocumentType { get; set; }

        /// <summary>
        /// Gets or sets the dossier note identifier.
        /// </summary>
        /// <value>
        /// The dossier note identifier.
        /// </value>
        public long? DossierNoteId { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int? SourceId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether selected document is pending note.
        /// </summary>
        /// <value>
        /// True, if selected document is pending note; otherwise, false.
        /// </value>
        public bool IsPendingNote { get; set; }

        #endregion
    }
}