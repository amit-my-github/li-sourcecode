using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Dossier document dto class
    /// </summary>
    /// <seealso cref="DossierDoc" />
    [Serializable]
    public class DossierDocDTO : DossierDoc
    {
        /// <summary>
        /// Gets or sets the doss note document identifier.
        /// </summary>
        /// <value>
        /// The doss note document identifier.
        /// </value>
        public string DossNoteDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the UUID.
        /// </summary>
        /// <value>
        /// The UUID.
        /// </value>
        public string Uuid { get; set; }

        /// <summary>
        /// Gets or sets the level.
        /// </summary>
        /// <value>
        /// The level.
        /// </value>
        public int? Level { get; set; }

        /// <summary>
        /// Gets or sets the name of the sub dossier.
        /// </summary>
        /// <value>
        /// The name of the sub dossier.
        /// </value>
        public string SubDossierName { get; set; }

        /// <summary>
        /// Gets or sets the name of the dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier.
        /// </value>
        public string DossierName { get; set; }
    }
}
