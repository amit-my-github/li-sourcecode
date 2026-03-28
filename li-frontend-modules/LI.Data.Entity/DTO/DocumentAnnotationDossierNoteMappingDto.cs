using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Document annotation dossier note mapping dto class
    /// </summary>
    /// <seealso cref="DocumentAnnotationDossierNoteMapping" />
    [Serializable]
    public class DocumentAnnotationDossierNoteMappingDto : DocumentAnnotationDossierNoteMapping
    {
        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }
    }
}
