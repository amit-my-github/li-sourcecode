namespace WeblinksMigration.Model
{
    /// <summary>
    /// Dossier document class
    /// </summary>
    public class DossierDocument
    {
        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the document added date.
        /// </summary>
        /// <value>
        /// The document added date.
        /// </value>
        public System.DateTime? DocAddedDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is document reference document.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is document reference document; otherwise, <c>false</c>.
        /// </value>
        public bool IsDocRefDoc { get; set; }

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
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public int SortingPriority { get; set; }




    }
}