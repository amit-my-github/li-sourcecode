using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Dossier note dto class
    /// </summary>
    /// <seealso cref="DossierNote" />
    [Serializable]
    public class DossierNoteDTO : DossierNote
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

    }
}
