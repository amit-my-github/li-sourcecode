using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Add dossier to homepage response class
    /// </summary>
    public class AddDossierToHomepageResponse
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddDossierToHomepageResponse"/> class.
        /// </summary>
        public AddDossierToHomepageResponse()
        {
            AddToHomepageDossierListResponse = new List<AddToHomepageDossierListResponse>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the add to homepage dossier list response.
        /// </summary>
        /// <value>
        /// The add to homepage dossier list response.
        /// </value>
        public ICollection<AddToHomepageDossierListResponse> AddToHomepageDossierListResponse { get; private set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        #endregion
    }
}
