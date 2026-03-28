namespace LI.Web.ViewModel
{
    /// <summary>
    /// Detach Dossier Note View Model Class
    /// </summary>
    public class DetachDossierNoteViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or Sets the note identifier.
        /// </summary>
        /// <value>
        /// The note identifier.
        /// </value>
        public long NoteId { get; set; }

        /// <summary>
        /// Gets or Sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or Sets the title of Note.
        /// </summary>
        /// <value>
        /// The title of Note.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

        #endregion

    }
}