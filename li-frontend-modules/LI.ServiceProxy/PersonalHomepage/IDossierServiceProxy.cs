using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.PersonalHomepage;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Interface for Dossier service proxy
    /// </summary>
    public interface IDossierServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the add to home page dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns homepage dossier response for lightbox
        /// </returns>
        AddDossierToHomepageResponse GetAddToHomepageDossiers(int userId, int companyId);

        /// <summary>
        /// Adds the dossier on homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        string AddDossierOnHomepage(AddDossierOnHomepageRequest requestData);

        /// <summary>
        /// changed pinned dossier status.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns the status of action.
        /// </returns>
        string ChangePinnedDossierStatusOfPersonalHomepage(PinnedUnpinnedDossierFromHomepageRequest requestData);

        /// <summary>
        /// Gets the homepage dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns homepage pinned and unpinned dossier list.
        /// </returns>
        HomepageDossierResponse GetHomepageDossiers(int userId);

        #endregion
    }
}
