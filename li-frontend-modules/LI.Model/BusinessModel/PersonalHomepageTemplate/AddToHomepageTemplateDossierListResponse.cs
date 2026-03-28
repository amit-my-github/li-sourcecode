using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepageTemplate
{
    /// <summary>
    /// Add to homepage template dossier list response class
    /// </summary>
    public class AddToHomepageTemplateDossierListResponse
    {
        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the dossier document identifier.
        /// </summary>
        /// <value>
        /// The dossier document identifier.
        /// </value>
        public long? DossierDocId { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long SubDossierId { get; set; }

        /// <summary>
        /// Gets or sets the home page dossier list.
        /// </summary>
        /// <value>
        /// The home page dossier list.
        /// </value>
        public List<AddToHomepageTemplateDossierListResponse> HomepageTemplateDossierList { get; set; }

    }
}