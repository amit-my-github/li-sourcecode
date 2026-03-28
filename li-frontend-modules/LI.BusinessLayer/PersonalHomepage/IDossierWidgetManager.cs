using LI.Data.Entity;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.PersonalHomepage;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Interface for dossier widget manager.
    /// </summary>
    public interface IDossierWidgetManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Checks the maximum limit status to add dossier on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return max limit status for dossier
        /// </returns>
        string CheckMaxLimitStatusToAddDossierOnHomepage(int userId);

        /// <summary>
        /// Gets the added dossier count on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return dossier count which are added to personal home page
        /// </returns>
        int GetAddedDossierCountOnHomepage(int userId);

        /// <summary>
        /// changed pinned dossier status.
        /// </summary>
        /// <param name="pinnedUnpinnedDossierFromHomepageRequest">The pinned unpinned dossier request.</param>
        /// <returns>
        /// Return the status of action.
        /// </returns>
        string ChangePinnedDossierStatusOfPersonalHomepage(PinnedUnpinnedDossierFromHomepageRequest pinnedUnpinnedDossierFromHomepageRequest);

        /// <summary>
        /// Adds the un pinned dossier.
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        void AddUnpinnedDossier(HomepageDossier homepageDossier);

        /// <summary>
        /// Removes the unused unpinned items.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        void RemoveUnusedUnpinnedItems(int userId, int companyId);

        /// <summary>
        /// Gets the add to homepage dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns add dossier to homepage response
        /// </returns>
        AddDossierToHomepageResponse GetAddToHomepageDossiers(int userId, int companyId);

        /// <summary>
        /// Adds the dossiers on homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        string AddDossierOnHomepage(AddDossierOnHomepageRequest requestData);

        /// <summary>
        /// Gets the homepage dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns pinned and unpinned dossier data.
        /// </returns>
        HomepageDossierResponse GetHomepageDossiers(int userId);

        /// <summary>
        /// Removes the dossier from homepage.
        /// </summary>
        /// <param name="removeDossierFromHomepageRequest">The remove dossier from homepage request.</param>
        /// <returns>Returns status of removing dossier from homepage.</returns>
        string RemoveDossierFromHomepage(RemoveDossierFromHomepageRequest removeDossierFromHomepageRequest);

        /// <summary>
        /// Updates the dossier last search date.
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        void UpdateDossierLastSearchDate(HomepageDossier homepageDossier);

        /// <summary>
        /// Loads preview for adding dossier to home page.
        /// </summary>
        /// <param name="requestData">The add dossier on home page request.</param>
        AddDossierOnHomepageResponse CheckHomepageStatusForDossiers(AddDossierOnHomepageRequest requestData);

        /// <summary>
        /// Adds dossier to home page.
        /// </summary>
        /// <param name="requestData">The add dossier on home page request.</param>
        ///  <returns>
        /// Returns success.
        /// </returns>
        string AddDossiersOnHomepage(AddDossierOnHomepageRequest requestData);

        #endregion
    }
}
