using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// HomePage dossier list response class for light box
    /// </summary>
    public class AddToHomepageDossierListResponse
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddToHomepageDossierListResponse"/> class.
        /// </summary>
        public AddToHomepageDossierListResponse()
        {
            HomepageDossierList = new List<AddToHomepageDossierListResponse>();
        }

        #endregion

        #region Properties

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
        public ICollection<AddToHomepageDossierListResponse> HomepageDossierList { get; private set; }

        /// <summary>
        /// Determines whether a dossier is public.
        /// </summary>
        /// <value>
        /// <c>true, if a dossier is public otherwise, false</c>.
        /// </value>
        public bool IsPublic { get; set; }

        #endregion
    }
}
