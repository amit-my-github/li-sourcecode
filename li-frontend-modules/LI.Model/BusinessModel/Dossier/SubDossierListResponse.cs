using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Sub dossier list request class
    /// </summary>
   public class SubDossierListResponse
    {
        /// <summary>
        /// Gets or sets the dossier document identifier.
        /// </summary>
        /// <value>
        /// The dossier document identifier.
        /// </value>
        public long DossierDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long SubDossierId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the parent dossier document identifier.
        /// </summary>
        /// <value>
        /// The parent dossier document identifier.
        /// </value>
        public long? ParentDossierDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the level.
        /// </summary>
        /// <value>
        /// The level.
        /// </value>
        public int Level { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier list.
        /// </summary>
        /// <value>
        /// The sub dossier list.
        /// </value>
        public List<SubDossierListResponse> SubDossierList { get; set; }
    }
}