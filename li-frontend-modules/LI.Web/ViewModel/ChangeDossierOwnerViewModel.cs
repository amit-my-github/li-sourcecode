using System.Collections.Generic;
using LI.Model.BusinessModel.Dossier;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Change Owner of Dossier View Model Class.
    /// </summary>
    public class ChangeDossierOwnerViewModel
    {
        /// <summary>
        /// Gets or sets the dossier owner responses.
        /// </summary>
        /// <value>
        /// The dossier owner responses.
        /// </value>
        public ICollection<DossierOwnerResponse> DossierOwnerResponses { get; set; }

    }
}