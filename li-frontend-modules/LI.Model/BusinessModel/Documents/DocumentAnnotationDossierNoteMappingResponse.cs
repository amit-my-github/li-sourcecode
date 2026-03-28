namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Document annotation dossier note mapping response class
    /// </summary>
    public class DocumentAnnotationDossierNoteMappingResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the dossier note identifier.
        /// </summary>
        /// <value>
        /// The dossier note identifier.
        /// </value>
        public long DossierNoteId { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        #endregion
    }
}
