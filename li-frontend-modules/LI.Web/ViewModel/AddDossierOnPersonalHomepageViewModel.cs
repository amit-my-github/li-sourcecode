using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Add dossier on personal homepage view model class
    /// </summary>
    public class AddDossierOnPersonalHomepageViewModel
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddDossierOnPersonalHomepageViewModel"/> class.
        /// </summary>
        public AddDossierOnPersonalHomepageViewModel()
        {
            DossierInfo = new List<AddToHomepageDossierListResponse>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the dossier information.
        /// </summary>
        /// <value>
        /// The dossier information.
        /// </value>
        public ICollection<AddToHomepageDossierListResponse> DossierInfo { get; private set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        #endregion
    }
}