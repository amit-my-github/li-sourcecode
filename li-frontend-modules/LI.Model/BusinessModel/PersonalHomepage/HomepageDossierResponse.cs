using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// HomePage Dossier response class
    /// </summary>
    public class HomepageDossierResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageDossierResponse" /> class.
        /// </summary>
        public HomepageDossierResponse()
        {
            PinnedDossiers = new List<HomepageDossierListResponse>();
            UnpinnedDossiers = new List<HomepageDossierListResponse>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the pinned dossiers.
        /// </summary>
        /// <value>
        /// The pinned dossiers.
        /// </value>
        public ICollection<HomepageDossierListResponse> PinnedDossiers { get; private set; }

        /// <summary>
        /// Gets or sets the unpinned dossiers.
        /// </summary>
        /// <value>
        /// The unpinned dossiers.
        /// </value>
        public ICollection<HomepageDossierListResponse> UnpinnedDossiers { get; private set; }

        #endregion
    }
}
