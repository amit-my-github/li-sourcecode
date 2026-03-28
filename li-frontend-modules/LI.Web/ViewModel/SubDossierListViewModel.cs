using System.Collections.Generic;
using LI.Model.BusinessModel.Dossier;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Sub dossier ListView model class
    /// </summary>
    public class SubDossierListViewModel
    {
        /// <summary>
        /// Gets or sets the sub dossier list.
        /// </summary>
        /// <value>
        /// The sub dossier list.
        /// </value>
        public List<SubDossierListResponse> SubDossierList { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long SubDossierId { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

    }
}