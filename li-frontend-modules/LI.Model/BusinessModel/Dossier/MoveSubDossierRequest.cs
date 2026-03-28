namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Move sub dossier request class
    /// </summary>
    public class MoveSubDossierRequest
    {
        /// <summary>
        /// Gets or sets the dossier document identifier.
        /// </summary>
        /// <value>
        /// The dossier document identifier.
        /// </value>
        public long DossierDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the parent dossier document identifier.
        /// </summary>
        /// <value>
        /// The parent dossier document identifier.
        /// </value>
        public long ParentDossierDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the position.
        /// </summary>
        /// <value>
        /// The position.
        /// </value>
        public string Position { get; set; }

        /// <summary>
        /// Gets or sets the reference identifier.
        /// </summary>
        /// <value>
        /// The reference identifier.
        /// </value>
        public long ReferenceId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this action is for reordering of sub dossier.
        /// </summary>
        /// <value>
        /// <c>true</c> if this action is for reordering of sub dossier; otherwise, <c>false</c>.
        /// </value>
        public bool IsReorderSubDossier { get; set; }
        
    }
}